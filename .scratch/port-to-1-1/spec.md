# Spec: port Torii Gates and Lanterns to Timberborn 1.1

**Status:** ready-for-agent (drafted overnight 2026-11-23 without the user's review; the test seam and the decisions marked *open* are proposals awaiting approval)

Research behind every decision here, with file and member evidence:

- `docs/research/adoption-report-2026-11-22.md`: identity, licence, breakage, adoption tracks.
- `docs/research/original-mod-inventory.md`: per-building values, blocks, colliders, lights, materials, needs, loc keys. **Transcribe from this, not from memory.**
- `docs/research/api-verification-1.1.2.8.md`: each 1.1.2.8 API and blueprint format checked against decompiled code, with the vanilla Lantern blueprint verbatim.
- `docs/research/dependencies.md`: dependency verdicts.

## Problem Statement

Torii Gates and Lanterns (Workshop 3370688565, by sukunabikona) adds seven torii gates and six lanterns to Timberborn. About 2,000 players are subscribed. It was last updated for Update 7 (0.7.0.0) in May 2025 and crashes on load in Timberborn 1.x with `TypeLoadException ... BuildingLightToggle`. Players are asking for a 1.1 update, and the author has been silent since May 2025.

The breakage is not one bug. 1.0 replaced prefab buildings with blueprint JSON, removed the lighting types the mod's code uses, removed tool-group nesting and the TimberApi framework the mod relied on, and changed how needs, materials and building lists are registered.

## Solution

Rebuild the mod for Timberborn 1.1 so a player can subscribe, load a Folktails or Iron Teeth game, and find the same 13 buildings with the same costs, needs, night lighting and wind sway as before. Existing saves that contain these buildings keep them.

The port keeps the original's models, icons, textures and text (with the author's permission, see Licence gate) and rewrites everything around them in the 1.1 format: blueprints instead of prefabs, vanilla 1.1 illumination instead of the removed lighting classes, `BaseComponent` code instead of `MonoBehaviour`s, and a rebuilt asset bundle.

### Licence gate

The original has no licence of its own (the repo's MIT file is Mechanistry's, inherited from the template). Porting work proceeds locally now; **publishing is blocked until sukunabikona gives written permission** (ticket 01). Until then the original's files are referenced from the read-only research clone and not committed here.

Fallback if permission is refused or never comes: a clean-room rebuild under a new name and Id with new art, using only the ideas and the 1.1 mechanisms in this spec. That is a different project and is not ticketed here.

## User Stories

1. As a Folktails player on 1.1, I want the mod to load without crashing, so that I can use it again.
2. As an Iron Teeth player on 1.1, I want the mod to load without crashing, so that I can use it again.
3. As a player of either faction, I want all 13 buildings available, as in the original, so that nothing I used is missing.
4. As a player, I want each building to cost the same goods and science as before, so that my strategy still works.
5. As a player, I want lanterns to satisfy the Lantern need at the same rates and radii as before, so that decoration planning is unchanged.
6. As a player, I want the Primitive, Simple and Demo gates to satisfy the Ordinary Torii Gate need, so that cheap gates still count.
7. As a player, I want the Treated and Iron gates to satisfy the Gorgeous Torii Gate need, so that mid-tier gates still count.
8. As a player, I want both Huge gates to satisfy the Great Torii Gate need in their large radius (35 for the Folktails gate, 25 for the Iron Teeth gate), so that the monument still matters.
9. As a player, I want the three torii needs to appear under Aesthetics in the wellbeing panel, so that I can see what my beavers lack.
10. As a player, I want to find lanterns and torii gates in their own tool groups, so that I can locate them quickly.
11. As a player, I want lanterns to light up at night and switch off by day, so that the village looks lit.
12. As a player, I want lanterns to cast their warm downward light as before (red for the paper lantern), so that they look like the original.
13. As a player, I want lanterns to light up in a staggered wave at nightfall and go out at slightly different moments at dawn, so that the effect feels as alive as the original.
14. As a player, I want the paper lantern strings and the Treated gate's paper strips to sway with the in-game wind, so that the decorations feel alive.
15. As a player, I want sway to follow the building's rotation, so that rotated buildings sway correctly. (The original applied world rotation and ignored orientation.)
16. As a player, I want a setting to turn the sway off, so that I can save performance or avoid motion.
17. As a player, I want beavers to walk through the small gates as before, so that gates can span paths.
18. As a player, I want nothing to be buildable under the paper lantern's string, as before, so that the model is never clipped.
19. As a player, I want each building to show its name, description and flavour text in English, Japanese, Russian and German, so that the mod reads well in my language.
20. As a German player, I want quotation marks to display as quotation marks, not as `\u201E` escapes, so that the text reads properly.
21. As a Russian player, I want the paper lantern and settings text translated or at least shown in English, so that no raw keys appear.
22. As a player with an old save containing these buildings, I want them to load with the port, so that I do not lose my builds.
23. As a player, I want the mod not to require TimberApi, Append Vanilla Resources, RotatingSun or Harmony, so that I need fewer mods and none that are deprecated.
24. As a player who also runs Append Vanilla Resources or List-a-Mole, I want no material clash, so that the game still loads.
25. As a player, I want construction sites to show the vanilla construction base and the Huge gates their own construction models, as before.
26. As a player, I want collisions and selection boxes that match the models, so that clicking a building works.
27. As the maintainer, I want a reproducible build that deploys straight to my Mods folder, so that I can iterate.
28. As the maintainer, I want the asset bundle rebuilt in the game's Unity version, so that materials and lights load.
29. As the maintainer, I want the author's permission recorded before upload, so that the Workshop item will not be taken down.
30. As the original author, I want clear credit and a statement that my version takes precedence if I return, so that the port respects my work.
31. As the translators (Ginfuyou, juf0816), I want credit for my translations.

