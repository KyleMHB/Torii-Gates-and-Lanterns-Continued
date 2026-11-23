# API verification: Torii Gates and Lanterns port to Timberborn 1.1.2.8

Checked against game build `1.1.2.8-ffc2de0-sw` (`StreamingAssets/Version.txt`). Sources:

- Decompiled code in `E:\Coding\Timberborn\_decompiled` (paths below are relative to it).
- Vanilla blueprints from `StreamingAssets/Modding/Blueprints.zip` (cited as `bp/...`). The original extraction was temporary; extract the zip again to follow a citation.
- `StreamingAssets/Modding/Shaders.zip`, also extracted temporarily; extract it again to follow a citation.
- The BerryJam template.
- The original mod source in `_research\timberborn-modding\Assets\Mods\Lantern` (cited as `orig/...`).

## 1. Vanilla Lantern blueprint: confirmed, with one correction

**Correction:** the vanilla lantern has no Unity `Light`. It uses `NightTimeLightControllerSpec` and `CustomizableIlluminatorSpec` only. There is no `IlluminatorLightObjectsSpec` and no `TemplateAttachmentsSpec`. Its glow comes from the material: `Illuminator.UpdateStrength` calls `MaterialColorer.EnableLighting(this, _strength)`, and the `_LightingColor` shader property is driven through the `Illuminator -> MaterialLightingRenderers` decorator.

**Files:**

- `bp/Buildings/Decoration/Lantern/Lantern.Folktails.blueprint.json`
- `bp/Buildings/Decoration/Lantern/Lantern.IronTeeth.blueprint.json`. This is identical to the Folktails file except for `TemplateName`, the model paths and the collider numbers.
- `bp/Needs/Need.Beaver.Lantern.blueprint.json`

**Component chain:**

- In `Timberborn.IlluminationUI/.../IlluminationUIConfigurator.cs`:
  - `AddDecorator<NightTimeLightControllerSpec, NightTimeLightController>()`
  - `AddDecorator<NightTimeLightController, Illuminator>()`
- In `Timberborn.Illumination/.../IlluminationConfigurator.cs`:
  - `CustomizableIlluminatorSpec -> CustomizableIlluminator -> Illuminator`
  - `IlluminatorLightObjectsSpec -> IlluminatorLightObjects -> Illuminator`
  - `Illuminator -> MaterialLightingRenderers`
- `NightTimeLightController` (`BaseComponent, IFinishedStateListener`, 50 lines) is the whole vanilla day/night logic:
  - `OnEnterFinishedState`: `GetComponent<Illuminator>().CreateToggle()`, `_eventBus.Register(this)`, and turn the light on if `_dayNightCycle.IsNighttime`.
  - `[OnEvent] NighttimeStartEvent`: `TurnOn()`.
  - `[OnEvent] DaytimeStartEvent`: `TurnOff()`.

**Need effect:**

- `RangedEffectBuildingSpec { int EffectRadius }` (`Timberborn.RangedEffectSystem/RangedEffectBuildingSpec.cs`)
- `ContinuousEffectBuildingSpec { ImmutableArray<ContinuousEffectSpec> Effects }`
- `ContinuousEffectSpec { string NeedId, float PointsPerHour, bool SatisfyToMaxValue }` (`Timberborn.NeedSpecs/ContinuousEffectSpec.cs`)

**Child structure:**

- `BuildingModelSpec` sets `FinishedModelName "#Finished"` and `UnfinishedModelName "#Unfinished"`.
- `Children."#Finished"` holds `TimbermeshSpec.Model` and `CollidersSpec`.
- `Children."#Unfinished".Children` holds:
  - `"ConstructionBase1x1#nested": { BlueprintPath: "ConstructionBases/ConstructionBase1x1/ConstructionBase1x1.blueprint" }`
  - `ConstructionStage0`, with its own `TimbermeshSpec` and `CollidersSpec`.
- `ConstructionSiteProgressVisualizerSpec.ProgressThresholds` is `[0.0]`, matching the single stage.

**A vanilla building that has a real Light**, as an example for the spotlight:

- `bp/Buildings/Decoration/Brazier/Brazier.IronTeeth.blueprint.json` uses `TemplateAttachmentsSpec`:

  ```json
  { "Attachments": [ { "AttachmentId": "Fire", "Prefab": "Buildings/Decoration/Brazier/BrazierFire", "Parent": "#Finished", "Position": {...}, "Rotation": {...}, "Scale": {...}, "CreateInstantly": true } ] }
  ```

