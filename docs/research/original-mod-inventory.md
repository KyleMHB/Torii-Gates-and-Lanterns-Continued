# Torii Gates and Lanterns: content inventory for a 1.1.2.8 port

Source: `E:\Coding\Timberborn\_research\timberborn-modding\Assets\Mods\Lantern` (git HEAD `6052d8a`, 2025-05-09, "Timberborn update 7 support"). Everything was read as text; nothing was modified. Prefab values were extracted with a parser and checked by hand against `PaperLantern.Folktails.prefab`. Vanilla comparisons come from the 1.1.2.8 install at `D:\SteamLibrary\steamapps\common\Timberborn` (`StreamingAssets\Modding\Blueprints.zip`, `Localizations.zip`) and from `_research\decompiled`.

Conventions
- Unity prefab grid axes match Timberborn's: `_size {x, y, z}`, where z is height. Block index = `(z*Y + y)*X + x`, so x varies fastest, then y, then z. This is `BlockObjectSpec.BlockSpecFromCoordinates` in 1.1.2.8.
- Enum ints → 1.x names. MatterBelow: 0 Ground, 1 GroundOrStackable, 2 Air, 3 Any, 4 Stackable. Occupations flags: 1 Floor, 2 Bottom, 4 Top, 8 Corners, 16 Path, 32 Middle, -1 All. Unity `Light.m_Type`: 0 **Spot**, 1 Directional, 2 Point. `m_RenderMode` 1 = ForcePixel.
- Collider and light coordinates are building-local. Every intermediate transform (`#Finished`, `Model`, `#Unfinished`) has an identity transform, except where noted.

## 1. Buildings

### 1.1 Summary

Both PrefabGroup files (`Buildings.Folktails` and `Buildings.IronTeeth`) list the **same 13 paths**. Every building, including `IronToriiGate.IronTeeth` and both Huge gates, was offered to **both factions**. The `.Folktails`/`.IronTeeth` suffix is only a name.

| # | Template (`_prefabName`) | Prefab file | Tool group | Tool order | Cost | Science | Size X×Y×Z | Need effect (Continuous) | Radius (Ranged) | Selection sound | FinishableWithBeaversOnSite |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | `IndoorLantern.FolkTails` ⚠ capital T | `Lantern/IndoorLantern.FolkTails.prefab` | Lanterns | 50 | Log 2 | 30 | 1×1×1 | Lantern 0.1/h | 1 | Campfire | true |
| 2 | `StreetLantern.Folktails` | `Lantern/StreetLantern.Folktails.prefab` | Lanterns | 51 | Log 2, Plank 4 | 30 | 1×1×1 | Lantern 0.3/h | 1 | Campfire | true |
| 3 | `GardenLantern.Folktails` | `Lantern/GardenLantern.Folktails.prefab` | Lanterns | 52 | Explosives 1 | 30 | 1×1×1 | Lantern 0.4/h | 1 | Campfire | true |
| 4 | `ModernLantern1.Folktails` | `Lantern/ModernLantern1.Folktails.prefab` | Lanterns | 53 | TreatedPlank 1 | 30 | 1×1×2 | Lantern 0.5/h | 2 | Campfire | true |
| 5 | `ModernLantern2.Folktails` | `Lantern/ModernLantern2.Folktails.prefab` | Lanterns | 54 | TreatedPlank 1 | 30 | 1×1×2 | Lantern 0.5/h | 2 | Campfire | true |
| 6 | `PaperLantern.Folktails` | `Lantern/PaperLantern.Folktails.prefab` | Lanterns | 55 | Log 2, Explosives 1 | 30 | 1×3×2 | Lantern 0.3/h | 2 | Campfire | true |
| 7 | `PrimitiveToriiGate.Folktails` | `ToriiGate/PrimitiveToriiGate.Folktails.prefab` | ToriiGates | 61 | Log 4 | 0 | 1×3×2 | OrdinaryToriiGate 1/h | 4 | Agora | false |
| 8 | `SimpleToriiGate.Folktails` | `ToriiGate/SimpleToriiGate.Folktails.prefab` | ToriiGates | 62 | Plank 10 | 0 | 1×3×2 | OrdinaryToriiGate 1/h | 5 | Agora | false |
| 9 | `DemoToriiGate.Folktails` | `ToriiGate/DemoToriiGate.Folktails.prefab` | ToriiGates | 63 | Log 6, Plank 4 | 0 | 1×3×2 | OrdinaryToriiGate 1/h | 5 | Agora | false |
| 10 | `TreatedToriiGate.Folktails` | `ToriiGate/TreatedToriiGate.Folktails.prefab` | ToriiGates | 64 | TreatedPlank 10 | 0 | 1×3×2 | GorgeousToriiGate 1/h | 6 | Agora | false |
| 11 | `IronToriiGate.IronTeeth` | `ToriiGate/IronToriiGate.IronTeeth.prefab` | ToriiGates | 65 | MetalBlock 5 | 0 | 1×3×2 | GorgeousToriiGate 1/h | 6 | Bell | false |
| 12 | `HugeToriiGate.IronTeeth` | `ToriiGate/HugeToriiGate.IronTeeth.prefab` | ToriiGates | 506 | MetalBlock 100, BotChassis 1, BotHead 1, BotLimb 4 | 0 | 1×9×6 (54 blocks) | GreatToriiGate 1/h | **25** | TributeToIngenuity | false |
| 13 | `HugeToriiGate.Folktails` | `ToriiGate/HugeToriiGate.Folktails.prefab` | ToriiGates | 507 | TreatedPlank 200, BotChassis 1, BotHead 1, BotLimb 4 | 0 | 5×9×7 (315 blocks) | GreatToriiGate 1/h | **35** | TributeToIngenuity | false |

Common to all 13:
- `_backwardCompatiblePrefabNames: []` and no feature toggles.
- `SatisfyToMaxValue` 0, `PlaceFinished` 0, `DrawRangeBoundsOnIt` 0, `LoopingSoundName` empty.
- `ToolShape` 0 (Square), `Layout` 0 (Single), `CanBeAttachedToTerrainSide` 0, `DevModeTool` 0.
- `Entrance.HasEntrance` 0, `BaseZ` 0, `Overridable` 0, `Flippable` 0.
- `BuildingModelSpec`: `#Finished` / `#Unfinished`, ConstructionModeModel 0 (= `Finished`), no uncovered or underground model.
- All goods (`Log`, `Plank`, `TreatedPlank`, `Explosives`, `MetalBlock`, `BotChassis`, `BotHead`, `BotLimb`) and all selection sounds exist in 1.1.2.8 vanilla blueprints.

Custom pivots (`HasCustomPivot`):
- PaperLantern and the five 1×3×2 gates: `(0.5, 0.5, 0)`.
- Both Huge gates: `(0.5, 2.5, 0)`.
- The other lanterns: none.

For comparison, the vanilla 1.1.2.8 `Lantern.Folktails` has radius 1, Lantern 0.64/h and science 100. Its blueprint includes `NightTimeLightControllerSpec` and `CustomizableIlluminatorSpec`.