## Implementation Decisions

### Mod identity and layout

- *Open:* keep the original manifest Id `ToriiLanterns`. Save compatibility does not depend on the Id either way (it depends on template names and need ids). Keeping it preserves the Mod Settings key for the sway toggle and lets the author adopt the port back. The alternative, `ToriiLanterns.Unofficial`, only matters if players run the broken original side by side, which crashes anyway.
- Version 3.0.0, `MinimumGameVersion` 1.1.1.0 (the minimum of the Mod Settings 1.1 build). A single root manifest; no `version-*` folders, because no pre-1.0 build is carried forward.
- Mod content folders sit at the mod root. The original's `Data/` prefix must go: mod paths are read relative to the mod root, so nothing under `Data/` loads in 1.1.
- One C# assembly, replacing the original's two asmdefs.

### Dependencies

| Dependency | Verdict |
| --- | --- |
| TimberApi | Drop. Used only for tool-group nesting, which 1.1 cannot do; deprecated for 1.0. |
| Append Vanilla Resources | Drop. The port registers the cross-faction materials itself (below). |
| Mod Settings (eMka.ModSettings) | Keep as the only required mod, minimum 1.1.1.0, for the sway toggle. Every API the original calls is unchanged in its 1.1 build. *Open:* make it optional instead. |
| RotatingSun | Drop; it was only recommended in the description. |
| Harmony | Not used, not added. |

### Buildings

- 13 templates, each a 1.1 blueprint, values transcribed from the inventory: cost, science, footprint and block layout (matter below, occupations), custom pivot, colliders, selection sound, `FinishableWithBeaversOnSite`, tool order, label loc keys and icon.
- **Template names are kept exactly**, including the original's typo `IndoorLantern.FolkTails` with a capital T. An unknown template name in a save throws `TemplateMappingException`, so a rename would break saves. If a name must change, the old one goes in `BackwardCompatibleTemplateNames`.
- All 13 are offered to both factions, as in the original: both factions' building collections list all 13. The `.Folktails` and `.IronTeeth` suffixes are only names.
- Lanterns follow the vanilla 1.1 Lantern blueprint shape. Gates follow the vanilla `BeaverStatue` shape (a decoration with a ranged need effect).
- Need effects keep the original rates and radii, all continuous within the radius.
- The small gates keep path-through occupations, and the paper lantern keeps its air blocks under the string.
- Construction: the vanilla 1×1 construction base (one or two instances) for the small buildings, and the original construction models for the Huge gates.
- Known defects in the original prefabs are not carried over: the Indoor lantern's duplicate lighting component, and the runtime nav-mesh component on the Primitive and Iron gates, which was put there by mistake in place of the nav-mesh settings spec.