- `IlluminatorLightObjectsSpec { "AttachmentIds": ["Fire"] }` appears in `bp/Buildings/Monuments/BrazierOfBonding/BrazierOfBonding.Folktails.blueprint.json`, along with other buildings: Campfire, Agora and DistrictCenter.
- `AttachmentDefinition.Prefab` is `AssetRef<GameObject>`, so the prefab must come from game resources or a mod asset bundle.
- `IlluminatorLightObjects.InitializeEntity` throws `NotSupportedException("No lights found ...")` if the attachments hold no `Light` component.

Folktails lantern blueprint, verbatim:

```json
{
  "BuildingSpec": {
    "SelectionSoundName": "Default",
    "LoopingSoundName": "",
    "BuildingCost": [ { "Id": "Log", "Amount": 2 }, { "Id": "Plank", "Amount": 4 } ],
    "ScienceCost": 100,
    "PlaceFinished": false,
    "FinishableWithBeaversOnSite": false,
    "DrawRangeBoundsOnIt": false
  },
  "TemplateSpec": {
    "TemplateName": "Lantern.Folktails",
    "BackwardCompatibleTemplateNames": [],
    "RequiredFeatureToggle": "",
    "DisablingFeatureToggle": ""
  },
  "BuildingModelSpec": {
    "FinishedModelName": "#Finished",
    "UnfinishedModelName": "#Unfinished",
    "FinishedUncoveredModelName": "",
    "UndergroundModelName": "",
    "ConstructionModeModel": "Finished",
    "UndergroundModelDepth": 0
  },
  "BlockObjectSpec": {
    "Size": { "X": 1, "Y": 1, "Z": 2 },
    "Blocks": [
      { "MatterBelow": "GroundOrStackable", "Occupations": "Bottom, Top, Path, Middle", "Stackable": "None", "OccupyAllBelow": false, "Underground": false },
      { "MatterBelow": "Any", "Occupations": "Floor, Bottom, Path, Middle", "Stackable": "None", "OccupyAllBelow": false, "Underground": false }
    ],
    "Entrance": { "HasEntrance": false, "Coordinates": { "X": 0, "Y": 0, "Z": 0 } },
    "BaseZ": 0,
    "Overridable": false,
    "Flippable": false
  },
  "PlaceableBlockObjectSpec": {
    "ToolGroupId": "Decoration",
    "ToolOrder": 20,
    "ToolShape": "Square",
    "Layout": "Single",
    "CustomPivot": { "HasCustomPivot": false, "Coordinates": { "X": 0.0, "Y": 0.0, "Z": 0.0 } },
    "CanBeAttachedToTerrainSide": false,
    "DevModeTool": false
  },
  "LabeledEntitySpec": {
    "DisplayNameLocKey": "Building.Lantern.DisplayName",
    "DescriptionLocKey": "Building.Lantern.Description",
    "FlavorDescriptionLocKey": "Building.Lantern.FlavorDescription",
    "Icon": "Buildings/Decoration/Lantern/LanternIcon"
  },
  "NightTimeLightControllerSpec": {},
  "RangedEffectBuildingSpec": { "EffectRadius": 1 },
  "ContinuousEffectBuildingSpec": {
    "Effects": [ { "NeedId": "Lantern", "PointsPerHour": 0.64, "SatisfyToMaxValue": false } ]
  },
  "ConstructionSiteProgressVisualizerSpec": { "ProgressThresholds": [ 0.0 ] },
  "CustomizableIlluminatorSpec": {},
  "Children": {
    "#Finished": {
      "TimbermeshSpec": { "Model": "Buildings/Decoration/Lantern/Lantern.Folktails.Model" },
      "CollidersSpec": {
        "BoxColliders": [
          { "Center": { "X": 0.5, "Y": 0.07711796, "Z": 0.5 }, "Size": { "X": 0.6248417, "Y": 0.154235914, "Z": 0.6268972 } },
          { "Center": { "X": 0.5, "Y": 0.928436637, "Z": 0.6182387 }, "Size": { "X": 0.158192873, "Y": 1.85687327, "Z": 0.1634016 } },
          { "Center": { "X": 0.5, "Y": 1.377355, "Z": 0.309241623 }, "Size": { "X": 0.2431277, "Y": 0.781689644, "Z": 0.239012718 } }
        ],
        "SphereColliders": [],
        "CapsuleColliders": []
      }
    },
    "#Unfinished": {
      "Children": {
        "ConstructionBase1x1#nested": {
          "BlueprintPath": "ConstructionBases/ConstructionBase1x1/ConstructionBase1x1.blueprint"
        },
        "ConstructionStage0": {
          "TimbermeshSpec": { "Model": "Buildings/Decoration/Lantern/Lantern.Folktails.ConstructionStage0.Model" },
          "CollidersSpec": {
            "BoxColliders": [
              { "Center": { "X": 0.5, "Y": 0.05, "Z": 0.5 }, "Size": { "X": 1.0, "Y": 0.1, "Z": 1.0 } },
              { "Center": { "X": 0.501479864, "Y": 0.9762613, "Z": 0.6290753 }, "Size": { "X": 0.175080359, "Y": 1.759638, "Z": 0.169145823 } }
            ],
            "SphereColliders": [],
            "CapsuleColliders": []
          }
        }
      }
    }
  }
}
```

