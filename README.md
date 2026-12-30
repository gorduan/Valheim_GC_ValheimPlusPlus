# ValheimPlusPlus (Valheim mod)

Add-on for ValheimPlus. Locks items and chests, links chests, lets you choose which chests feed your smelters, auto-stacks armor and EpicLoot materials, regrows trees and slows hunger at your base. All game languages. MIT license.

Version 1.8.1 · Author: Gorduan · License: MIT

## Features

| Feature | What it does | Install on |
|---|---|---|
| **GC core** (GC_Kern) | GC Option menu (pause and main menu) with the settings of all installed mods. Switches mods on or off, compares your mods with the server when you join. Optional: enemies get stronger with every boss you defeat. | server and all clients |
| **Locks** (GC_Schloesser) | Lock items so they are not stacked away, sorted or destroyed. Lock chests against ValheimPlus automation. Your own tombstone puts every item back into its old slot. | client, optional server part |
| **Linked chests and station menu** (GC_Kisten) | Link chests and see their contents together. Choose input and output chests for smelters, kilns and other stations. | client, optional server part |
| **Auto stack fix for ValheimPlus** (GC_StackFix) | ValheimPlus auto-stack also stores armor, shields, jewelry and EpicLoot materials. | client only |
| **Trees regrow** (GC_Baeume) | Tree stumps grow back into trees. | server and all clients |
| **Less hunger at base** (GC_BasisEssen) | Food lasts longer at your workbench and inside a ward. | server and all clients |

## Compatibility

All optional unless the table says otherwise.

