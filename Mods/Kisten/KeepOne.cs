using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Configuration;
using GC.Shared;
using GC.ValheimPlusPlus;
using HarmonyLib;
using UnityEngine;

namespace GC.ValheimPlusPlus.KeepOne;

/// <summary>
/// Ein Stück bleibt in der Kiste (Gorduan, 05.11.2026: „beim Auffüllen, automatisch Entnehmen etc. sollte immer max. 100 % − 1
/// passieren. 1 sollte immer in einer Truhe bleiben, für das Sortieren“): Nimmt ValheimPlus etwas aus Kisten, bleibt von jeder
/// Sorte (m_shared.m_name) ein Stück in jeder Kiste. So weiß die Kiste weiter, was in sie gehört (Stapel ablegen, Sortieren).
/// Gilt für alles, was V+ aus Kisten nimmt: Herstellen (Craft from Chest), Feuer, Schmelzen, Kochstelle, Gärbottich,
/// Schildgenerator, den EpicLoot-Verzaubertisch und die Ein- und Ausgangskisten von GC_Kisten; alle gehen über
/// InventoryAssistant.RemoveItemFromChest und zählen über GetNearbyChestItemsByContainerList. Liegt ein rot fixiertes Stück
/// der Sorte in der Kiste (GC_Schloesser, wird nie genommen), darf der Rest weg. Was der Spieler von Hand nimmt, und „Alles
/// nehmen“ bleiben wie bei Valheim. Mit geöffneten verbundenen Kisten gilt die ganze Gruppe als eine Kiste. Server-Regel
/// KeepOneInChest (Standard an). „Auffüllen“ der Vorratsleiste hat eine eigene Regel (GC_Vorratsleiste).
/// Wann (Gorduan, 05.11.2026: „in den GC-Einstellungen sollte man einstellen können, wann und ob diese Regel greift“): je ein Schalter
/// für Herstellen und Bauen (solange Valheim Kosten zählt oder bezahlt, Craft-Scope), den Verzaubertisch (Table-Scope) und alle
/// Maschinen (alles übrige: Feuer, Schmelzen, Kochstelle, Gärbottich, Schildgenerator, Ein- und Ausgangskisten).
/// </summary>
internal static class Plugin
{
	internal static ConfigEntry<bool> Enabled = null!;
	internal static ConfigEntry<bool> Craft = null!;
	internal static ConfigEntry<bool> Machines = null!;
	internal static ConfigEntry<bool> Table = null!;

	/// <summary>Valheim zählt oder bezahlt gerade Kosten fürs Herstellen oder Bauen (CraftScopePatch).</summary>
	internal static int CraftScope;

	/// <summary>Der EpicLoot-Verzaubertisch zählt oder bezahlt gerade aus Kisten (EnchantingChests).</summary>
	internal static int TableScope;

	/// <summary>Greift die Regel jetzt (Hauptschalter und der Schalter des gerade laufenden Falls)?</summary>
	internal static bool On => Enabled.Value && VppPlugin.Allowed && VppPlugin.OnServer
		&& (TableScope > 0 ? Table.Value : CraftScope > 0 ? Craft.Value : Machines.Value);

	/// <summary>Während V+ für eine Kochstelle Rohes aus Kisten sucht (dort fragt V+ HaveItem und legt auf, auch ohne Entnahme).</summary>
	private static int cooking;

	internal static void Init(ConfigFile config, Harmony harmony)
	{
		Enabled = Gc.BindSynced(config, "5 - Keep One", "KeepOneInChest", true, "Gorduan, 05.11.2026: Nimmt ValheimPlus etwas aus Kisten (Herstellen, Feuer, Schmelzen, Kochstelle, Gärbottich, Verzaubertisch, Ein- und Ausgangskisten), bleibt von jeder Sorte ein Stück in der Kiste, fürs Sortieren und Stapel ablegen. Von Hand und „Alles nehmen“ wie bei Valheim.");
		Craft = Gc.BindSynced(config, "5 - Keep One", "WhenCrafting", true, "Auch beim Herstellen und Bauen aus Kisten (Craft from Chest).");
		Machines = Gc.BindSynced(config, "5 - Keep One", "ForMachines", true, "Auch wenn Feuer, Schmelzen, Kochstelle, Gärbottich und Schildgenerator aus Kisten nachfüllen (auch über Ein- und Ausgangskisten).");
		Table = Gc.BindSynced(config, "5 - Keep One", "AtEnchantingTable", true, "Auch wenn der EpicLoot-Verzaubertisch aus Kisten bezahlt.");
		Apply(harmony);
	}