Lantern need (`bp/Needs/Need.Beaver.Lantern.blueprint.json`):

- `Id "Lantern"`, `Order 20`, `NeedGroupId "Aesthetics"`, `CharacterType "Beaver"`
- `StartingValue 0`, `MinimumValue 0`, `MaximumValue 1`, `DailyDelta -0.4`
- `ImportanceMultiplier 1`, `Effectiveness 1`, `Wastable true`, `HoursWarningThreshold 0`
- `DisplayNameLocKey "Building.Lantern.DisplayName"`, `FavorableWellbeing 1`, `UnfavorableWellbeing 0`

## 2. Gate template, a decoration with its own need in a radius: confirmed

Use `bp/Buildings/Decoration/BeaverStatue/BeaverStatue.Folktails.blueprint.json`. It's a plain decoration that uses only these specs:

- `BuildingSpec`, `BuildingModelSpec`, `TemplateSpec`, `BlockObjectSpec`
- `PlaceableBlockObjectSpec` (`ToolGroupId "Decoration"`, `ToolOrder 50`)
- `LabeledEntitySpec`
- `RangedEffectBuildingSpec { EffectRadius: 3 }`
- `ContinuousEffectBuildingSpec { Effects: [{ NeedId: "BeaverStatue", PointsPerHour: 0.64, SatisfyToMaxValue: false }] }`
- `ConstructionSiteProgressVisualizerSpec`
- `Children` laid out the same way as the lantern, with `ConstructionBase1x1#nested`

Its need, `bp/Needs/Need.Beaver.BeaverStatue.blueprint.json`, has `NeedGroupId "Aesthetics"`, `Order 51`, `DailyDelta -0.4` and `FavorableWellbeing 2`.

Other Aesthetics needs: BeaverBust, Bell, Brazier, BulletinPole, DecorativeClock, Lantern, Roof, Scarecrow, Shrub and Weathervane. For a building larger than 1x1, see `Roof2x2` and the larger roofs for multi-block `BlockObjectSpec` layouts.

## 3. Need definition, faction attachment and appending: confirmed and refined

**`NeedSpec` fields** (`Timberborn.NeedSpecs/NeedSpec.cs`): `Id`, `BackwardCompatibleIds`, `Order`, `NeedGroupId`, `CharacterType`, `DisplayNameLocKey`, `StartingValue`, `MinimumValue`, `MaximumValue`, `DailyDelta`, `ImportanceMultiplier`, `Effectiveness`, `Wastable`, `HoursWarningThreshold`, plus private `FavorableWellbeing` and `UnfavorableWellbeing`, both `[Serialize]`. The 0.7 critical and death fields are gone.

**NeedGroup ids** (`bp/NeedGroups/`): `Aesthetics` (Order 50), `Awe`, `BasicNeed`, `Boosts`, `Fun`, `Nutrition`, `Other` and `SocialLife`.

**Faction attachment:**

- `bp/Factions/Faction.IronTeeth.blueprint.json` gives:
  - `NeedCollectionIds: ["IronTeeth"]`
  - `MaterialCollectionIds: ["IronTeeth"]`
  - `TemplateCollectionIds: ["Buildings.IronTeeth", ...]`
- Folktails uses the same keys with Folktails ids.
- `CommonNeedCollectionIdsProvider` always adds `"Common"`.
- Vanilla `NeedCollection.Common` already lists the shared aesthetics: `Lantern` and `Shrub` are in Common, not in the faction lists.
- `FactionNeedService.Load` merges the `Needs` of **every** `NeedCollectionSpec` whose `CollectionId` is in the active set.
- **Recommendation:** put the three gate needs in one `NeedCollectionSpec { CollectionId: "Common", Needs: [...] }` file. That covers both factions, as vanilla does for Lantern.

**Append mechanics:**