- **[EpicLoot](https://thunderstore.io/c/valheim/p/RandyKnapp/EpicLoot/)**
  - GC_Kern: Optional boss progression counts EpicLoot as at least +10 %.
  - GC_Schloesser: Locked items are protected in every enchanting-table window that consumes or strips an item (sacrifice, disenchant, identify, runes, sets); red locks never pay costs. EpicLoot's socket windows show no locks.
  - GC_Kisten: The enchanting table also pays from chests: like ValheimPlus Craft from Chest, or only from input chests chosen with Shift+E at the table.
  - GC_StackFix: Auto-stack also stores enchanted gear and EpicLoot materials.
- **[ValheimPlus](https://thunderstore.io/c/valheim/p/Grantapher/ValheimPlus_Grantapher_Temporary/)**
  - GC_Kern: Shows the ValheimPlus settings in the GC Option menu; change them in the main menu.
  - GC_Schloesser: Locked items and locked chests are skipped by Craft from Chest, auto-stack and machines that fetch fuel or ore.
  - GC_Kisten: Linked chests count as one chest while open. The station menu links input and output chests to smelters and kilns. With EpicLoot, Craft from Chest also works at the enchanting table.
  - GC_StackFix: Fixes auto-stack so that armor, shields and trinkets are stored again.
  - GC_BasisEssen: Its food duration setting still applies, less hunger at base comes on top.
- **[World Advancement Progression](https://thunderstore.io/c/valheim/p/VentureValheim/World_Advancement_Progression/)**
  - GC_Kern: Boss progression counts the bosses each player has defeated (private keys).
- **[PlantEverything](https://thunderstore.io/c/valheim/p/Advize/PlantEverything/)**
  - GC_Kern: Its texts come back after changing the language in game.
- **[ProtectiveWards](https://thunderstore.io/c/valheim/p/shudnal/ProtectiveWards/)**
  - GC_BasisEssen: Its food drain multiplier still applies, less hunger at base comes on top.
- **[Mod Menu](https://thunderstore.io/c/valheim/p/Dismonder/ModMenu/)**
  - GC_Kern: The GC Option menu replaces it: switch any mod on or off, with profiles and dependencies. Its list and profiles are taken over once.
- **All other mods**
  - GC_Kern: The GC Option menu shows and edits the settings of every installed mod, server rules (Jotunn, ServerSync) only for admins. On joining, the mod check lists every mod that differs from the server.

## Setup

- Every feature can be switched off and adjusted on its own in the GC Option menu or in `BepInEx/config/gorduan.gc.<id>.cfg`. The server sets the server rules.
- Features marked "server and all clients" must be installed and switched on in the same way everywhere, otherwise the server refuses the connection.
- Needs [DeepTip](https://thunderstore.io/c/valheim/p/Gorduan/DeepTip/), which explains every feature in the game.
- Keep `GC_Kern.dll`. Every GC package contains it; BepInEx loads it once and reports the others as "duplicate".
- Available in all 35 languages of Valheim.

## Inspiration & thanks

Mods and games that inspired these features or that they build on.

- [ValheimPlus (original)](https://github.com/valheimPlus/ValheimPlus) by the Valheim Plus team: The original mod this package is named after and builds on – thank you!
- **GC_Kern**
  - [Mod Menu](https://thunderstore.io/c/valheim/p/Dismonder/ModMenu/) by Dismonder: Our Mods tab takes over all of its features and imports its lists – thank you for the idea!
  - [Jötunn](https://thunderstore.io/c/valheim/p/ValheimModding/Jotunn/) by ValheimModding: Its window after a failed join was the starting point for our mod check – thank you!
  - [World Advancement Progression](https://thunderstore.io/c/valheim/p/VentureValheim/World_Advancement_Progression/) by VentureValheim: Boss progression counts each player's own boss kills through its private keys – thank you!
  - [EpicLoot](https://thunderstore.io/c/valheim/p/RandyKnapp/EpicLoot/) by RandyKnapp: Boss progression takes its extra power into account – thanks for the great loot system!
  - [ValheimPlus](https://thunderstore.io/c/valheim/p/Grantapher/ValheimPlus_Grantapher_Temporary/) by Grantapher (continuing the original by the Valheim Plus team): The GC Option menu shows its settings – thank you!
  - [PlantEverything](https://thunderstore.io/c/valheim/p/Advize/PlantEverything/) by Advize: We keep its texts after a language change in game – thanks for the great mod!
  - [ServerSync](https://github.com/blaxxun-boop/ServerSync) by blaxxun-boop: The GC Option menu lets admins edit the server rules it syncs – thank you!
- **GC_Schloesser**
  - [Quick Stack Store Sort Trash Restock](https://thunderstore.io/c/valheim/p/Goldenrevolver/Quick_Stack_Store_Sort_Trash_Restock/) by Goldenrevolver: We looked at its favorites before building our locks – thank you!
  - [ValheimPlus](https://thunderstore.io/c/valheim/p/Grantapher/ValheimPlus_Grantapher_Temporary/) by Grantapher (continuing the original by the Valheim Plus team): Locks keep its automation away from your items – thanks for the great base!
  - [EpicLoot](https://thunderstore.io/c/valheim/p/RandyKnapp/EpicLoot/) by RandyKnapp: Locked items stay safe at its enchanting table – thank you!
- **GC_Kisten**
  - [NishinkusSmelterLink](https://thunderstore.io/c/valheim/p/UllrHeim/NishinkusSmelterLink/) by UllrHeim: We looked at its smelter chests before building our station menu – thank you!
  - [RunicProduction](https://thunderstore.io/c/valheim/p/Chazman/RunicProduction/) by Chazman: We looked at its linked production chests before building our station menu – thank you!
  - [StorageCore](https://thunderstore.io/c/valheim/p/The_Party_of_the_Square_Faced_God/StorageCore/) by The_Party_of_the_Square_Faced_God: We looked at its storage network before building linked chests – thank you!
  - [MagicStorageValheim](https://thunderstore.io/c/valheim/p/FadedMods/MagicStorageValheim/) by FadedMods: We looked at its storage network before building linked chests – thank you!
  - [SeidrChest](https://thunderstore.io/c/valheim/p/Neobotics/SeidrChest/) by Neobotics: We looked at its shared chest before building linked chests – thank you!
  - [ValheimPlus](https://thunderstore.io/c/valheim/p/Grantapher/ValheimPlus_Grantapher_Temporary/) by Grantapher (continuing the original by the Valheim Plus team): Linked chests and station chests build on its chest features – thanks for the great base!
  - [EpicLoot](https://thunderstore.io/c/valheim/p/RandyKnapp/EpicLoot/) by RandyKnapp: Its enchanting table can also pay from chests – thank you!
- **GC_StackFix**
  - [ValheimPlus](https://thunderstore.io/c/valheim/p/Grantapher/ValheimPlus_Grantapher_Temporary/) by Grantapher (continuing the original by the Valheim Plus team): We fix and extend its auto-stack – thanks for the great base!
  - [EpicLoot](https://thunderstore.io/c/valheim/p/RandyKnapp/EpicLoot/) by RandyKnapp: Auto-stack now also stores its enchanted gear and materials – thank you!
- **GC_Baeume**
  - [StumpsRegrow](https://thunderstore.io/c/valheim/p/Advize/StumpsRegrow/) by Advize: We looked at it before building our own tree regrowth – thank you!
- **GC_BasisEssen**
  - [ProtectiveWards](https://thunderstore.io/c/valheim/p/shudnal/ProtectiveWards/) by shudnal: We looked at its food drain multiplier first, and both work together – thank you!
  - [BaseFood](https://thunderstore.io/c/valheim/p/Vegasx/BaseFood/) by Vegasx: We looked at it before building our own – thank you!
  - [ValheimPlus](https://thunderstore.io/c/valheim/p/Grantapher/ValheimPlus_Grantapher_Temporary/) by Grantapher (continuing the original by the Valheim Plus team): Its food duration setting still applies on top – thank you!

Every GC package is built on [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/) by denikson, [Jötunn](https://thunderstore.io/c/valheim/p/ValheimModding/Jotunn/) by ValheimModding, [HarmonyX](https://github.com/BepInEx/HarmonyX) by BepInEx.

## Requirements

- Valheim 1.0.32 with BepInExPack Valheim 5.4.2350 or newer
- Jötunn 2.30.3
- Optional: ValheimPlus (some mods do more when installed)

## Building

1. Install the .NET SDK 9 or newer.
2. Copy `GamePaths.user.props.example` to `GamePaths.user.props` and set `GamePath` (your Valheim folder with BepInEx) and `JotunnDll`.
3. Run `powershell -ExecutionPolicy Bypass -File build.ps1`. The package folder and a zip for r2modman ("Import local mod") end up in `build-output/`.

`Kern/` is the GC core shared by all GC packages (the GC Option menu, settings, texts, permissions). `Patcher/` holds the preloader that lets GC Option switch mods off, `Mods/` one folder per mod, `Pakete/` the project that merges the mods into one DLL (ILRepack). Code comments and `SDK.md` are in German.

## GC packages

- [Valheim_GC_Server](https://github.com/gorduan/Valheim_GC_Server)
- [Valheim_GC_Client](https://github.com/gorduan/Valheim_GC_Client)
- [Valheim_GC_ValheimPlusPlus](https://github.com/gorduan/Valheim_GC_ValheimPlusPlus) (this repository)

## License

MIT for the code, see [LICENSE](LICENSE).