### 1.2 Labels and icons (LabeledEntitySpec)

Every building has DisplayName, Description and Flavor keys of the form `<prefix>.<Name>.DisplayName|Description|Flavor`. Icons are `_imagePath`, under `Buildings/Decorations/...`.

| Template | Loc prefix | Icon |
|---|---|---|
| IndoorLantern.FolkTails | `minorunara.Lantern.IndoorLantern` | `Buildings/Decorations/Lantern/LanternIcon1` |
| StreetLantern.Folktails | `minorunara.Lantern.StreetLantern` | `.../Lantern/LanternIcon2` |
| GardenLantern.Folktails | `minorunara.Lantern.GardenLantern` | `.../Lantern/LanternIcon3` |
| ModernLantern1.Folktails | `minorunara.Lantern.ModernLantern1` | `.../Lantern/LanternIcon4` |
| ModernLantern2.Folktails | `minorunara.Lantern.ModernLantern2` | `.../Lantern/LanternIcon5` |
| PaperLantern.Folktails | `minorunara.Lantern.PaperLantern` | `.../Lantern/LanternIcon6` |
| PrimitiveToriiGate.Folktails | `minorunara.ToriiGates.PrimitiveToriiGate` | `Buildings/Decorations/ToriiGate/PrimitiveToriiGateIcon` |
| SimpleToriiGate.Folktails | `minorunara.ToriiGates.SimpleToriiGate` | `.../ToriiGate/SimpleToriiGateIcon` |
| DemoToriiGate.Folktails | `minorunara.ToriiGates.DemoToriiGate` | `.../ToriiGate/DemoToriiGateIcon` |
| TreatedToriiGate.Folktails | `minorunara.ToriiGates.TreatedToriiGate` | `.../ToriiGate/TreatedToriiGateIcon` |
| IronToriiGate.IronTeeth | `minorunara.ToriiGates.IronToriiGate` | `.../ToriiGate/IronToriiGateIcon` |
| HugeToriiGate.IronTeeth | `minorunara.ToriiGates.HugeToriiGateIT` | `.../ToriiGate/HugeToriiGateITIcon` |
| HugeToriiGate.Folktails | `minorunara.ToriiGates.HugeToriiGateFT` | `.../ToriiGate/HugeToriiGateFTIcon` |

### 1.3 Models, components, lights and sway

Model paths are the `TimbermeshDescription._modelName` values, written with backslashes in the prefab. Every 1×1 or 1×3 building's `#Unfinished` uses vanilla `ConstructionBases\ConstructionBase1x1\ConstructionBase1x1.Model`: one instance at (0,0,0), plus a second at (0,0,2) for the 1×3 footprints. The Huge gates use a custom construction mesh instead.

| Template | `#Finished/Model` mesh | `#Unfinished` | Other components |
|---|---|---|---|
| IndoorLantern | `Buildings\Decorations\Lantern\IndoorLantern.Forktails.Model` | CB1x1 ×1 | BuildingLighting **×2** (duplicate), DayNightLightCycleWithSpotLight |
| StreetLantern | `...\Lantern\StreetLantern.Forktails.Model` | CB1x1 ×1 | BuildingLighting, DayNightLight |
| GardenLantern | `...\Lantern\GardenLantern.Forktails.Model` | CB1x1 ×1 | BuildingLighting, DayNightLight |
| ModernLantern1 | `...\Lantern\ModernLantern1.Forktails.Model` | CB1x1 ×1 | BuildingLighting, DayNightLight |
| ModernLantern2 | `...\Lantern\ModernLantern2.Forktails.Model` | CB1x1 ×1 | BuildingLighting, DayNightLight |
| PaperLantern | `...\Lantern\PaperLantern.Forktails.Model` | CB1x1 at z0 and z2 | BuildingLighting, DayNightLight, **WindSwingAnimator** |
| PrimitiveToriiGate | `Buildings\Decorations\ToriiGate\PrimitiveToriiGate` | CB1x1 ×2 | nav-mesh component **variant B** |
| SimpleToriiGate | `...\ToriiGate\SimpleToriiGate` | CB1x1 ×2 | nav-mesh settings spec (variant A) |
| DemoToriiGate | `...\ToriiGate\DemoToriiGate` | CB1x1 ×2 | variant A |
| TreatedToriiGate | `...\ToriiGate\TreatedToriiGate` | CB1x1 ×2 | variant A, **WindSwingAnimator** |
| IronToriiGate | `...\ToriiGate\IronToriiGate` | CB1x1 ×2 | **variant B** |
| HugeToriiGate.IronTeeth | `...\ToriiGate\HugeToriiGateIT` | `#Unfinished/Model` = `...\ToriiGate\HugeToriiGateITConstruction` | variant A |
| HugeToriiGate.Folktails | `...\ToriiGate\HugeToriiGateFT` | `#Unfinished/Model` = `...\ToriiGate\HugeToriiGateFTConstruction` | variant A |

The nav-mesh components:
- Variant A is script `-1925074215 / 79523a2b…` with `_noAutoWalls 0`, `_generateFloorsOnStackable 0`, `_blockAllEdges 0`, `_edgeGroups []` and `_unblockedCoordinates []`. This is `BlockObjectNavMeshSettingsSpec`, all defaults.
- Variant B is script `1279496545 / 79523a2b…` with fields `_blockObject` and `_blockObjectNavMeshSettingsSpec`, both null. It looks like the runtime `BlockObjectNavMesh` component, put in by mistake in place of the spec.
- Lanterns have neither.

The DLLs that would resolve these GUIDs aren't committed (`Assets/Plugins` is missing), so the class names are inferred from the field names.

`BuildingLighting` (script `1884075000 / 1bd6ccb6…`, removed in 1.x) has `_buildingLightObjects: null`, `_lightingStrength 1` and `_isOn 0`.

#### Unity lights (lanterns only; no torii gate has a light)

All six lanterns have one light. It's named "Point Light" but is a **Spot** (`m_Type 0`) aimed straight down: euler (90,0,0), with no shadows, RenderMode ForcePixel and a `UniversalAdditionalLightData` with defaults.