- **Correction to the report's framing:** the collection services select specs by `CollectionId`, not by file. `TemplateCollectionService.Load`, `FactionNeedService.Load` and `MaterialRepository.GetMaterials` each loop over `GetSpecs<...>().Where(CollectionId == id)`.
- So a mod file at a **new** path, for example `NeedCollections/NeedCollection.ToriiGates.blueprint.json`, adds to the collection as long as it uses the right `CollectionId`. It needs no `#append`.
- `#append` only matters when the mod file sits at the **same path** as the vanilla file, where it merges into that file. Without `#append` at the vanilla path, the mod's list **replaces** the vanilla list.
- BerryJam uses `NeedCollection/NeedCollection.Folktails.blueprint.json`, a singular folder and therefore a new path, with `Needs#append`. It also uses `TemplateCollections/TemplateCollection.Buildings.Folktails.blueprint.json`, the vanilla path, with `Blueprints#append`. Both work.
- The safest pattern is `#append` at the vanilla path, as BerryJam does.
- Keywords are defined in `Timberborn.SerializationSystem/JsonKeywords.cs`: `#append`, `#remove`, `#delete`, `#nested`.
- The file extension must be `.blueprint.json` (`ModBlueprintConverter.CanConvert` checks `BlueprintAsset.FullExtension`). `.optional.blueprint.json` applies only when the base file exists (`BlueprintFileBundleLoader`).

## 4. Tool groups: confirmed. No sub-groups in vanilla.

**Spec types:**

- `BlockObjectToolGroupSpec` (`Timberborn.BlockObjectTools/BlockObjectToolGroupSpec.cs`) has `Id`, `Order`, `NameLocKey`, `Icon` (`AssetRef<Sprite>`) and `FallbackGroup`. It has no parent or group field.
- `ToolGroupSpec` (`Timberborn.ToolSystem/ToolGroupSpec.cs`) has only `Id`, `DisplayNameLocKey` and `Icon`.
- Vanilla `ToolGroupSpec` files (`bp/ToolGroups/*`: Forestry, TreeCutting, Fields and others) are for planting and other tools, not buildings.

**How the bottom bar is built:**

- `BlockObjectToolGroupButtonFactory.Create` builds one `ToolGroupButton` per `BlockObjectToolGroupSpec`.
- It fills that button with `PlaceableBlockObjectSpecService.GetBlockObjects(group)`, which filters on `spec.ToolGroupId == group.Id` and orders by `ToolOrder`, then by `DisplayNameLocKey`.
- It returns `BottomBarElement.CreateMultiLevel(root, toolButtons)`. That's two levels: group, then tools.
- Nesting a group under Decoration needs custom UI code or Harmony. It isn't possible with data alone.

**Assigning buildings:**

- `PlaceableBlockObjectSpec` has `ToolGroupId`, `ToolOrder`, `ToolShape`, `Layout`, `CustomPivot`, `CanBeAttachedToTerrainSide` and `DevModeTool`.
- `GetBlockObjectsWithoutValidGroup` collects buildings whose `ToolGroupId` matches no group; those fall into the group flagged `FallbackGroup`.

**Choices:**

- Add two new top-level `BlockObjectToolGroupSpec` files, `Lanterns` and `ToriiGates`, with `Order` near Decoration's 110. Vanilla orders run: Wood 60, Metal 65, Decoration 110.
- Or use `ToolGroupId "Decoration"` with `ToolOrder` values. Vanilla decorations use 10–120.

## 5. Template and material collections: confirmed, with a significant risk

**Template collections:**

- `TemplateCollectionSpec { CollectionId, ImmutableArray<AssetRef<BlueprintAsset>> Blueprints }`
- Vanilla ids include `Buildings.Folktails` and `Buildings.IronTeeth`.
- Several vanilla files use `"Common"`, for example `TemplateCollection.Buildings.Common`, and `CommonTemplateCollectionIdProvider` always loads `Common`.
- So a building that both factions use can go into `CollectionId "Common"` once, or into both faction collections. Only one faction is active, so there's no duplicate-template error.
- Entries are blueprint paths without `.json`, for example `"Buildings/Food/JamStove/JamStove.Folktails.blueprint"`.

**Material collections:**

- `MaterialCollectionSpec { CollectionId, ImmutableArray<AssetRef<Material>> Materials }`
- Ids: `Common`, `Folktails`, `IronTeeth` (`bp/MaterialCollections/`).
- `MaterialRepository` loads only `Common` (`CommonMaterialCollectionIdsProvider`) plus the current faction's `MaterialCollectionIds` (`FactionMaterialCollectionIdsProvider`).
- `GetMaterial(name)` throws `ArgumentException("Material X not found in repository.")`.
- `Load` throws if two different `Material` objects share a name (`TryAdd`, after `.Distinct()`).

**Iron Teeth and Folktails materials:**

