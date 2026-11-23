# Adoption research: Torii Gates and Lanterns (Workshop 3370688565)

Researched 2026-11-22. Nothing was changed in the game install. The author's repository was cloned read-only to `E:\Coding\Timberborn\_research\timberborn-modding\`, and the game assemblies were decompiled to `E:\Coding\Timberborn\_research\decompiled\`.

## Verdict

- **Licence:** the mod has no clear licence. The repo's MIT `LICENSE` is Mechanistry's, inherited from the template the author forked, and it doesn't clearly cover the author's own art. **Get the author's written permission before you re-upload any of their assets.** Without it, the only safe route is a clean-room rebuild.
- **Breakage:** the mod is broken on Timberborn 1.1.2.8. It was built for Update 7 (0.7.0.0), and 1.0 replaced the prefab-based building format with blueprint JSON. Its one compiled lighting type no longer exists, which causes the TypeLoadException that players posted. Its tool-group framework, TimberApi, is marked "Depricated for 1.0".
- **Effort:** medium. Most of the work is moving 13 buildings' data from Unity prefabs into `.blueprint.json` files and rebuilding the asset bundle in Unity 6000.5.11f1. The C# is small, and most of the lighting can be replaced with vanilla components. There are no Harmony patches.

## 1. Identity

| Field | Value |
| --- | --- |
| Title | Torii Gates and Lanterns |
| Author | sukunabikona (Steam 76561198119868269; GitHub `minorunara`) |
| Workshop ID | 3370688565 — https://steamcommunity.com/sharedfiles/filedetails/?id=3370688565 |
| Manifest | Id `ToriiLanterns`, Version 2.2.0, `MinimumGameVersion` 0.7.0.0 |
| Created | 23 Nov 2024 (Update 6 release). Earlier versions were on mod.io: https://mod.io/g/timberborn/m/torii-gate-and-lanterns |
| Last updated | 8 May 2025 ("Updated to support Timberborn Update 7.") |
| Subscribers | 1,979 current, 4,454 lifetime; 241 favourites; 10,202 views |
| Rating | 4 stars, 89 ratings |
| Size | 12.48 MB |
| Source | https://github.com/minorunara/timberborn-modding (fork of `mechanistry/timberborn-modding`), folder `Assets/Mods/Lantern`. Last push 2025-05-08; no forks. |

**Features**
- 7 torii gates: Primitive, Simple, Demo, Treated, Iron (Iron Teeth), Great/Huge (one per faction). They feed three new aesthetic needs: `OrdinaryToriiGate`, `GorgeousToriiGate` and `GreatToriiGate`. The Great gate has an effect radius of 35.
- 6 lanterns: Indoor, Paper, Street, Garden, Modern 1, Modern 2. They satisfy the vanilla `Lantern` need at lower rates than the vanilla lantern (Paper lantern: radius 2, 0.3 points/h).
- At night the lanterns fade in, lighting up in a wave that starts at the map edge, and they fade out at a random moment during the first 5 s of daytime. Some lanterns carry a real Unity spot `Light`.
- Paper lanterns and other hanging parts sway with the in-game wind. A ModSettings toggle turns the sway off.
- Two tool sub-groups, "Lanterns" and "Torii Gates", sit under the Decoration tab.
- Custom materials, a custom shader graph, and textures in an asset bundle.
- Localisations: enUS, jaJP, ruRU (Ginfuyou) and deDE (juf0816).

**Dependencies** (Workshop "Required items" and `manifest.json`)

| Dependency | ID | Status on 1.x |
| --- | --- | --- |
| TimberApi ≥ 0.7.0.1 | 3288241660 | Its description begins "Depricated for 1.0". Used only for `TimberApiToolGroupSpec`. |
| Mod Settings (eMka.ModSettings) ≥ 0.6.2.0 | 3283831040 | Maintained. A `version-1.0` folder (1.0.13.0) ships; Workshop updated 2026-08-12. |
| Append Vanilla Resources (AppendVanillaMaterials) ≥ 0.6.5 | 3302215152 | Maintained. 1.0.8.60 exists, but all it does is append `Folktails` to Iron Teeth's `MaterialCollectionIds`. |
| RotatingSun | 3343320334 | Optional, cosmetic. |
| Harmony | — | Not used. |

