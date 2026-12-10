# Sfm.Mods.ChefsWardrobe

Asset + code BepInEx 6 IL2CPP mod for *Chop Chop* that resurrects the unused **Customization** inventory tab with 3D head accessories, replacement weapons, combat clang VFX/SFX, glowing Beach pickups, and live `ConfigReloader` support.

## Features

- **Resurrected Customization Tab**: Populates the vanilla Customization tab with 4 equippable Wardrobe items (`Golden Michelin Toque`, `Flaming Pepper Crown`, `Golden Master Cleaver`, `Cast-Iron Frying Pan`) complete with icons, readable titles/descriptions, and working **Equip / Unequip** actions.
- **3D Equipment Attachment**: Attaches hats to Hamlet's `HeadTopEnd` bone and replaces the `WalkingCane` mesh with custom weapons while keeping `WalkingCane` and `AttackCollider` active.
- **Combat Feedback**: Spawns `Vfx_ChefClangBurst` and plays `Sfx_PanClang` when Hamlet hits critters with a Wardrobe weapon equipped.
- **Beach World Pickups**: Spawns glowing, bobbing/rotating `CollectableItem` pickups near `PotOverFire` in the `Beach` scene for any uncollected Wardrobe items.
- **Vanilla Save Safety**: Strips runtime Wardrobe items from `InventorySO` during `SaveSystem.SaveDataToDisk()` and restores them afterward so `save.chop` stays Addressables-safe; unlocked/equipped state persists in BepInEx config.
- **Live Config Reload & Quick Cycle**: Editing `[Equipment]` in `mixa3607.sfm.chefswardrobe.cfg` swaps 3D gear immediately via `ConfigReloader`, or press `F7` in-game to cycle combinations.

## Build

```bash
dotnet build mods/mixa3607--SfmMods/src/Mods.ChefsWardrobe/Sfm.Mods.ChefsWardrobe/Sfm.Mods.ChefsWardrobe.csproj -c Release
```

The `assets/chefs_wardrobe.bundle` AssetBundle is published alongside the plugin DLL (`BepInEx/plugins/Sfm.Mods.ChefsWardrobe/assets/chefs_wardrobe.bundle`) whenever `assets/` is present.