- Iron Teeth buildings can't use Folktails materials unless those materials are added to `Common`.
- **The original models mix factions.** Zlib-decompressing the `.timbermesh` files and reading their strings found:

  | Model | Materials |
  | --- | --- |
  | GardenLantern | `BaseWood_Brown.Folktails`, `PlasteredWood_Orange.IronTeeth`, `RoofPlanks.IronTeeth`, `PaperLantern` |
  | IndoorLantern | `BaseWood_Brown.Folktails`, `PaperLantern` |
  | ModernLantern1 | `WindowsAtlas.Folktails` |
  | ModernLantern2 | `BaseWood_Indigo.IronTeeth`, `Details.Folktails`, `PaperLantern` |
  | PaperLantern | `BaseWood_Brown.Folktails`, `BaseWood_Indigo.IronTeeth`, `Details.Folktails`, `PaperLanternRed` |
  | StreetLantern | `BaseWood_Brown.Folktails`, `PaperLantern` |
  | Demo / Primitive / Simple gates | `BaseWood_Brown.Folktails`, `BaseWood_White.Folktails` |
  | TreatedToriiGate | `BaseWood_Indigo.IronTeeth`, `Details.Folktails`, `Paper.Folktails`, `PlasteredWood_Orange.IronTeeth` |
  | HugeToriiGateFT | `FactionLogoTorii`, `PlasteredWood_Orange.IronTeeth`, `RoofPlanks.IronTeeth` |
  | HugeToriiGateIT | `FactionLogoTorii`, `HugeToriiMetal` |
  | IronToriiGate | `BaseMetal.IronTeeth` |

- So **every** faction's game needs some materials from the other faction. The fix needs no re-export: add a mod `MaterialCollectionSpec { CollectionId: "Common", Materials: [...] }` listing these vanilla paths plus the mod's custom materials:
  - `Materials/UberAtlas/Materials/Folktails/BaseWood_Brown.Folktails`
  - `.../Folktails/BaseWood_White.Folktails`
  - `.../Folktails/Details.Folktails`
  - `.../Folktails/Paper.Folktails`
  - `.../Folktails/WindowsAtlas.Folktails`
  - `.../IronTeeth/BaseWood_Indigo.IronTeeth`
  - `.../IronTeeth/PlasteredWood_Orange.IronTeeth`
  - `.../IronTeeth/RoofPlanks.IronTeeth`
  - `.../IronTeeth/BaseMetal.IronTeeth`

  The paths were checked in `bp/MaterialCollections/MaterialCollection.{Folktails,IronTeeth}.blueprint.json`.
- **Risk (unverified at runtime):** in a Folktails game, `BaseWood_Brown.Folktails` then arrives from both the Folktails and Common collections.
  - `Distinct()` removes the duplicate only if `AssetRef.Asset` (a `Lazy` loading through `IAssetLoader`) returns the same `Material` instance both times. `Resources.Load` normally does.
  - If it doesn't, `Load` throws "already loaded".
  - Test this first in game, in both factions.
- Original 0.7 setup: the Iron Teeth `PrefabGroup` reused the `*.Folktails` prefabs (`orig/Data/Blueprints/PrefabGroup/PrefabGroupSpecification.Buildings.IronTeeth.json`). Only HugeToriiGate and IronToriiGate had `.IronTeeth` variants.

## 6. Code components: confirmed

Interfaces and where they live:

| Interface or type | Where |
| --- | --- |
| `BaseComponent` | `Timberborn.BaseComponentSystem/BaseComponent.cs`. Members: `GameObject`, `Transform`, `Name`, `Enabled`, `EnableComponent()`, `DisableComponent()`, `GetComponent<T>()`, `TryGetComponent`, `HasComponent`, `GetComponentInChildren<T>()`. Constructor injection. |
| `IAwakableComponent.Awake()`, `IUpdatableComponent.Update()` | `Timberborn.BaseComponentSystem` |
| `IInitializableEntity.InitializeEntity()`, `IPostInitializableEntity`, `IPreInitializableEntity` | `Timberborn.EntitySystem` |
| `IFinishedStateListener` (`OnEnterFinishedState`, `OnExitFinishedState`) | `Timberborn.BlockSystem` |
| `EventBus` (`Register`, `Unregister`), `[OnEvent]` | `Timberborn.SingletonSystem` |
| `NighttimeStartEvent`, `DaytimeStartEvent`, `IDayNightCycle` | `Timberborn.TimeSystem`. `IDayNightCycle` has `IsNighttime`, `IsDaytime`, `HoursPassedToday`, `DayProgress`, `HoursToNextStartOf`, `SecondsToHours` and others. |
| `WindService` | `Timberborn.WindSystem`, a singleton. `float WindStrength`, `Vector2 WindDirection`, `bool IsForcedWind`. |

**Illuminator API:**