	private static void Apply(Harmony harmony)
	{
		if (!Gc.VPlusLoaded)
		{
			return;
		}
		Type? assistant = AccessTools.TypeByName("ValheimPlus.InventoryAssistant");
		int total = 0;
		int active = 0;
		void Hook(Type? type, string name, Type[]? args, string? prefix = null, string? postfix = null, string? finalizer = null)
		{
			total++;
			HarmonyMethod? Handler(string? method) => method == null ? null : new HarmonyMethod(typeof(Plugin), method) { priority = Priority.High };
			if (type != null && VppPatch.Try(harmony, VppPatch.Find(type, name, args), type.Name + "." + name, Handler(prefix), Handler(postfix), Handler(finalizer)))
			{
				active++;
			}
		}
		Hook(assistant, "RemoveItemFromChest", new[] { typeof(Container), typeof(ItemDrop.ItemData), typeof(int) }, prefix: nameof(RemoveByItem));
		Hook(assistant, "RemoveItemFromChest", new[] { typeof(Container), typeof(string), typeof(int) }, prefix: nameof(RemoveByName));
		Hook(assistant, "GetNearbyChestItemsByContainerList", null, postfix: nameof(CountWithoutOne));
		Hook(assistant, "ChestContainsItem", new[] { typeof(Container), typeof(ItemDrop.ItemData) }, postfix: nameof(ContainsByItem));
		Hook(assistant, "ChestContainsItem", new[] { typeof(Container), typeof(string) }, postfix: nameof(ContainsByName));
		Hook(AccessTools.TypeByName("ValheimPlus.GameClasses.CookingStation_FindCookableItem_Transpiler"), "PullCookableItemFromNearbyChests", null, prefix: nameof(CookingEnter), finalizer: nameof(CookingLeave));
		string text = $"Ein Stück bleibt in der Kiste: {active} von {total} V+-Einhängungen aktiv.";
		if (active == total)
		{
			VppPlugin.Log.LogInfo(text);
		}
		else
		{
			VppPlugin.Log.LogWarning(text + " An den fehlenden Stellen (Warnungen oben) nimmt V+ weiter alles.");
		}
	}

	/// <summary>Wie viel von dieser Sorte genommen werden darf, damit ein Stück bleibt (rot fixierte bleiben ohnehin).</summary>
	internal static int Spare(Inventory inventory, string name)
	{
		int total = 0;
		int red = 0;
		foreach (ItemDrop.ItemData item in inventory.m_inventory)
		{
			if (item.m_shared.m_name != name)
			{
				continue;
			}
			total += item.m_stack;
			if (Gc.IsHardLocked(item))
			{
				red += item.m_stack;
			}
		}
		return Math.Max(0, total - red - (red > 0 ? 0 : 1));
	}

	// V+ RemoveItemFromChest(Container chest, ItemData/string needle, int amount): Parameter per Position. Vor den Schlössern
	// (Priorität niedrig) und den Eingangskisten (normal): Sie sehen schon die gekürzte Menge.
	private static bool RemoveByItem(Container __0, ItemDrop.ItemData __1, ref int __2, ref int __result, bool __runOriginal) =>
		__runOriginal && Limit(__0, __1?.m_shared.m_name, ref __2, ref __result);

	private static bool RemoveByName(Container __0, string __1, ref int __2, ref int __result, bool __runOriginal) =>
		__runOriginal && Limit(__0, __1, ref __2, ref __result);

	private static bool Limit(Container chest, string? name, ref int amount, ref int result)
	{
		Inventory? inventory = chest != null ? chest.GetInventory() : null;
		if (!On || inventory == null || name == null)
		{
			return true;
		}
		int spare = Spare(inventory, name);
		if (spare <= 0)
		{
			result = 0;
			return false;
		}
		amount = Math.Min(amount, spare);
		return true;
	}

