# Torii Gates and Lanterns (3370688565): dependency audit for a 1.1 port

Researched 2026-11-23, read-only. Game 1.1.2.8. Source: `E:\Coding\Timberborn\_research\timberborn-modding\Assets\Mods\Lantern` (abbreviated `Lantern\` below). Vanilla blueprints were read from a temporary extraction of `StreamingAssets\Modding\Blueprints.zip`. Workshop data from the public `ISteamRemoteStorage/GetPublishedFileDetails` API, the item's comment feed and its page HTML (WebFetch was rate-limited with HTTP 429).

## Declared dependencies

- `Lantern\manifest.json` `RequiredMods`: `TimberApi` >= 0.7.0.1, `eMka.ModSettings` >= 0.6.2.0, `AppendVanillaMaterials` >= 0.6.5.00. No `OptionalMods`.
- Workshop "Required items" (parsed from page HTML): TimberApi (3288241660), zxuiji -m- Append Vanilla Resources (3302215152), Mod Settings (3283831040). Nothing else.
- RotatingSun is only mentioned in the description: "Not required, but having RotatingSun makes it even more beautiful."
- Harmony is not declared anywhere.
- No other dependencies: the two asmdefs reference only each other's GUIDs and the ModSettings.Core/Common asmdefs (`Lantern\Scripts\WindSwingAnimator\Timberborn.WindSwingAnimator.asmdef`); all prefab `m_Script` GUIDs resolve to vanilla Timberborn components or the mod's own two MonoBehaviours.

## Verdict table

| Dependency | Workshop ID | What the mod uses it for (evidence) | 1.1 status | Verdict | Evidence |
| --- | --- | --- | --- | --- | --- |
| TimberApi | 3288241660 | Only two blueprints: `Lantern\Data\Blueprints\ToolGroup\TimberApiToolGroup.Lanterns.json:2` and `TimberApiToolGroup.ToriiGates.json:2` (`TimberApiToolGroupSpec` with `GroupId: "Decoration"`) to nest "Lanterns" and "Torii Gates" as sub-groups of Decoration. Identical vanilla `ToolGroupSpec` copies sit beside them (`ToolGroup.Lanterns.json`, `ToolGroup.ToriiGates.json`). No C# reference. | Description opens "Depricated for 1.0". Tags stop at Update 0.7. Last updated 2025-12-09. Not installed locally. | **Drop.** Replace with two top-level vanilla `BlockObjectToolGroupSpec` groups, or put the 13 buildings straight into `Decoration` with `ToolOrder`. | 1.1 `BlockObjectToolGroupSpec` (`_decompiled\Timberborn.BlockObjectTools\...\BlockObjectToolGroupSpec.cs`) has only `Id`, `Order`, `NameLocKey`, `Icon`, `FallbackGroup`. The base `Timberborn.ToolSystem\...\ToolGroupSpec.cs` has only `Id`, `DisplayNameLocKey`, `Icon`. In the vanilla blueprints, `GroupId` appears only in KeyBindings, and `Parent` only in attachment specs; no vanilla tool group nests. Sub-groups under Decoration are therefore not possible without a framework mod. |
| Mod Settings (eMka.ModSettings) | 3283831040 | One bool, the wind-sway toggle. `Lantern\Scripts\WindSwingAnimator\WindSwingAnimatorSettings.cs:9-25` (`ModSettingsOwner`, `ModSetting<bool> WindSwingEnabledSetting`, `ModSettingDescriptor.CreateLocalized(...).SetLocalizedTooltip(...)`, `ModId => "ToriiLanterns"`). Bound in `WindSwingAnimatorConfigurator.cs:12,22` for Game and MainMenu. Read in `WindSwingAnimator.cs:40,78`. | Maintained. Tags include Update 1.1; updated 2026-08-12. Installed `version-1.1\manifest.json` is **1.1.1.0**, `MinimumGameVersion` 1.1.1.0 (the prior report only saw `version-1.0`). Decompiled 1.1 `ModSettings.Core.dll`: `protected ModSettingsOwner(ISettings, ModSettingsOwnerRegistry, ModRepository)`, `ModSetting<T>(T, ModSettingDescriptor)`, `CreateLocalized(string)`, `SetLocalizedTooltip(string)`, `HeaderLocKey`, `Order`, `ModId` are all unchanged. | **Keep** (recompile against `version-1.1\Scripts`, require >= 1.1.1.0), **or drop** with the toggle. Option: make it `OptionalMods` and read the same `ISettings` key directly when absent. | Vanilla 1.1 has no mod-settings API or UI: `Timberborn.Modding` holds only loading/manifest classes; `Timberborn.SettingsSystem.ISettings` is a PlayerPrefs-style key store with no UI. ModSettings persists under the key `"ModSetting." + ModId + "." + id` (`ModSettingsOwner.AddCustomModSetting`). |
| Append Vanilla Resources (AppendVanillaMaterials) | 3302215152 | Lets each faction load the other faction's vanilla materials. Every one of the 13 buildings is added to **both** factions (`Lantern\Data\Blueprints\PrefabGroup\PrefabGroupSpecification.Buildings.Forktails.json` and `...IronTeeth.json` list the same 13 paths), and the meshes mix faction materials (table below). | Description now opens **"Abandoned in favour of List-a-Mole which absorbed this"**. Tags: Update 1.0 only; updated 2026-05-23. Its 1.0 build (1.0.8.60) is two files: `Faction.Folktails.blueprint.json` appends `"IronTeeth"` and `Faction.IronTeeth.blueprint.json` appends `"Folktails"` to `MaterialCollectionIds`. | **Drop; replace with the same two `FactionSpec { Id, MaterialCollectionIds#append }` blueprints in the port.** | Vanilla 1.1 is still single-faction: `Faction.Folktails.blueprint.json` has `MaterialCollectionIds: ["Folktails"]`, IronTeeth has `["IronTeeth"]`. `MaterialCollection.Common` contains none of the needed materials. Self-appending is safe alongside AVR 1.0.8.60 (verified from its files; List-a-Mole was **not** inspected): `MaterialRepository.Load()` calls `GetMaterials().Distinct()` before the duplicate-name throw, so the same collection appended twice resolves to the same `Material` objects. No material name appears in more than one vanilla collection (checked all 100 entries). The U6 crash came from mods appending *copies*, which 1.1 still rejects. |
| RotatingSun (hytone.rotatingsun) | 3343320334 | Nothing. Cosmetic recommendation in the description only; not in the manifest or Required items. | Has a `version-1.0` (10.0.3) requiring Harmony and ModSettings; tags stop at Update 1.0; updated 2026-01-27. | **Drop** (keep, at most, as a description mention after testing it on 1.1). | No reference in source, manifest or Required items. |
| Harmony | 3284904751 | Nothing. No `HarmonyLib` usage, no asmdef reference, not in manifest. | Maintained (Update 1.1 tag, updated 2026-08-12). | **Drop** (never needed). | `grep` of `Lantern\Scripts` shows only `UnityEngine`, `Bindito.Core`, `Timberborn.*`, `ModSettings.*` usings. |

## Materials the meshes reference

Material names extracted from the zlib-compressed `.timbermesh` files under `Lantern\AssetBundles\Resources\Buildings\Decorations\`:

| Mesh | Folktails materials | Iron Teeth materials | Custom (mod bundle) |
| --- | --- | --- | --- |
| GardenLantern | BaseWood_Brown | PlasteredWood_Orange, RoofPlanks | PaperLantern |
| IndoorLantern | BaseWood_Brown | | PaperLantern |
| ModernLantern1 | BaseWood_Brown, Details, WindowsAtlas | BaseWood_Indigo, RoofPlanks | |
| ModernLantern2 | BaseWood_Brown, Details | BaseWood_Indigo | PaperLantern |
| PaperLantern | BaseWood_Brown, Details | BaseWood_Indigo | PaperLanternRed |
| StreetLantern | BaseWood_Brown | | PaperLantern |
| DemoToriiGate | BaseWood_Brown, BaseWood_White | | |
| PrimitiveToriiGate | BaseWood_Brown | | |
| SimpleToriiGate | BaseWood_White | | |
| TreatedToriiGate | Details, Paper | BaseWood_Indigo, PlasteredWood_Orange | |
| HugeToriiGateFT (+Construction) | | PlasteredWood_Orange, RoofPlanks | FactionLogoTorii |
| HugeToriiGateIT | | | FactionLogoTorii, HugeToriiMetal |
| HugeToriiGateITConstruction | | BaseMetal | |
| IronToriiGate | | BaseMetal | |

This was a string scan, not a parse. Other strings were read as node names and left out: `IronTorii`, `IndoorLantern.Forktails`, `PaperLantern.Forktails`, `Empty1-4`, `Empty.005-007`, and `Default` (PaperLantern mesh). `Default` might be a material slot. If it is, 1.1 throws "not found", so check it when the first lantern is test-placed. The four custom material names don't clash with any vanilla material in `Blueprints.zip` (grep found no match).

Consequences:
- Both directions are needed, not just Iron Teeth borrowing Folktails. Folktails players also need Iron Teeth materials on 6 Folktails-labelled buildings (Garden, Modern1, Modern2, Paper lantern, Treated gate, Huge FT gate), plus the Iron and Huge IT gates, which the mod adds to the Folktails list too.
- Without cross-faction materials, 1.1 throws `ArgumentException: Material X not found in repository` (`MaterialRepository.GetMaterial`).
- The four custom materials (`CustomMaterial/PaperLantern`, `PaperLanternRed`, `FactionLogoTorii`, `HugeToriiMetal`) go into `MaterialCollectionSpec { CollectionId: "Common", Materials#append }`, replacing `Lantern\Data\Blueprints\MaterialGroup\MaterialGroupSpecification.Common.json`.
- Alternative to whole-collection appends: append only the eight vanilla material paths actually used (for example `Materials/UberAtlas/Materials/IronTeeth/RoofPlanks.IronTeeth`) to `Common`. This is narrower, but riskier if another mod appends a separately loaded copy under the same name. Appending the faction collection ids, as AVR does, is the proven route.

## Workshop activity since 2026-11-22

The comment feed (28 total) shows nothing newer than the two 2026-11-22 comments (Kylo, Daniboycr). No reply from sukunabikona; their last comment is still 2025-05-08. The item itself was last updated 2025-05-08.

## Open item

- "List-a-Mole" (the AVR successor) wasn't looked up. It isn't needed, because the two-file faction append replaces AVR, but check that mod for anything else it changes if players run both.