- `Illuminator` (`Timberborn.Illumination`):
  - `CreateToggle()` returns an `IlluminatorToggle`.
  - `SetStrength(float)` passes the strength to `MaterialColorer.EnableLighting(this, strength)` while the light is on.
  - `CreateColorizer(int priority)`.
  - The light is on when any toggle is on and no toggle has called `Disable()`.
- `IlluminatorToggle` has `TurnOn`, `TurnOff`, `Toggle()`, `Toggle(bool)`, `Disable` and `Enable`. Its constructor is internal.
- `IlluminatorLightObjects.GetLights(attachmentId)` returns `ReadOnlyList<Light>`. `SetActive` is internal and only switches `Light.enabled`.
- **Fading Unity Light intensity** has to be done by the mod's own component on the lights from `GetLights`.

**Registering a component.** The shortest vanilla example is `Timberborn.WindSystem/WindSystemConfigurator.cs`:

```csharp
[Context("Game")] [Context("MapEditor")]
internal class WindSystemConfigurator : Configurator {
  protected override void Configure() {
    Bind<WindRotationAnimator>().AsTransient();
    MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
  }
  private static TemplateModule ProvideTemplateModule() {
    var b = new TemplateModule.Builder();
    b.AddDecorator<WindRotationAnimatorSpec, WindRotationAnimator>();
    return b.Build();
  }
}
```

`TemplateModule.Builder` (`Timberborn.TemplateInstantiation`) also has `AddDedicatedDecorator`.

**Reaching the model's child transforms:**

- `Timberborn.WindSystem/WindRotationAnimator.cs` is a vanilla wind-animated decoration (the Weathervane). It's the closest model for the sway component.
- It implements `BaseComponent, IAwakableComponent, IUpdatableComponent, IInitializableEntity, IFinishedStateListener`.
- `Awake` calls `DisableComponent()`. `InitializeEntity` finds transforms with `base.GameObject.FindChildTransform(name)`, from `Timberborn.Common/GameObjectExtensions.cs`. That file also has `GetAllChildren()` and `GetDirectChildren()`.
- `OnEnterFinishedState` calls `EnableComponent()`, so `Update` runs only while the building is finished.
- `Update` scales by `Time.deltaTime * NonlinearAnimationManager.SpeedMultiplier * _windService.WindStrength`, and the angle comes from `Vector2.SignedAngle(Vector2.down, WindDirection)`, which matches the original's formula.
- For `#Empty*` prefix matching, use `GameObject.GetAllChildren().Where(go => go.name.StartsWith("#Empty"))`.
- Timbermesh nodes keep their names: `TimbermeshImporter` creates `new GameObject(node.Name)`.

**Custom spec type lookup:** `SpecTypeCache.Create()` scans `AppDomain.CurrentDomain.GetAssemblies()` for non-abstract `ComponentSpec` subclasses, keyed by type name or `[SpecAlias]`. A mod `record XSpec : ComponentSpec` is found if the cache is built after mod DLLs load (see open risk 4).

**A custom fade or wave controller alongside vanilla:**

- `CustomizableIlluminatorSpec` alone already pulls in `Illuminator` via `CustomizableIlluminator`.
- So a mod can drop `NightTimeLightControllerSpec`, keep `CustomizableIlluminatorSpec` (which gives players the colour picker), and add its own `ToriiLightCycleSpec` decorated onto its own `BaseComponent`.
- That component calls `GetComponent<Illuminator>().CreateToggle()` and `SetStrength(t)` from `Update` to fade.

## 7. Asset pipeline: confirmed, with corrections

**Converters bound for loose mod files** (`Timberborn.ModdingAssets/ModdingAssetsConfigurator.cs`, Bootstrapper context):

| File type | Converter |
| --- | --- |
| Sprite (`.png`, `.jpg`) | `ModSpriteConverter`, with an optional `<file>.meta.json`, for example `{ "isSprite": true }` in BerryJam |
| Texture2D | `ModTextureConverter` |
| TextAsset (`.txt`, `.json`, `.xml`, `.csv`) | `ModTextAssetConverter` |
| BinaryData (`.timbermesh`) | `ModTimbermeshConverter`, which wraps the file bytes |
| BlueprintAsset | `ModBlueprintConverter` |

- There is **no Material, Shader or GameObject converter.** Custom materials (PaperLantern, PaperLanternRed, FactionLogoTorii, HugeToriiMetal) and light-attachment prefabs **must ship in an asset bundle**. There's no JSON material path.
- **Asset bundles** (`ModAssetBundleLoader`):
  - The game loads every file in `<mod>/AssetBundles/` except `*.manifest`.
  - Files ending `_win` (or with `_win` before the extension) are skipped on macOS. `_mac` files load only on macOS. Unsuffixed files load everywhere.
  - Bundle asset paths are normalised by `AssetPathHelper.NormalizeAssetPath`: the path after the last `/resources/` (or `assets/`), without extension, lowercased.
  - So `Assets/Mods/X/AssetBundles/Resources/CustomMaterial/PaperLantern.mat` becomes `custommaterial/paperlantern`, matching the original layout.