### Needs

- Three needs, `OrdinaryToriiGate`, `GorgeousToriiGate` and `GreatToriiGate`, with the original ids, `BackwardCompatibleIds` (the old per-gate ids), order, Aesthetics group and values. That includes the -2.0 daily delta and not wastable, which are kept as the author's balance choice.
- Fields removed in 1.x are dropped, and the new fields take vanilla defaults (`HoursWarningThreshold` 0, `UnfavorableWellbeing` 0).
- Registered once in the `Common` need collection, as vanilla does for Lantern and Shrub, not per faction.

### Materials

- The models mix Folktails and Iron Teeth vanilla materials, and every building exists for both factions. In 1.1 a faction loads only Common plus its own collection, and a missing material **throws** rather than rendering wrong.
- The port appends the nine vanilla material paths the meshes use (listed in the inventory) plus its own custom materials to the `Common` material collection.
- Fallback if this raises "Material X is already loaded" in game: append the other faction's collection id to each faction's `MaterialCollectionIds`, as Append Vanilla Resources 1.0 does. Decompiled `MaterialRepository.Load` de-duplicates identical material objects before the duplicate-name check, so either route should also survive alongside Append Vanilla Resources. Confirm in the tracer ticket in both factions.
- The paper lantern mesh names a material `Default`. Material lookup returns the default material for blank names only, so if `Default` is a real slot it throws. Check this when the paper lantern is first placed. If it throws, fix it in the bundle (rename the slot) or by mapping a material named `Default`.

### Asset bundle

- Custom materials and light prefabs need an asset bundle. 1.1 converts only loose sprites, textures, text, timbermesh and blueprints.
- Build the bundle with Unity **6000.5.11f1** from the current upstream `mechanistry/timberborn-modding` tools. Do not use the author's fork, which is on 6000.0.46f1.
- It contains:
  - the four custom materials: PaperLantern, PaperLanternRed, FactionLogoTorii and HugeToriiMetal;
  - one light prefab per lantern, reproducing each original Spot light's position, colour, intensity, range and angles (in the inventory).
- The paper materials are rebuilt on the kit's `EnvironmentURP` shader graph with a lighting map, so vanilla illumination can drive their glow. The original's compiled shader is a ripped stub and is not shipped.
- Vanilla-named textures copied into the original (`WIndowsAtlas_*`, `BaseMetal_*`, `FactionLogo*`) are replaced by references to vanilla materials wherever the mesh allows.
- `.timbermesh` models and PNG icons ship as loose files. The 0.7 timbermesh format is expected to parse (same header, no version check), and the tracer ticket confirms it.

### Night lighting

- Lanterns use vanilla 1.1 illumination:
  - `NightTimeLightControllerSpec` switches the lantern on at night and off by day.
  - `CustomizableIlluminatorSpec` gives players vanilla colour customisation, as on the vanilla lantern.
  - For the real spot light, `TemplateAttachmentsSpec` adds the bundled light prefab and `IlluminatorLightObjectsSpec` binds it, the Brazier and Campfire pattern. `IlluminatorLightObjects` throws if the attachment has no `Light`.
- The original's staggered wave and fade are a separate component. It is decorated onto lanterns through a mod `ComponentSpec` and drives `Illuminator`, `IlluminatorToggle` and `SetStrength`.
  - It **replaces** `NightTimeLightControllerSpec` on the lanterns once it lands, because an `Illuminator` is on whenever any of its toggles is on, so the vanilla toggle would override the wave.
  - It listens for the nighttime-start and daytime-start events and delays each lantern's switch-on by its distance from the map edge.
  - It fixes the original's 256-tile map assumption by using the real map size.
  - Its spec record name must be globally unique, because spec types are looked up by name.

### Wind sway

- A `BaseComponent` implementing `IUpdatableComponent` (modelled on vanilla `WindRotationAnimator`), decorated through a mod `ComponentSpec` that carries the original's per-building values:
  - speed, amplitude, max amplitude, max tilt and threshold;
  - the swaying node prefix `#Empty`;
  - the parent node.