| Lantern | Parent | Local position | Color (r,g,b) | Intensity | Range | Spot angle | Inner angle |
|---|---|---|---|---|---|---|---|
| Indoor | `#Finished/Model` | (0.494, 0.265, 0.119), scale 1.6667 | (0.9725, 0.8125, 0.2235) | 0.2 | 1.0 | 120.408 | 39.283 |
| Street | `#Finished/Model` | (0.499, 0.607, 0.165) | (0.9725, 0.8125, 0.2235) | 0.5 | 1.0 | 160.031 | 41.613 |
| Garden | `#Finished/Model` | (0.499, 1.14, 0.113) | (0.9725, 0.8125, 0.2235) | 0.5 | 1.4 | 160.031 | 41.613 |
| Modern1 | `#Finished/Model` | (0.499, 1.469, 0.379) | (0.9725, 0.8125, 0.2235) | 0.8 | 2.0 | 65.976 | 0 |
| Modern2 | `#Finished/Model` | (0.499, 1.469, 0.379) | (0.9725, 0.8125, 0.2235) | 0.8 | 2.0 | 65.976 | 0 |
| Paper | `#Finished` (not Model, so it doesn't sway) | (0.566, 0.919, 1.497) | (0.9725, 0.3451, 0.2235) red | 0.3 | 1.4 | 179 | 0 |

`DayNightLightCycleWithSpotLight` has the same values on all six: `targetLight` = that light, `hueChangeSpeed 0`, `fadeDuration 1`.

#### WindSwingAnimator instances

| Building | SwingObjectParent | childObjectPrefix | baseSwingSpeed | baseSwingAmplitude | maxSwingAmplitude | maxTiltAngle | threshold | `#Empty*` nodes in mesh |
|---|---|---|---|---|---|---|---|---|
| PaperLantern | `#Finished/Model` | `#Empty` | 1.5 | 10 | 20 | 10 | 0.2 | `#Empty1`, `#Empty2`, `#Empty3`, `#Empty4` |
| TreatedToriiGate | `#Finished/Model` | `#Empty` | 4 | 10 | 15 | 60 | 0 | `#Empty.005`, `#Empty.006`, `#Empty.007` (shide paper strips) |

No other mesh contains `#Empty` nodes. Node names were found by zlib-decompressing each `.timbermesh`. Other named nodes are `IndoorLantern.Forktails`, `PaperLantern.Forktails` and `IronTorii`.

#### Colliders (BoxCollider: center / size; SphereCollider: center / radius)

| Building | `#Finished` colliders | `#Unfinished` colliders |
|---|---|---|
| Indoor | Box c(0.5,0.15,0.13) s(0.2,0.3,0.2) | Box c(0.5,0.1,0.5) s(1,0.2,1) |
| Street | Box c(0.5,0.35,0.16) s(0.2,0.7,0.2) | same 1×1 base box |
| Garden | Box c(0.5,0.6,0.1) s(0.2,1.2,0.2) | same |
| Modern1 | Box c(0.5,0.95,0.1) s(0.2,1.9,0.2); Sphere c(0.5,1.6,0.35) r0.2 | same |
| Modern2 | Box c(0.5,0.95,0.1) s(0.2,1.9,0.2); Sphere c(0.5,1.7,0.35) r0.2 | same |
| Paper | Box c(0.9,0.8,0.1) s(0.2,1.6,0.2); Box c(0.9,0.8,2.9) s(0.2,1.6,0.2); Box c(0.7,1.58,2.91) s(0.45,0.1,0.1); Box c(0.7,1.58,0.08) s(0.45,0.1,0.1); Spheres r0.15 at (0.53,1.2,0.4), (0.53,1.2,2.6), (0.53,1.1,1.1), (0.53,1.1,1.8) | Boxes c(0.5,0.1,0.5) and c(0.5,0.1,2.5), s(1,0.2,1) |
| Primitive (on `#Finished/Model`) | c(0.5,0.6,0.9) s(0.1,1.2,0.1); c(0.5,0.85,1.5) s(0.15,0.1,1.1); c(0.5,0.6,2.1) s(0.1,1.2,0.1); c(0.5,1.15,1.5) s(0.15,0.15,1.8) | two 1×1 base boxes at z 0.5 and 2.5 |
| Simple (on Model) | c(0.5,0.7,0.85) s(0.15,1.4,0.15); c(0.5,1.1,1.5) s(0.15,0.15,1.8); c(0.5,0.7,2.15) s(0.15,1.4,0.15); c(0.5,1.4,1.5) s(0.15,0.15,2) | same two |
| Demo (on Model) | c(0.5,0.8,0.8) s(0.2,1.6,0.2); c(0.5,1.1,1.5) s(0.2,0.2,1.2); c(0.5,0.8,2.2) s(0.2,1.6,0.2); c(0.5,1.6,1.5) s(0.3,0.3,1.8) | same two |
| Treated (on Model) | c(0.5,0.9,0.85) s(0.2,1.8,0.2); c(0.5,1.7,1.5) s(0.3,0.2,2.6); c(0.5,0.9,2.15) s(0.2,1.8,0.2); c(0.5,1.3,1.5) s(0.2,0.2,2.3) | same two |
| Iron (on Model) | c(0.5,0.9,0.7) s(0.15,1.8,0.15); c(0.5,1.75,1.5) s(0.3,0.2,2.6); c(0.5,0.9,2.3) s(0.15,1.8,0.15); c(0.5,1.45,1.5) s(0.1,0.1,1.7) | same two |
| Huge IT | c(0.5,4.4,3.5) s(0.2,0.3,5.5); c(0.5,0.2,6.6) s(1,0.5,1); c(0.5,0.2,2.4) s(1,0.5,1); c(0.5,5.5,4.5) s(0.4,0.5,8); c(0.5,2.7,2.4) s(0.5,5.4,0.5); c(0.5,2.7,6.6) s(0.5,5.4,0.5) | c(0.5,0.2,6.6) s(1,0.5,1); c(0.5,0.2,2.4) s(1,0.5,1) |
| Huge FT | c(2.5,2.7,6.5) s(0.8,5.3,0.8); c(2.5,2.7,2.5) s(0.8,5.3,0.8); c(4.3,1.7,6.5), c(4.3,1.7,2.5), c(0.7,1.7,2.5), c(0.7,1.7,6.5) all s(0.5,3.5,0.5); c(2.5,1.4,2.5), c(2.5,2.9,2.5), c(2.5,1.4,6.5), c(2.5,2.9,6.5) all s(4.5,0.5,0.5); c(2.5,4.7,4.5) s(0.8,0.6,7); c(2.5,6.3,4.5) s(0.8,1.5,9) | c(0.7,1.8,2.6), c(4.3,1.8,2.6), c(0.7,1.8,6.5), c(4.3,1.8,6.5) s(0.5,3.5,0.5); c(2.5,2.6,2.5) s(0.8,5.3,0.8); c(2.5,2.6,6.5) s(0.8,5.3,0.5) |

These are Unity collider axes, where y is up: Unity (x, y, z) = Timberborn grid (x, z, y). 1.x `CollidersSpec` uses the same Unity-space Center/Size as the vanilla lantern blueprint, so copy them as they are.

#### Materials per mesh

The material names were taken from the decompressed timbermesh strings, with the protobuf tag bytes stripped.

| Mesh | Vanilla Folktails | Vanilla IronTeeth | Custom |
|---|---|---|---|
| IndoorLantern | BaseWood_Brown | — | PaperLantern |
| StreetLantern | BaseWood_Brown | — | PaperLantern |
| GardenLantern | BaseWood_Brown | PlasteredWood_Orange, RoofPlanks | PaperLantern |
| ModernLantern1 | BaseWood_Brown, Details, WindowsAtlas | BaseWood_Indigo, RoofPlanks | — |
| ModernLantern2 | BaseWood_Brown, Details | BaseWood_Indigo | PaperLantern |
| PaperLantern | BaseWood_Brown, Details | BaseWood_Indigo | PaperLanternRed; also an unresolvable **"Default"** |
| PrimitiveToriiGate | BaseWood_Brown | — | — |
| SimpleToriiGate | BaseWood_White | — | — |
| DemoToriiGate | BaseWood_Brown, BaseWood_White | — | — |
| TreatedToriiGate | Details, Paper | PlasteredWood_Orange, BaseWood_Indigo | — |
| IronToriiGate | — | BaseMetal | — |
| HugeToriiGateIT | — | — | HugeToriiMetal, FactionLogoTorii |
| HugeToriiGateITConstruction | — | BaseMetal | — |
| HugeToriiGateFT | — | PlasteredWood_Orange, RoofPlanks | FactionLogoTorii |
| HugeToriiGateFTConstruction | — | PlasteredWood_Orange | — |

**Cross-faction material union (port requirement).** In 1.1.2.8, Folktails loads only `MaterialCollectionIds ["Folktails"]` and Iron Teeth only `["IronTeeth"]`; `Common` has none of these. Because every building appears for both factions, the port must make all nine vanilla materials, plus the four custom ones, available to both factions, for example by appending them to `MaterialCollectionSpec { CollectionId: "Common", Materials#append }`:
- `Materials/UberAtlas/Materials/Folktails/BaseWood_Brown.Folktails`
- `Materials/UberAtlas/Materials/Folktails/BaseWood_White.Folktails`
- `Materials/UberAtlas/Materials/Folktails/Details.Folktails`
- `Materials/UberAtlas/Materials/Folktails/Paper.Folktails`
- `Materials/UberAtlas/Materials/Folktails/WindowsAtlas.Folktails`
- `Materials/UberAtlas/Materials/IronTeeth/BaseMetal.IronTeeth`
- `Materials/UberAtlas/Materials/IronTeeth/BaseWood_Indigo.IronTeeth`
- `Materials/UberAtlas/Materials/IronTeeth/PlasteredWood_Orange.IronTeeth`
- `Materials/UberAtlas/Materials/IronTeeth/RoofPlanks.IronTeeth`

Git history shows how the mod handled this before. Until commit `0d78fa5` (2024-11-30) it appended exactly these paths cross-wise in `MaterialGroupSpecification.Folktails.json` and `.IronTeeth.json`, plus an unused `Plaster_Orange.IronTeeth`. Those files were removed because they clashed with other mods. HEAD relies on Append Vanilla Resources, which per the prior report covers only Folktails→IronTeeth. That suggests Folktails players on U7 were missing the IronTeeth materials; this is unverified.

### 1.4 Block layouts

Full per-block tables are in the appendix. Patterns:
- **Indoor and Street:** 1 block, GroundOrStackable, `Floor`.
- **Garden:** 1 block, GroundOrStackable, `Top`.
- **Modern1/2:** z0 GroundOrStackable `Top`; z1 Any `Middle`.
- **Paper (1×3×2):** z0 y0 and y2 GroundOrStackable `Top`, y1 Any `None`; z1 y0–2 **Air** `Middle`, so nothing can be built under the string.
- **Five small gates (1×3×2):** z0 y0 and y2 GroundOrStackable `Top, Path, Middle` (value 52), y1 Any `None`; z1 y0–2 Any `Path, Middle` (48). Beavers can walk through the gate.
- **Huge gates:** see the appendix. FT is 5×9×7 with pillars at y2 and y6, x0/x2/x4. IT is 1×9×6 with pillars at y2 and y6 and a beam row at z5.

## 2. Custom needs

The files are `Data/Blueprints/Need/NeedSpecification.Beaver.<Id>.json`. The Great one is named `NeedSpecification.Beaver.GreatToriiGate.original.json`; nothing indicates that the `.original` infix is special. Both factions' `FactionSpec.Needs#append` add all three, in the order `["GorgeousToriiGate", "OrdinaryToriiGate", "GreatToriiGate"]`.

| Field | OrdinaryToriiGate | GorgeousToriiGate | GreatToriiGate | Vanilla Aesthetics (e.g. Lantern), for reference |
|---|---|---|---|---|
| BackwardCompatibleIds | PrimitiveToriiGate, SimpleToriiGate, DemoToriiGate | TreatedToriiGate, IronToriiGate | HugeToriiGateFT, HugeToriiGateIT | [] |
| Order | 55 | 56 | 57 | Lantern 20; BeaverBust 50, BeaverStatue 51, Bell 60 |
| NeedGroupId | Aesthetics | Aesthetics | Aesthetics | Aesthetics |
| CharacterType | Beaver | Beaver | Beaver | Beaver |
| DisplayNameLocKey | `minorunara.ToriiGates.OrdinaryToriiGateNeed.DisplaynameLocKey` | `…GorgeousToriiGateNeed.DisplaynameLocKey` | `…GreatToriiGateNeed.DisplaynameLocKey` | — |
| StartingValue / Min / Max | 0 / 0 / 1 | same | same | same |
| DailyDelta | **-2.0** | -2.0 | -2.0 | -0.4 |
| ImportanceMultiplier | 1.0 | 1.0 | 1.0 | 1.0 |
| Effectiveness | 1.0 | 1.0 | 1.0 | 1.0 |
| Wastable | **false** | false | false | true |
| FavorableWellbeing | 1 | 1 | 1 | 1 |
| Removed in 1.x (drop) | CriticalNeedType {Value: None}, CriticalSpriteName "", CriticalDescriptionLocKey "", DeathOnMinValue false, DeathMessageLocKey "", HideWhenInactive true | same | same | — |
| New in 1.x (add) | HoursWarningThreshold 0.0, UnfavorableWellbeing 0 | same | same | — |

In 1.x the needs go in `NeedCollectionSpec`. Vanilla `Lantern` is in `NeedCollection.Common`, not in the faction collections.

The BackwardCompatibleIds show that earlier versions had one need per gate. Each need is fed by these buildings:
- Ordinary: Primitive, Simple, Demo.
- Gorgeous: Treated, Iron.
- Great: both Huge gates.

## 3. Tool groups

Each group is defined twice: as `ToolGroupSpec` (`ToolGroup.*.json`) and as `TimberApiToolGroupSpec` (`TimberApiToolGroup.*.json`), with identical fields. TimberApi's spec provides the `GroupId` parent nesting.

| Id | GroupId (parent) | Order | Icon | NameLocKey | FallbackGroup |
|---|---|---|---|---|---|
| Lanterns | Decoration | 300 | `Buildings/Decorations/Lantern/LanternCategoryIcon` | `minorunara.Lantern.LanternCategory.DisplayName` | false |
| ToriiGates | Decoration | 310 | `Buildings/Decorations/ToriiGate/ToriiGateCategoryIcon` | `minorunara.ToriiGates.ToriiCategory.DisplayName` | false |

- The loc files also have `…LanternCategory.Description` and `…ToriiCategory.Description`, but no spec references them.
- The 1.1.2.8 vanilla `BlockObjectToolGroupSpec` "Decoration" is `{Id: Decoration, Order: 110, NameLocKey: ToolGroups.Decoration, Icon: Sprites/BottomBar/BuildingGroups/Decoration}` and has no parent field.
- TimberApi is used for nothing but these two group files. There's no C# reference to it.

## 4. C# code

There are 4 `.cs` files in 2 asmdefs, and no Harmony.

| File | Assembly (asmdef refs) | Encoding |
|---|---|---|
| `Scripts/DayNightLightCycleWithSpotLight/DayNightLightCycleWithSpotLight.cs` | `Timberborn.DayNightLightCycleWithSpotLight` (no explicit refs; auto-references precompiled DLLs) | UTF-8, Japanese comments readable |
| `Scripts/WindSwingAnimator/WindSwingAnimator.cs` | `Timberborn.WindSwingAnimator` (refs ModSettings.Common `61ba77d5…`, ModSettings.Core `122382bd…`) | **CP932 (Shift-JIS)**; comments show as mojibake in UTF-8 tools |
| `Scripts/WindSwingAnimator/WindSwingAnimatorConfigurator.cs` | same | CP932 |
| `Scripts/WindSwingAnimator/WindSwingAnimatorSettings.cs` | same | CP932 |

### DayNightLightCycleWithSpotLight : MonoBehaviour, IFinishedStateListener

There's no namespace. It's injected through `[Inject] InjectDependencies(EventBus, IDayNightCycle, MaterialColorer)`.

| Serialized field | Default | Prefab value |
|---|---|---|
| `Light targetLight` | null | the lantern's spot light |
| `float hueChangeSpeed` | 0 | 0 (unused) |
| `float fadeDuration` | 1.0 | 1 |

Behaviour:
- **Start:**
  - Gets `BuildingLighting` and its `GetBuildingLightToggle()`, both removed in 1.x.
  - Caches `targetLight.intensity` as the default.
  - `eventBus.Register(this)`.
  - Lights immediately if it's night and the building is complete; otherwise turns off. `_isBuildingComplete` is still false at Start, so in practice it always starts off.
  - Caches `BlockObject.Coordinates`.
- **OnEnterFinishedState:** sets complete, then snaps on or off to match day or night.
- **OnExitFinishedState:** sets not complete and unregisters from the EventBus. **OnDestroy** unregisters again.
- **Events:**
  - `[OnEvent] NighttimeStartEvent` → StartFadeIn.
  - `[OnEvent] DaytimeStartEvent` → StartFadeOut.
- **Fade in** (coroutine, only if the light is off):
  1. Waits `sqrt((max(0,256-x)*0.5)^2 + (max(0,256-y))^2) / 286 * 30` seconds, 0–30 s. This hardcodes a 256 map: the corner at high x/y lights first and (0,0) last, and maps larger than 256 get 0 delay past 256.
  2. Starts the fade with `_fadeTimer = 0` and `_isFadingIn = true`.
  3. Waits 0.05 s, then calls `TurnOn()`.
- **Fade out** (only if on):
  1. Waits `Random.Range(0, 5)` s.
  2. Starts the fade-out.
  3. Waits 0.05 s, then calls `TurnOn()` (sic). This works anyway, because `Update` calls `TurnOff()` when the fade ends.
- **Update:** while fading and complete, `t = fadeTimer/fadeDuration` is applied to `BuildingLighting.SetLightingStrength(t or 1-t)` and to `targetLight.intensity = t × default`.
- **Dead code:** `MaterialColorer`, `_currentHue`, `UpdateLightColor()` and the commented-out hue cycling.

### WindSwingAnimator : MonoBehaviour, IFinishedStateListener

It's injected through `[Inject] InjectDependencies(WindService, WindSwingAnimatorSettings)`.

| Serialized field | Default |
|---|---|
| `Transform SwingObjectParent` | null |
| `string childObjectPrefix` | `#Empty` |
| `float baseSwingSpeed` | 2.0 |
| `float baseSwingAmplitude` | 10.0 |
| `float maxSwingAmplitude` | 25.0 |
| `float maxTiltAngle` | 15.0 |
| `float threshold` | 0.2 |

Behaviour:
- **Start:**
  - If the setting is off, disables itself.
  - Otherwise collects every descendant of `SwingObjectParent` whose name starts with the prefix, recursively.
  - Gives each a random phase in 0–2π, a speed of base × U(0.8, 1.2) and amplitude = base.
- **Update** (only when complete and the setting is on):
  1. Reads `WindService.WindDirection` and `WindStrength`.
  2. If strength > threshold, clamps it to 1 and remaps it to `(s - th)/(1 - th)`, then updates.
  3. Otherwise sets strength to 0 and updates. `_wasWindStrengthBelowThreshold` is never set, so this runs every frame.
- **Update maths:**
  - `windRot = Euler(0, SignedAngle(down, windDir), 0)`.
  - Tilt is lerped toward `strength × maxTilt` at `dt×2`, about `Vector3.left`.
  - `swing = sin(time × speed × (1+s) + phase) × amp × s`, about `Vector3.right`.
  - The result is written to the **world** `.rotation`, so it ignores the building's rotation.
  - Amplitude is lerped toward `Lerp(base, max, s)`.
- **Events used:** none, only the IFinishedStateListener calls.

### WindSwingAnimatorConfigurator.cs (namespace `ToriiGatesLanternMod`)

- `[Context("Game")] WindSwingModConfigurator : IConfigurator` → `Bind<WindSwingAnimatorSettings>().AsSingleton()`.
- `[Context("MainMenu")] MainMenuConfigurator : IConfigurator` → the same binding.

### WindSwingAnimatorSettings : ModSettingsOwner (eMka.ModSettings)

The constructor takes `(ISettings, ModSettingsOwnerRegistry, ModRepository)`.

| Member | Value |
|---|---|
| `ModSetting<bool> WindSwingEnabledSetting` | default **true**; label `minorunara.ToriiGatesLantern.SettingsDiscription` (sic), tooltip `minorunara.ToriiGatesLantern.SettingsTooltip` |
| `HeaderLocKey` | `minorunara.ToriiGatesLantern.SettingsHeader` |
| `Order` | 10 |
| `ModId` | `ToriiLanterns` |

## 5. Assets

### 5.1 Counts and sizes (excluding `.meta`)

| Type | Count | Bytes |
|---|---|---|
| `.png` | 29 (15 icons + 14 textures) | 8,145,661 |
| `.prefab` | 13 | 300,261 |
| `.timbermesh` (zlib-compressed) | 15 | 143,784 |
| `.mat` | 4 | 23,519 |
| `.txt` loc | 4 | 22,590 |
| `.cs` | 4 | 15,451 |
| `.json` | 13 (manifest + 12 blueprints) | 6,337 |
| `.shader` | 1 | 2,519 |
| `.asmdef` | 2 | 869 |
| `.xml` (DEVICE.XML) | 1 | 367 |
| `.meta` | 104 | 95,524 |
| **Total** | **190 files** | **8,756,882 (8.4 MiB)** |

The Workshop size is 12.48 MB, which includes the compiled bundles.

**Asset bundle name:** every `.meta` has an empty `assetBundleName`. The repo's `Assets/Tools/Editor/Scripts/AssetBundleBuilder.cs` bundles every file under `AssetBundles/` into one bundle named `ModDefinition.Name + "_win"` or `"_mac"`. That's most likely `Lantern_win` and `Lantern_mac` from the folder name; this is inferred, because no built copy is installed. Resource paths are relative to `AssetBundles/Resources/`.

### 5.2 Meshes (`AssetBundles/Resources/Buildings/Decorations/...`)

| File | Bytes (compressed / raw) |
|---|---|
| Lantern/IndoorLantern.Forktails.Model.timbermesh | 1,445 / 5,504 |
| Lantern/StreetLantern.Forktails.Model.timbermesh | 5,768 / 20,264 |
| Lantern/GardenLantern.Forktails.Model.timbermesh | 4,369 / 17,785 |
| Lantern/ModernLantern1.Forktails.Model.timbermesh | 3,372 / 10,831 |
| Lantern/ModernLantern2.Forktails.Model.timbermesh | 3,582 / 15,809 |
| Lantern/PaperLantern.Forktails.Model.timbermesh | 28,748 / 100,421 |
| ToriiGate/PrimitiveToriiGate.timbermesh | 13,135 / 21,637 |
| ToriiGate/SimpleToriiGate.timbermesh | 2,787 / 6,805 |
| ToriiGate/DemoToriiGate.timbermesh | 6,953 / 16,556 |
| ToriiGate/TreatedToriiGate.timbermesh | 18,568 / 53,587 |
| ToriiGate/IronToriiGate.timbermesh | 2,759 / 7,823 |
| ToriiGate/HugeToriiGateIT.timbermesh | 7,880 / 29,832 |
| ToriiGate/HugeToriiGateITConstruction.timbermesh | 1,095 / 4,833 |
| ToriiGate/HugeToriiGateFT.timbermesh | 38,132 / 144,056 |
| ToriiGate/HugeToriiGateFTConstruction.timbermesh | 5,191 / 11,735 |

"Forktails" is the author's typo, used consistently in the lantern mesh names.

### 5.3 Icons (sprite import: textureType 8 Sprite, spriteMode 1, 100 PPU)

| File | Px | Bytes |
|---|---|---|
| Lantern/LanternCategoryIcon.png | 84×84 | 5,213 |
| Lantern/LanternIcon1–6.png | 84×84 | 2,537 / 5,041 / 3,883 / 3,713 / 3,670 / 6,489 |
| ToriiGate/ToriiGateCategoryIcon.png | 84×84 | 4,400 |
| ToriiGate/{Primitive,Simple,Demo,Treated,Iron}ToriiGateIcon.png | **87×84** | 5,761 / 5,934 / 6,793 / 6,707 / 7,057 |
| ToriiGate/HugeToriiGateFTIcon.png, HugeToriiGateITIcon.png | 87×84 | 4,960 / 5,475 |

### 5.4 Custom materials (`AssetBundles/Resources/CustomMaterial/`)

All four use shader GUID `74178b2536976804bb884c5264d070e9`, which is the local `Shader Graphs_EnvironmentURP.shader`.

| Material (guid) | `_MainTex` | `_BumpMap` | `_AmbientOcclusion` | `_LightingMap` | Other | Notable values |
|---|---|---|---|---|---|---|
| PaperLantern (`e3a6d842…`) | WIndowsAtlasPaper_D | Paper_N.Folktails | WIndowsAtlas_AO | WIndowsAtlas_E | — | Glossiness 0, Parallax 0.005, Cull 2; also has stale URP/Lit property slots |
| PaperLanternRed (`65c36514…`) | LanternRed_D | Paper_N.Folktails | — | LanternRed_E | — | as PaperLantern |
| FactionLogoTorii (`b17f183f…`) | FactionLogo | FactionLogo_N | FactionLogo_AO | — | `_ParallaxMap` → **`b43b799e…` (missing file)** | Parallax 0.0454, Color white |
| HugeToriiMetal (`c4dd301a…`) | BaseMetal_D2 | BaseMetal_N | BaseMetal_AO | — | `_MetallicGlossMap` BaseMetal_M; `_ParallaxMap` → **`0b40d74f…` (missing file)** | BumpScale 2, Color (0.621, 0.507, 0.537) |

All four are appended to the old `MaterialGroupSpec` "Common" as `CustomMaterial/<Name>`.

### 5.5 Textures (all maxTextureSize 2048; `_N` files imported as normal maps)

| File | Px | Bytes | Used by | Origin |
|---|---|---|---|---|
| BaseMetal_D2.png | 1024² | 1,463,301 | HugeToriiMetal | looks vanilla-derived (BaseMetal atlas) |
| BaseMetal_N.png | 1024² | 1,521,595 | HugeToriiMetal | vanilla-derived |
| BaseMetal_M.png | 1024² | 995,192 | HugeToriiMetal | vanilla-derived |
| BaseMetal_AO.png | 1024² | 344,303 | HugeToriiMetal | vanilla-derived |
| FactionLogo.png | 800×486 | 129,651 | FactionLogoTorii | vanilla-derived name (faction-logo atlas) |
| FactionLogo_N.png | 800×486 | 223,126 | FactionLogoTorii | vanilla-derived |
| FactionLogo_AO.png | 800×486 | 47,943 | FactionLogoTorii | vanilla-derived |
| Paper_N.Folktails.png | 1024² | 1,348,731 | PaperLantern, PaperLanternRed | vanilla-named (Folktails paper normal) |
| WIndowsAtlas_AO.png | 1024² | 956,042 | PaperLantern | vanilla-derived (WindowsAtlas) |
| WIndowsAtlas_E.png | 1024² | 270,171 | PaperLantern | vanilla-derived |
| WIndowsAtlasPaper_D.png | 1024² | 35,089 | PaperLantern | edited atlas |
| LanternRed_D.png | 1024² | 422,305 | PaperLanternRed | custom |
| LanternRed_E.png | 1024² | 38,784 | PaperLanternRed | custom |
| WIndowsAtlasRed_E.png | 1024² | 271,795 | **nothing (unused)** | edited atlas; its `_D` partner was deleted in `427f344` |

### 5.6 Shader

`Shader Graphs_EnvironmentURP.shader` declares `Shader "Shader Graphs/EnvironmentURP"`, with property names matching the game's environment shader (`_LightingMap`, `_LightingStrength`, `_LightingHue`, `_HeightCutoff`, `_DetailAlbedoMap2/3`, …). Its body is an **AssetRipper stub**: a `//DummyShaderTextExporter` comment, a `#pragma surface surf Standard` albedo-only surface shader and `Fallback "Hidden/Shader Graph/FallbackError"`. This is plain evidence that it, and very likely the vanilla-named textures, were extracted from the game. Use the modding kit's `Shaders.zip` shader in a port.

## 6. Localisation

The files are `Data/Localizations/{enUS,jaJP,deDE,ruRU}.txt`: CSV with header `ID,Text,Comment`, UTF-8 **without BOM** and CRLF line endings. All four decode cleanly as UTF-8. **The repo's enUS has no mojibake**: it contains real em-dashes, and no `â€` sequences are found in any file.

| Lang | Rows | Missing vs enUS | Credit |
|---|---|---|---|
| enUS | 52 | — | author |
| jaJP | 52 | — | author |
| deDE | 49 | 3 settings keys | juf0816 |
| ruRU | 46 | 3 PaperLantern keys + 3 settings keys | Ginfuyou |

Key list (enUS, 52):
- **Torii buildings (21):** `minorunara.ToriiGates.{PrimitiveToriiGate,SimpleToriiGate,DemoToriiGate,IronToriiGate,TreatedToriiGate,HugeToriiGateFT,HugeToriiGateIT}.{DisplayName,Description,Flavor}`
- **Torii category (2):** `minorunara.ToriiGates.ToriiCategory.{DisplayName,Description}`
- **Needs (3):** `minorunara.ToriiGates.{OrdinaryToriiGateNeed,GorgeousToriiGateNeed,GreatToriiGateNeed}.DisplaynameLocKey`
- **Unused bench (3):** `minorunara.Lantern.ForwardFacingBench.{DisplayName,Description,Flavor}`. No building uses them; they're left over from a removed building.
- **Lantern category (2):** `minorunara.Lantern.LanternCategory.{DisplayName,Description}`. The enUS DisplayName is lowercase "lanterns".
- **Lantern buildings (18):** `minorunara.Lantern.{IndoorLantern,StreetLantern,GardenLantern,PaperLantern,ModernLantern1,ModernLantern2}.{DisplayName,Description,Flavor}`
- **Settings (3):** `minorunara.ToriiGatesLantern.{SettingsHeader,SettingsDiscription,SettingsTooltip}`

Text problems to fix in a port:
- **deDE** has 15 literal `\u201E`/`\u201C`/`\u2013` escape sequences. Vanilla deDE uses the real characters (93 × U+201E, 0 escapes), so these probably render literally. Replace them with the characters.
- **enUS** `GardenLantern.Flavor` is malformed CSV: `""What is Zen? Can I eat it?"" -Pina"` has a missing opening quote. `SimpleToriiGate.Flavor` is quoted correctly.
- **ruRU:**
  - `IronToriiGate.Description` has a translator comment containing a comma, which gives 4 fields. Quote or drop the comment.
  - `PrimitiveToriiGate.DisplayName` has a leading space (` Примитивные тории`).
  - Translator comments also sit in the Comment column of row 1.
- **jaJP** `GardenLantern.Flavor` is a joke line unrelated to the English one. That's harmless.
- 1.x expects `Localizations/xxXX.csv`; rename the files.

## 7. Oddities and asymmetries

- **Factions:** all 13 buildings are in both factions' PrefabGroups. The Huge gates differ:

  | Huge gate | Footprint | Radius | Cost | Tool order |
  |---|---|---|---|---|
  | FT | 5×9×7, 315 blocks | 35 | 200 TreatedPlank + bot parts | 507 |
  | IT | 1×9×6, 54 blocks | 25 | 100 MetalBlock + bot parts | 506 |

  They share loc prefixes `HugeToriiGateFT` and `HugeToriiGateIT`.
- **Template-name casing:**
  - The prefab file and `_prefabName` are `IndoorLantern.FolkTails`, but the PrefabGroup path and the GameObject name say `IndoorLantern.Folktails`.
  - Saves store the `_prefabName`, so a save-compatible 1.x template must be named `IndoorLantern.FolkTails`, or list it in `BackwardCompatibleTemplateNames`.
  - The PrefabGroup file is also misspelled: `PrefabGroupSpecification.Buildings.Forktails.json`.
- **Duplicates and stray components:**
  - IndoorLantern has two `BuildingLighting` components.
  - Primitive and Iron gates carry the runtime nav-mesh component (variant B) instead of the settings spec the other gates use.
- **Duplicate tool-group definitions:** `ToolGroupSpec` and `TimberApiToolGroupSpec` exist for each group.
- **`NeedSpecification.Beaver.GreatToriiGate.original.json`:** the `.original` infix looks like a leftover backup name. It was presumably still loaded (any `.json` under Blueprints), but that's unverified.
- **`DEVICE.XML` (+ .meta):** firmware info for a "KNA-DR300" device (uC/OS-II). Unrelated to the mod; exclude it.
- **Sibling folder `Assets/Mods/避難所` ("shelter"):** only its `.meta` is committed. Possibly a local backup folder, and not part of the mod.
- **Removed earlier (git):** `MaterialGroupSpecification.Folktails.json` and `.IronTeeth.json`, the cross-faction material appends, were removed in `0d78fa5` and replaced by the Append Vanilla Resources dependency. `WIndowsAtlasRed_D.png` was removed in `427f344`.
- **Missing and unused references:**
  - Two parallax textures referenced by FactionLogoTorii and HugeToriiMetal are missing.
  - `WIndowsAtlasRed_E.png` is unused.
  - The PaperLantern mesh references a material named "Default".
  - The category `Description` loc keys and the ForwardFacingBench keys are unused.
- **Code quirks:**
  - The fade-out calls `TurnOn()`.
  - The wave delay hardcodes a 256 map.
  - The sway sets world rotation, so it ignores building orientation.
  - `_wasWindStrengthBelowThreshold` is never set.
  - The WindSwing sources are CP932-encoded.
  - The settings key is misspelled `SettingsDiscription`.
- **Manifest:** Id `ToriiLanterns` 2.2.0, MinimumGameVersion 0.7.0.0. RequiredMods: TimberApi ≥0.7.0.1, eMka.ModSettings ≥0.6.2.0, AppendVanillaMaterials ≥0.6.5.00. The description reads "adds 7 types of torii gates, and 6 types of lanterns that glow at night."

## Appendix A: block arrays (1.x enum names)

#### GardenLantern.Folktails — Size X1 Y1 Z1, 1 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top |

#### IndoorLantern.FolkTails — Size X1 Y1 Z1, 1 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Floor |

#### ModernLantern1.Folktails — Size X1 Y1 Z2, 2 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top |
| 1 | 0 | 0 | Any | Middle |

#### ModernLantern2.Folktails — Size X1 Y1 Z2, 2 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top |
| 1 | 0 | 0 | Any | Middle |

#### PaperLantern.Folktails — Size X1 Y3 Z2, 6 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top |
| 0 | 1 | 0 | Any | None |
| 0 | 2 | 0 | GroundOrStackable | Top |
| 1 | 0 | 0 | Air | Middle |
| 1 | 1 | 0 | Air | Middle |
| 1 | 2 | 0 | Air | Middle |

#### StreetLantern.Folktails — Size X1 Y1 Z1, 1 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Floor |

#### DemoToriiGate.Folktails — Size X1 Y3 Z2, 6 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top, Path, Middle |
| 0 | 1 | 0 | Any | None |
| 0 | 2 | 0 | GroundOrStackable | Top, Path, Middle |
| 1 | 0 | 0 | Any | Path, Middle |
| 1 | 1 | 0 | Any | Path, Middle |
| 1 | 2 | 0 | Any | Path, Middle |

#### HugeToriiGate.Folktails — Size X5 Y9 Z7, 315 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 2 | 0 | GroundOrStackable | Floor, Bottom, Top, Path, Middle |
| 0 | 2 | 2 | GroundOrStackable | All |
| 0 | 2 | 4 | GroundOrStackable | Floor, Bottom, Top, Path, Middle |
| 0 | 6 | 0 | GroundOrStackable | Floor, Bottom, Top, Path, Middle |
| 0 | 6 | 2 | GroundOrStackable | All |
| 0 | 6 | 4 | GroundOrStackable | Floor, Bottom, Top, Path, Middle |
| 1 | 2 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 1 | 2 | 1 | Any | Floor, Bottom, Path, Middle |
| 1 | 2 | 2 | Any | All |
| 1 | 2 | 3 | Any | Floor, Bottom, Path, Middle |
| 1 | 2 | 4 | Any | Floor, Bottom, Top, Path, Middle |
| 1 | 6 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 1 | 6 | 1 | Any | Floor, Bottom, Path, Middle |
| 1 | 6 | 2 | Any | All |
| 1 | 6 | 3 | Any | Floor, Bottom, Path, Middle |
| 1 | 6 | 4 | Any | Floor, Bottom, Top, Path, Middle |
| 2 | 2 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 2 | 2 | 1 | Any | Top |
| 2 | 2 | 2 | Any | All |
| 2 | 2 | 3 | Any | Top |
| 2 | 2 | 4 | Any | Floor, Bottom, Top, Path, Middle |
| 2 | 6 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 2 | 6 | 1 | Any | Top |
| 2 | 6 | 2 | Any | All |
| 2 | 6 | 3 | Any | Top |
| 2 | 6 | 4 | Any | Floor, Bottom, Top, Path, Middle |
| 3 | 2 | 0 | Any | Floor, Bottom, Path, Middle |
| 3 | 2 | 2 | Any | Floor, Bottom, Top, Path, Middle |
| 3 | 2 | 4 | Any | Floor, Bottom, Path, Middle |
| 3 | 6 | 0 | Any | Floor, Bottom, Path, Middle |
| 3 | 6 | 2 | Any | Floor, Bottom, Top, Path, Middle |
| 3 | 6 | 4 | Any | Floor, Bottom, Path, Middle |
| 4 | 1 | 2 | Any | Floor, Bottom, Path, Middle |
| 4 | 2 | 2 | Any | Floor, Bottom, Top, Path, Middle |
| 4 | 3 | 2 | Any | Floor, Bottom, Path, Middle |
| 4 | 4 | 2 | Any | Floor, Bottom, Top, Path, Middle |
| 4 | 5 | 2 | Any | Floor, Bottom, Path, Middle |
| 4 | 6 | 2 | Any | Floor, Bottom, Top, Path, Middle |
| 4 | 7 | 2 | Any | Floor, Bottom, Path, Middle |
| 5 | 0 | 2 | Any | Top, Corners |
| 5 | 1 | 2 | Any | All |
| 5 | 2 | 2 | Any | All |
| 5 | 3 | 2 | Any | All |
| 5 | 4 | 2 | Any | All |
| 5 | 5 | 2 | Any | All |
| 5 | 6 | 2 | Any | All |
| 5 | 7 | 2 | Any | All |
| 5 | 8 | 2 | Any | Top, Corners |
| 6 | 0 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 1 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 2 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 3 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 4 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 5 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 6 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 7 | 2 | Any | Floor, Bottom, Path, Middle |
| 6 | 8 | 2 | Any | Floor, Bottom, Path, Middle |

Every block not listed is `MatterBelow: Any, Occupations: None`.

#### HugeToriiGate.IronTeeth — Size X1 Y9 Z6, 54 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 2 | 0 | GroundOrStackable | Floor, Bottom, Top, Path, Middle |
| 0 | 6 | 0 | GroundOrStackable | Floor, Bottom, Top, Path, Middle |
| 1 | 2 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 1 | 6 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 2 | 2 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 2 | 6 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 3 | 2 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 3 | 6 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 4 | 1 | 0 | Any | Middle |
| 4 | 2 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 4 | 3 | 0 | Any | Middle |
| 4 | 4 | 0 | Any | Top, Middle |
| 4 | 5 | 0 | Any | Middle |
| 4 | 6 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 4 | 7 | 0 | Any | Middle |
| 5 | 0 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 1 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 2 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 3 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 4 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 5 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 6 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 7 | 0 | Any | Floor, Bottom, Top, Path, Middle |
| 5 | 8 | 0 | Any | Corners |

Every block not listed is `MatterBelow: Any, Occupations: None`.

#### IronToriiGate.IronTeeth — Size X1 Y3 Z2, 6 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top, Path, Middle |
| 0 | 1 | 0 | Any | None |
| 0 | 2 | 0 | GroundOrStackable | Top, Path, Middle |
| 1 | 0 | 0 | Any | Path, Middle |
| 1 | 1 | 0 | Any | Path, Middle |
| 1 | 2 | 0 | Any | Path, Middle |

#### PrimitiveToriiGate.Folktails — Size X1 Y3 Z2, 6 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top, Path, Middle |
| 0 | 1 | 0 | Any | None |
| 0 | 2 | 0 | GroundOrStackable | Top, Path, Middle |
| 1 | 0 | 0 | Any | Path, Middle |
| 1 | 1 | 0 | Any | Path, Middle |
| 1 | 2 | 0 | Any | Path, Middle |

#### SimpleToriiGate.Folktails — Size X1 Y3 Z2, 6 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top, Path, Middle |
| 0 | 1 | 0 | Any | None |
| 0 | 2 | 0 | GroundOrStackable | Top, Path, Middle |
| 1 | 0 | 0 | Any | Path, Middle |
| 1 | 1 | 0 | Any | Path, Middle |
| 1 | 2 | 0 | Any | Path, Middle |

#### TreatedToriiGate.Folktails — Size X1 Y3 Z2, 6 blocks

Stackable None, OccupyAllBelow false, Underground false on every block. Index = (z*Y + y)*X + x.

| z | y | x | MatterBelow | Occupations |
|---|---|---|---|---|
| 0 | 0 | 0 | GroundOrStackable | Top, Path, Middle |
| 0 | 1 | 0 | Any | None |
| 0 | 2 | 0 | GroundOrStackable | Top, Path, Middle |
| 1 | 0 | 0 | Any | Path, Middle |
| 1 | 1 | 0 | Any | Path, Middle |
| 1 | 2 | 0 | Any | Path, Middle |