## 2. Status

**It's broken on the current game.**
- Your install is Timberborn **1.1.2.8** (`Timberborn_Data\StreamingAssets\Version.txt` reads `1.1.2.8-ffc2de0-sw`; `VersionNumbers.json` gives SoftCap/HardCapSave 0.7.6.0). The newest upload targets 0.7.0.0.
- A comment on 2026-03-05 (Foreststrike) posted the crash: `TypeLoadException: Could not load type of field 'DayNightLightCycleWithSpotLight:_buildingLightToggle' ... expected class 'Timberborn.Buildings.BuildingLightToggle'`. EVO confirmed it on 2026-09-09.
- On 2026-11-22, Daniboycr asked: "Please update for 1.1!"
- Crash reports on Update 7 also predate 1.0. Cookiesnm1lk (2025-05-09), hobbes.cm (2025-05-27, M2 Mac) and Nicelander (2025-07-05) all report crashes on load. Imricdaelf120741 (2025-08-28) says it worked on U7. In Nov 2024, U6 crashes came from a bundled `MaterialGroupSpecification.Folktails.json` that clashed with other mods; the author fixed that by depending on Append Vanilla Resources.

**Maintenance**
- The author's last comment and update were on 2025-05-08. They said then that supporting other factions (Emberpelts and so on) "is not easy".
- The author hasn't said the mod is abandoned and hasn't invited anyone to take it over. Their Steam profile is private, so the only contact routes are the Workshop comments and GitHub.
- The comment by "Kylo" on 2026-11-22 ("I might adopt this mod…") states your intent. It doesn't give you consent.
- All 28 comments were read. The change-log has 6 entries, from 2024-11-23 to 2025-05-08.

**Forks and re-uploads**
- None found.
- Workshop searches for "torii" and "lanterns" turn up only the original.
- 3821078547, linked in a spam-like "pls subscribe" comment (Levka, 2026-10-24), returns Steam result 9: removed, hidden or private. It isn't a fork.
- *Japanese Decorations* (3835800501, Waffles850, 351 subscribers) is a separate mod with similar themes: stone lantern, niwaki pine and so on. It's an alternative, not a fork.
- On GitHub, the author's repo has 0 forks. A code search for `ToriiLanterns` finds only a Dutch translation pack (`Agroqirax/TimberbornNederlandsTaalpakket`) and mod-index data (`calloatti/Sync-Mods-Pro`). Neither is a port.

## 3. Licence and permission

- The repo has one `LICENSE`, at its root: MIT, "Copyright (c) 2024 Mechanistry". It came with the fork of `mechanistry/timberborn-modding`, the official modding-tools template.
- The author never added a licence, notice or copyright line of their own for `Assets/Mods/Lantern`.
- **Mechanistry can't license sukunabikona's work.** At most, leaving the MIT file in place gives an *arguable* implied licence. That argument is weakest for the models, textures and icons, which are most of what makes the mod worth having.
- GitHub's terms let other users view and fork a public repo on GitHub. They don't cover redistribution elsewhere, such as Steam.
- The Workshop description shares the repo for modders to learn from ("you might be interested in checking out my GitHub rep"). It grants no reuse rights.
- **Conclusion: you aren't clearly free to fork and re-upload.** Re-uploading the meshes, textures, icons or text without permission could get the item taken down, and it would go against Workshop community norms.

**What you need, in order of preference:**
1. **Written permission from sukunabikona.** Ask for it yourself, either in a Workshop comment or in a GitHub issue on `minorunara/timberborn-modding`. The best answer is that they add a licence to the repo (MIT or CC BY for the assets); a public reply saying you may port and re-upload with credit also works. Keep a link or screenshot of the reply. Translators' text (ruRU by Ginfuyou, deDE by juf0816) is covered only if the author's permission covers it. Otherwise, credit and ask them as well.
2. **Without a reply, rebuild it clean-room.** That means a new mod name, new Id and new Workshop item, plus new meshes, textures, icons and localisation text written from scratch. Use the original only as functional inspiration (torii gates and lanterns are generic real-world subjects). Don't open the original's models or textures while authoring. The C# would be rewritten either way (§4), so the code isn't the obstacle; the art is.