	/// <summary>
	/// V+ zählt, was die Kisten haben (Herstellen, Schmelzen, Verzaubertisch): je Kiste und Sorte ein Stück weniger (an einer Kopie,
	/// die echten Stapel bleiben unberührt). Sonst hielte V+ ein Rezept für bezahlbar, das die Entnahme nicht mehr deckt.
	/// </summary>
	private static void CountWithoutOne(List<Container> __0, ref List<ItemDrop.ItemData> __result)
	{
		if (!On || __0 == null || __result == null || __result.Count == 0)
		{
			return;
		}
		Dictionary<ItemDrop.ItemData, Inventory> home = new();
		HashSet<(Inventory, string)> keep = new();
		HashSet<Inventory> seen = new();
		foreach (Container chest in __0)
		{
			Inventory? inventory = chest != null ? chest.GetInventory() : null;
			if (inventory == null || !seen.Add(inventory))
			{
				continue; // dieselbe Kiste (verbundene Ansicht) nur einmal
			}
			HashSet<string> red = new();
			foreach (ItemDrop.ItemData item in inventory.m_inventory)
			{
				home[item] = inventory;
				if (Gc.IsHardLocked(item))
				{
					red.Add(item.m_shared.m_name);
				}
			}
			foreach (ItemDrop.ItemData item in inventory.m_inventory)
			{
				if (!red.Contains(item.m_shared.m_name))
				{
					keep.Add((inventory, item.m_shared.m_name));
				}
			}
		}
		List<ItemDrop.ItemData> counted = new(__result.Count);
		foreach (ItemDrop.ItemData item in __result)
		{
			if (item != null && home.TryGetValue(item, out Inventory inventory) && keep.Remove((inventory, item.m_shared.m_name)))
			{
				if (item.m_stack > 1)
				{
					ItemDrop.ItemData copy = item.Clone();
					copy.m_stack = item.m_stack - 1;
					counted.Add(copy);
				}
				continue;
			}
			counted.Add(item);
		}
		__result = counted;
	}

	// V+ ChestContainsItem(Container chest, ItemData/string needle): eine Kiste mit nur noch einem Stück hat für V+ nichts mehr
	private static void ContainsByItem(Container __0, ItemDrop.ItemData __1, ref bool __result)
	{
		if (__result && __1 != null)
		{
			__result = Free(__0, __1.m_shared.m_name);
		}
	}

	private static void ContainsByName(Container __0, string __1, ref bool __result)
	{
		if (__result)
		{
			__result = Free(__0, __1);
		}
	}

	private static bool Free(Container chest, string name)
	{
		Inventory? inventory = chest != null ? chest.GetInventory() : null;
		return !On || inventory == null || name == null || Spare(inventory, name) > 0;
	}

	private static void CookingEnter(out bool __state)
	{
		cooking++;
		__state = true;
	}

	private static void CookingLeave(bool __state)
	{
		if (__state)
		{
			cooking = Math.Max(0, cooking - 1);
		}
	}

	/// <summary>Kochstelle: V+ fragt die Kiste mit HaveItem und legt danach auf, auch wenn die Entnahme nichts gab.</summary>
	internal static void HaveItem(Inventory inventory, string name, ref bool result)
	{
		if (result && cooking > 0 && On && (Player.m_localPlayer == null || inventory != Player.m_localPlayer.GetInventory()))
		{
			result = Spare(inventory, name) > 0;
		}
	}
}

/// <summary>Herstellen und Bauen: solange Valheim Kosten zählt oder bezahlt (V+ hängt dort die Kisten an), gilt der Schalter WhenCrafting.</summary>
[HarmonyPatch]
internal static class KeepOneCraftScopePatch
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		foreach (MethodInfo method in AccessTools.GetDeclaredMethods(typeof(Player)).Where(m => m.Name is "HaveRequirements" or "HaveRequirementItems" or "ConsumeResources"))
		{
			yield return method;
		}
		yield return AccessTools.Method(typeof(InventoryGui), "DoCrafting");
		yield return AccessTools.Method(typeof(InventoryGui), nameof(InventoryGui.SetupRequirement));
	}

	private static void Prefix(out bool __state)
	{
		Plugin.CraftScope++;
		__state = true;
	}

	private static Exception? Finalizer(Exception? __exception, bool __state)
	{
		if (__state)
		{
			Plugin.CraftScope = Math.Max(0, Plugin.CraftScope - 1);
		}
		return __exception;
	}
}

[HarmonyPatch(typeof(Inventory), nameof(Inventory.HaveItem), new[] { typeof(string), typeof(bool) })]
internal static class KeepOneHaveItemPatch
{
	private static void Postfix(Inventory __instance, string name, ref bool __result) => Plugin.HaveItem(__instance, name, ref __result);
}