- It applies to the paper lantern (nodes `#Empty1`–`#Empty4`) and the Treated gate (nodes `#Empty.005`–`#Empty.007`). The timbermesh importer keeps each node as its own transform, so the nodes can be rotated individually.
- Sway rotates in the model's local space, fixing the original's world-rotation bug.
- Reads `WindService` direction and strength. Runs only when the building is finished and the Mod Settings toggle is on (setting id, loc keys and default kept from the original).

### Tool groups

- 1.1 has no tool sub-groups: `BlockObjectToolGroupSpec` has no parent field, and the bottom bar has two levels.
- *Open:* two new top-level groups, "Lanterns" and "Torii Gates", using the original icons, loc keys and order. This is the closest match to the original's two sub-groups under Decoration. The alternative is placing all 13 buildings in vanilla Decoration by tool order, which avoids two extra bottom-bar buttons.

### Localisation

- Four languages (enUS, jaJP, ruRU, deDE) as CSV files in the 1.1 localisation location, UTF-8. The keys are unchanged.
- Fix the defects found in the inventory:
  - German: 15 literal `\u201E`-style escapes.
  - English `GardenLantern.Flavor`: broken CSV quoting.
  - Russian `IronToriiGate.Description`: the row splits into four fields.
  - Russian is missing the three PaperLantern keys and the three settings keys, and German is missing the settings keys. These fall back to English; ask the translators for the missing text before release.
- Unused keys (the ForwardFacingBench keys, and the tool-group description keys no spec references) are dropped.

### Build

- An SDK-style csproj targeting `netstandard2.1`, referencing game assemblies from the install with `Private` false and Mod Settings from its Workshop `version-1.1` folder.
- The install path lives in an untracked `Timberborn.local.props`.
- A post-build step copies the DLL, manifest and content folders into the Mods folder.
- This follows the Templates repo's Timberborn agent read route, whose csproj shape has not been verified in game yet; the tracer ticket verifies it and records the result.

## Testing Decisions

- **Proposed seam (one, the highest available): an in-game load.** Start a game with the mod, place and finish the building under test, run past nightfall and dawn, and read `Player.log`.
  - Pass means: no exception mentioning the mod, a material or a template; the building places and finishes; the need appears and rises within the radius; lights come on at night and go off by day; sway moves when enabled and stops when disabled.
  - Run it in a Folktails game and an Iron Teeth game, since materials load per faction.
- In-game checks are a human step at the end of each ticket, run by hand. The agent prepares the build and says exactly what to check.
  - The `HarnessSpike` harness (`E:\Coding\Timberborn\HarnessSpike`) starts a game, places a template, runs game hours at speed and saves. It only works when the user launches it from their own terminal.
  - As of 2026-11-23 it disables every other mod (including this one and Mod Settings) and places a hard-coded vanilla template. It needs a mod allowlist and a template argument before it can test this mod. That harness work is out of scope here.
- Save compatibility needs a save containing the original's buildings. If the user has one, load it once with the port before release. If not, check the stored template strings by reading a save's `world.json`.
- No unit tests: the logic worth testing (wave delay from map position, sway angle from wind) is small and is checked visually at the in-game seam. A good check observes player-visible behaviour (placed, lit, swaying, need satisfied), not internals.
- Tiers and scenarios are in `TESTING.md`.

## Out of Scope

- New buildings, new factions (Emberpelts and so on), or balance changes.
- Restoring tool sub-groups through Harmony patches or another framework.
- Keeping a 0.7 build alongside the port.
- A clean-room rebuild (the fallback path above), which would be its own project.
- Fixing the vanilla-copied textures by authoring new art, beyond replacing them with vanilla material references.

## Further Notes

- Publish as a new Workshop item, "Torii Gates and Lanterns (Unofficial 1.1 Update)". Do not list the original as a required item. Use the credit wording in the adoption report.
- Both factions get all 13 buildings, including the "Iron Teeth" and "Folktails" Huge gates. This keeps the original's behaviour, even though the names suggest otherwise.
- Candidates for the shared Templates game facts, after an in-game check: 0.7 timbermesh files load in 1.1; mod paths under `Data/` don't load; cross-faction vanilla materials can be appended to `Common`.