Some files look like copies or edits of vanilla assets rather than the author's own work: `WIndowsAtlas_*`, `BaseMetal_*`, `FactionLogo*` and the `Shader Graphs_EnvironmentURP.shader` graph. In either route, reference vanilla materials and the modding kit's shaders (`StreamingAssets\Modding\Shaders.zip`) rather than shipping copies. A stray `DEVICE.XML` (unrelated device-firmware info) sits in the mod folder. Leave it out of any port.

## 4. Technical breakage

**Built against:** game 0.7.0.0 (Update 7), Unity 6000.0.46f1, and the Mechanistry modding-tools fork as of 2025-05-07.
**Current:** game 1.1.2.8. Upstream modding tools are on Unity **6000.5.11f1**, last commit 2026-11-02. The asset bundle and shader must be rebuilt with a matching Unity version.

### C# (2 assemblies, 5 files, no Harmony)

| Used in mod | 1.1.2.8 status | Replacement |
| --- | --- | --- |
| `Timberborn.Buildings.BuildingLighting` (`GetComponent`, `GetBuildingLightToggle()`, `SetLightingStrength(float)`) | **Removed** — not in `Timberborn.Buildings.dll` | `Timberborn.Illumination.Illuminator` (`CreateToggle()`, `SetStrength(float)`) |
| `Timberborn.Buildings.BuildingLightToggle` (`TurnOn/TurnOff`) | **Removed** — the crash cause | `Timberborn.Illumination.IlluminatorToggle` (`TurnOn/TurnOff/Toggle/Disable/Enable`) |
| Whole `DayNightLightCycleWithSpotLight` behaviour | — | Vanilla `NightTimeLightControllerSpec` + `CustomizableIlluminatorSpec` (`Timberborn.IlluminationUI`/`Illumination`), the same setup the vanilla lantern uses. This drops the staggered edge-of-map wave and the fade. Keeping those needs a small custom `BaseComponent` that drives `Illuminator.CreateToggle()` and `SetStrength`. |
| `targetLight` (Unity `Light` on the prefab) | Prefab model gone | `TemplateAttachmentsSpec` (attachment prefab from the asset bundle) + `IlluminatorLightObjectsSpec { AttachmentIds }`. `IlluminatorLightObjects.GetLights(id)` returns the lights. |
| `MaterialColorer` (injected, unused) | Changed: `EnableLighting(BaseComponent, float?)`, `SetLightingColor(BaseComponent, Color)` | Not needed |
| `MonoBehaviour` + `[Inject] InjectDependencies(...)` + `Start/Update` on prefabs | **Model replaced.** 1.x entities are `BaseComponent` classes with constructor injection, created from specs. | Subclass `BaseComponent`. Implement `IAwakableComponent`/`IInitializableEntity`, and `IUpdatableComponent` for per-frame sway. Register with `MultiBind<TemplateModule>()` and `builder.AddDecorator<MySpec, MyComponent>()`, and add a `record MySpec : ComponentSpec` entry to the blueprint. |
| `IFinishedStateListener` (`Timberborn.BlockSystem`) | Unchanged | — |
| `EventBus`, `[OnEvent]`, `NighttimeStartEvent`, `DaytimeStartEvent`, `IDayNightCycle.IsNighttime` | Unchanged | — |
| `WindService.WindDirection` / `WindStrength` (`Timberborn.WindSystem`) | Unchanged | — |
| `BlockObject.Coordinates` | Present | — |
| Bindito `IConfigurator.Configure(IContainerDefinition)` with `[Context("Game")]` and `[Context("MainMenu")]` | Still present | Vanilla now uses the abstract `Configurator` class (`protected override void Configure()`); either works. Bind the new component `AsTransient()`. |
| `ModSettings.Core.ModSettingsOwner(ISettings, ModSettingsOwnerRegistry, ModRepository)` and `ModSetting<bool>` | Constructor and `ModId`/`HeaderLocKey`/`Order` unchanged in ModSettings 1.0.13 | Recompile against `version-1.0`. Check `ModSettingDescriptor.CreateLocalized(...).SetLocalizedTooltip` in `ModSettings.Common.dll` at build time; it wasn't decompiled. |

### Data, spec and blueprint format