- **Loose mod files** are keyed by their path relative to the **mod root**, lowercased, without extension (`ModSystemFileProvider.CacheFilesFromMod`).
- **Unity version:**
  - `UnityPlayer.dll` ProductVersion is `6000.5.11f1 (5c3a1087d8e4)`.
  - Upstream `mechanistry/timberborn-modding` `ProjectSettings/ProjectVersion.txt`, fetched from GitHub main, is `6000.5.11f1 (5c3a1087d8e4)`, the same version.
  - The local `_research/timberborn-modding` clone is the author's fork, minorunara, at `6000.0.46f1` (commit 540776617d, 2025-05-09). Don't build with it.
  - The upstream README has no step-by-step build instructions and points to the wiki.
- **Shader:**
  - `Shaders.zip` ships `EnvironmentURP.shadergraph`, which references `_LightingColor`. `MaterialColorer` drives `_LightingColor`, `_EmissionColor` and `_Grayscale`, and `_LightingMap` exists.
  - The original shipped a compiled `Shader Graphs_EnvironmentURP.shader` copied from 0.7. Rebuild the custom materials on the kit's `EnvironmentURP.shadergraph` in 6000.5.11f1.

## 8. Backward-compatible names: confirmed

- `TemplateSpec.BackwardCompatibleTemplateNames`: `TemplateNameMapper.Load` maps every alias to its template, without throwing on duplicate aliases.
- `WorldEntitiesLoader` resolves saved entities through `_templateNameMapper.GetTemplate(templateName)`. That **throws** `TemplateMappingException` for an unknown name, so a missing template breaks the save load rather than dropping the building.
- `NeedSpec.BackwardCompatibleIds`: `Timberborn.NeedSystem/Needs.cs` line 37 falls back to `n.NeedSpec.BackwardCompatibleIds.Contains(needId)`.
- 0.7 template names are the prefab names: `PaperLantern.Folktails`, `IndoorLantern.Folktails`, `StreetLantern.Folktails`, `GardenLantern.Folktails`, `ModernLantern1.Folktails`, `ModernLantern2.Folktails`, `PrimitiveToriiGate.Folktails`, `SimpleToriiGate.Folktails`, `DemoToriiGate.Folktails`, `TreatedToriiGate.Folktails`, `HugeToriiGate.Folktails`, `HugeToriiGate.IronTeeth` and `IronToriiGate.IronTeeth` (`orig/AssetBundles/Resources/Buildings/Decorations/*/*.prefab`).
- Whether a 0.7 save stores exactly that string wasn't verified.
- The timbermesh filenames use the typo `Forktails`. That doesn't matter, because the model path is just a reference.

## 9. Localisation: confirmed, with a correction

- `Timberborn.Localization/LocalizationLoader.cs` calls `_assetLoader.LoadAll<TextAsset>("Localizations")`.
- The language comes from the file name before the first `_`, so `enUS.csv`, `enUS_ToriiGates.csv` and `ruRU.txt` all work. A `_wip` suffix hides mismatch warnings.
- The format is CSV with `ID,Text,Comment` columns (BerryJam `Localizations/enUS.csv`).
- `.txt` and `.csv` are both accepted (`ModTextAssetConverter.ValidExtensions`).
- The default language is `enUS` (`LocalizationCodes.Default`). Mod keys must exist in enUS; other languages fall back to enUS text with a "Missing" warning.
- **Correction:** `Data/Localizations/*.txt` **won't load**. Loose-file keys are relative to the mod root, so the key `data/localizations/enus` doesn't start with `localizations`. The `Data/` folder must go, for localisation and for every other asset path.

## 10. Prior report: errors and gaps