| Mod file / field | 1.1.2.8 | Replacement |
| --- | --- | --- |
| `Data/Blueprints/**/*.json` (plain `.json`) | Loader detects blueprints only by the `BlueprintAsset.FullExtension` suffix (`.blueprint.json`) | Rename to `*.blueprint.json`. The `Data/` prefix isn't needed; the official templates put folders at the mod root. |
| 13 Unity prefabs in the asset bundle (`*.Folktails.prefab`, `*.IronTeeth.prefab`) holding `BuildingSpec`, `BlockObjectSpec`, `PlaceableBlockObjectSpec`, `LabeledEntitySpec`, `RangedEffectBuildingSpec`, `ContinuousEffectBuildingSpec`, model hierarchy | **Prefab buildings removed** | One `.blueprint.json` per building, following vanilla `Buildings/Decoration/Lantern/Lantern.Folktails.blueprint.json`: `TemplateSpec`, `BuildingModelSpec`, `Children."#Finished".TimbermeshSpec.Model`, `CollidersSpec`, `#Unfinished` with `ConstructionBase1x1#nested`. The values (`_buildingCost`, `_scienceCost`, `_size`, `_matterBelow`, `_effectRadius`, `_needId`/`_pointsPerHour`, loc keys) are readable in the prefab YAML, so this is transcription, not reverse-engineering. |
| `PrefabGroupSpec { Id, Paths#append }` | **Removed** | `TemplateCollectionSpec { CollectionId: "Buildings.Folktails", Blueprints#append: [...] }`, and the same for `Buildings.IronTeeth` |
| `MaterialGroupSpec { Id: "Common", Paths#append }` | **Removed** | `MaterialCollectionSpec { CollectionId: "Common", Materials#append: [...] }` |
| `FactionSpec.Needs#append` | **Removed** (faction now has `NeedCollectionIds`) | `NeedCollectionSpec { CollectionId: "Folktails", Needs#append: [...] }` (and IronTeeth) |
| `NeedSpec` fields `CriticalNeedType`, `CriticalSpriteName`, `CriticalDescriptionLocKey`, `DeathOnMinValue`, `DeathMessageLocKey`, `HideWhenInactive` | **Removed** from `Timberborn.NeedSpecs.NeedSpec` | Drop them. Keep `Id`, `BackwardCompatibleIds`, `Order`, `NeedGroupId`, `CharacterType`, values, `Wastable`, `DisplayNameLocKey`, `FavorableWellbeing`. `HoursWarningThreshold` and `UnfavorableWellbeing` are new (vanilla uses 0). |
| `ToolGroupSpec { Id, GroupId: "Decoration", ... }` and `TimberApiToolGroupSpec` | **Removed.** `BlockObjectToolGroupSpec` (`Timberborn.BlockObjectTools`) has no parent field, and TimberApi is deprecated. | Two top-level `BlockObjectToolGroupSpec` groups, or put everything in `Decoration` with `ToolOrder` values. Sub-groups under Decoration aren't available in vanilla. |
| Iron Teeth use of Folktails materials (Append Vanilla Resources) | Still a separate mod | Append the custom materials to `MaterialCollection.Common`, and refer only to Common/IronTeeth vanilla materials, to drop the dependency |
| `Data/Localizations/*.txt` (CSV body `ID,Text,Comment`) | `.txt`/`.csv` both accepted; templates use `Localizations/enUS.csv` | Move and rename to `Localizations/xxXX.csv`. The enUS file has mojibake (`â€”`); re-save as UTF-8. |
| `manifest.json` | Same schema | `MinimumGameVersion: "1.1.0.0"`. Remove TimberApi and AppendVanillaMaterials from `RequiredMods`; keep `eMka.ModSettings` (or drop it if the sway toggle goes). Use `version-1.1/` folders if the mod also keeps old builds. |
| `.timbermesh` models, PNG icons | Still supported (`ModTimbermeshConverter`, `ModSpriteConverter`) | Reuse with permission. Icons may need `.png.meta.json` sprite settings, as in BerryJam. |
| Asset bundles (`AssetBundles/`, `_win`/`_mac` suffix) | Still supported (`ModAssetBundleLoader`) | Rebuild in Unity 6000.5.11f1 with the current modding tools. Keep only materials, shader and light-attachment prefabs in it. |

**Save compatibility:** keep the template names (`PaperLantern.Folktails` and so on) and need IDs (`OrdinaryToriiGate`/`GorgeousToriiGate`/`GreatToriiGate`) the same, or list the old names in `TemplateSpec.BackwardCompatibleTemplateNames` and `NeedSpec.BackwardCompatibleIds`, so old saves keep their buildings.

**Effort: medium, roughly 2–4 focused sessions**
- C#: small. The lighting wave and fade become one `BaseComponent` of about 100 lines, or zero lines if you use vanilla `NightTimeLightController`. The wind sway moves almost unchanged into a `BaseComponent` with `IUpdatableComponent`. It finds `#Empty*` child transforms of the instantiated model, so check that the timbermesh keeps those node names. The ModSettings class needs only a recompile.
- Data: medium. 13 blueprints, three need files, collections, tool groups, localisation and manifest. The main risk is getting each building's block layout and colliders right.
- Assets: medium. Rebuild the bundle with the new Unity version. Port the spot-light attachments and custom materials. Check that the custom shader still renders under the 1.x URP; if not, switch to a kit shader.
- It isn't a rewrite: no Harmony patches, no UI code, and every gameplay hook it needs has a 1.x equivalent.

## 5. Recommended adoption plan

**Project folder:** `E:\Coding\Timberborn\ToriiGatesAndLanterns\` (PascalCase, matching `HarnessSpike`). For a clean-room build, use a new name such as `E:\Coding\Timberborn\ShrineGatesAndLanterns\`.

**Step 0: ask for permission (you do this).** Post a Workshop comment or open a GitHub issue asking sukunabikona to (a) add a licence to the repo, or (b) confirm in writing that you may port it to 1.x and publish an unofficial update with credit. Mention that you'll step back or hand it back if they return. Wait a reasonable time, such as 2–4 weeks; the profile is private and the author was last active in May 2025.

**Track A: with permission (port)**
- **Keep:** all `.timbermesh` models, icons, textures/materials (rebuilt in the bundle), localisation keys and text, need IDs, template names, balance values, and the original `Id` `ToriiLanterns`. If you publish as a new item that the original's subscribers will run side by side with the original, use a distinct Id such as `ToriiLanterns.Unofficial`.
- **Rewrite:**
  - `DayNightLightCycleWithSpotLight` as a `BaseComponent` decorator, or replace it with vanilla `NightTimeLightControllerSpec` + `CustomizableIlluminatorSpec`, which also gives players colour customisation.
  - `WindSwingAnimator` as a `BaseComponent`.
  - All blueprints in 1.x format.
  - The tool groups as vanilla `BlockObjectToolGroupSpec`.
  - The manifest, dropping TimberApi and Append Vanilla Resources.
- **Publish:** as a separate Workshop item, "Torii Gates and Lanterns (Unofficial 1.x Update)". Don't add the original as a required item.
- **Credit wording** (description and README). Superseded: the author never replied, and the port relies on the original's GPLv3 licence instead (see `permission.md`). The shipped credits are in the README.
  > Unofficial Timberborn 1.x update of [Torii Gates and Lanterns](https://steamcommunity.com/sharedfiles/filedetails/?id=3370688565) by sukunabikona, [with their permission, if granted]. All models, textures and original design are sukunabikona's work; source: https://github.com/minorunara/timberborn-modding. Russian translation by Ginfuyou, German translation by juf0816. Ported and maintained by Kylo. If the original author resumes updates, please use their version.

  Keep the original copyright with sukunabikona in your repo's licence file, using whatever licence they grant, and add your own copyright line for the port code.

**Track B: no reply or permission refused (clean-room)**
- New name, new Id, new Workshop item, and no reference to the original's files.
- Model new gates and lanterns in Blender with the official kit (`TimberbornExampleModels.blend`, `Shaders.zip`).
- Reuse only the idea and the vanilla APIs above.
- Credit as inspiration only: "Inspired by sukunabikona's Torii Gates and Lanterns."

**Either track:** start from the official 1.x template (`StreamingAssets\Modding\ModTemplates\BerryJam` and upstream `mechanistry/timberborn-modding`). Then test one lantern end to end before converting the other twelve buildings: place it, build it, check that it lights at night and turns off by day, check the sway, and check the need effect.