1. **"Vanilla lantern = NightTimeLightControllerSpec + CustomizableIlluminatorSpec, … the same setup the vanilla lantern uses"** is correct. However, that setup has **no light source**: it only tints emissive materials. The original's spotlight needs `TemplateAttachmentsSpec` plus `IlluminatorLightObjectsSpec` and a bundled prefab containing a `Light`. That attachment pattern is what the Brazier and Campfire use, not the Lantern.
2. **"Iron Teeth: append custom materials to Common and refer only to Common/IronTeeth vanilla materials"** misses how often the models mix factions (see §5). Referring "only to Common/IronTeeth" would mean re-texturing the meshes. The better fix is to append the specific vanilla Folktails and IronTeeth material paths to `Common`. A missing material throws, so the building doesn't just look wrong.
3. **"The `Data/` prefix isn't needed"** is understated: with the `Data/` prefix nothing loads (§9).
4. **Needs:** the report says to append to the `Folktails` and `IronTeeth` need collections. Vanilla puts shared aesthetic needs (Lantern, Shrub) in `NeedCollection.Common`. One `Common` entry is simpler.
5. **Collections:** the report omits that a new-path file with a matching `CollectionId` also works (§3), and that a vanilla-path file without `#append` replaces the vanilla list.
6. **"`.timbermesh` models still supported"** is confirmed for loading (`ModTimbermeshConverter` only wraps the bytes). Whether the 0.7-era files parse in 1.1 is still open (risk 1).
7. **Missing:** custom materials and light prefabs **require** an asset bundle; there's no loose-file route. Build it with Unity 6000.5.11f1.
8. **Missing:** an unknown template name in a save throws `TemplateMappingException`, so keeping the exact names or aliases is mandatory, not optional.
9. **Missing:** `IlluminatorLightObjects` throws if an attachment has no `Light`.
10. **Correct as stated:** `BuildingLighting` and `BuildingLightToggle` are gone and replaced by `Illuminator` and `IlluminatorToggle`. `IFinishedStateListener`, `EventBus`, `[OnEvent]`, the day/night events and `WindService` are unchanged. Configurators and decorators work as described. There are no tool-group sub-groups. `NeedSpec` field removals and additions match. The `_win`/`_mac` suffixes are right. The Unity version is 6000.5.11f1.

## Open risks

1. **Do the 0.7 `.timbermesh` files parse in 1.1? Likely yes (unverified in game).**
   - `TimbermeshReader` checks only the zlib header and then deflates; there's no version field check.
   - After decompression, BerryJam's `JamStove.Folktails.Model.timbermesh` (a 1.x template) and the original `PaperLantern.Forktails.Model.timbermesh` start with the same protobuf layout: `1a .. 08 ff..ff 01 12 <len> <name> 1a 00 22 05 25 00`.
   - Load one in game to confirm.
2. **Do the `#Empty*` sway nodes survive? Confirmed.**
   - `TimbermeshImporter` creates `new GameObject(node.Name)` for each node and builds each node's mesh separately (`StaticMeshBuilder.BuildMesh(gameObject, node)`).
   - The only `IModelPostprocessor` is `TimbermeshAnimations/AnimationInitializer`, and nothing in the decompiled code calls `CombineMeshes`.
   - PaperLantern has nodes `#Empty1` to `#Empty4`, and TreatedToriiGate has `#Empty.005` to `#Empty.007`.
   - Rotating those transforms should work. `OptimizedPrefabInstantiator` applies only to attachment prefabs.
3. **Will the custom material glow? Requirement identified.**
   - `MaterialLightingEnabler.SetStrengthInRenderers` sets strength through `MeshRenderer.SetShaderUserValue(...)`, covering every `MeshRenderer` under the entity (`MaterialLightingRenderers.CollectRenderers`).
   - The kit shader reads it in `GetLightingStrength.hlsl`: `unity_RendererUserValue * LightingStrengthMultiplier`. The colour comes from `_LightingColor`, and `EnvironmentURP.shadergraph` also has a `_LightingMap` mask.
   - So the custom paper materials must use the kit's `EnvironmentURP.shadergraph` (or a graph that uses `GetLightingStrength`), with a lighting map that marks the glowing area.
   - The shipped 0.7 compiled shader almost certainly doesn't read `unity_RendererUserValue`. Rebuild it.
4. **Will a mod `ComponentSpec` type be found? Confirmed.**
   - `SpecTypeCache.Create()` runs in the `BlueprintDeserializer` field initialiser.
   - `BlueprintDeserializer` is bound `AsSingleton` in `BlueprintSystemConfigurator`, which has contexts `MainMenu`, `Game` and `MapEditor`.
   - Those contexts are built after `ModCodeStarter` (in the mod manager scene) loads the mod DLLs.
   - Spec record names must be globally unique, because the lookup is keyed by type name.
5. **Duplicate vanilla materials in Common (§5): unknown.** Verify in game, in both factions, that adding faction materials to `Common` doesn't raise "Material X is already loaded".
6. **Saved template string: unknown.** Confirm that a 0.7 save stores the template as `PaperLantern.Folktails` and so on, for example by unzipping a 0.7 `.timber` and reading `world.json`. A mismatch throws `TemplateMappingException` on load.
7. **Unity Light in an asset-bundle prefab under 1.1 URP: unknown.**
   - The prefab must be built in 6000.5.11f1 with URP light data.
   - Vanilla light prefabs, for example `BrazierFire`, can't be inspected here; they're in the game's resources.
