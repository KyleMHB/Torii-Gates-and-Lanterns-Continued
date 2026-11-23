# Torii Gates and Lanterns Testing

Updated through: the Full tier in both factions, with and without Append Vanilla Resources, on 2026-11-23

## Agent read route

- List scenarios with `rg '^## ' TESTING.md`.
- Pick checks from [Test tiers](#test-tiers).
- Lanterns: [Building placement test](#building-placement-test), [Night lighting test](#night-lighting-test). Gates: [Building placement test](#building-placement-test), [Need effect test](#need-effect-test). Sway: [Wind sway test](#wind-sway-test). Saves: [Save compatibility test](#save-compatibility-test). Text: [Localisation test](#localisation-test).

## Test prerequisites

- Timberborn 1.1.2.8 (`Timberborn_Data\StreamingAssets\Version.txt`), Steam install at `D:\SteamLibrary\steamapps\common\Timberborn`.
- Mod Settings (Workshop 3283831040) 1.1.1.0 or later, enabled.
- The mod built and deployed to `Documents\Timberborn\Mods\ToriiLanterns`: `dotnet build src/ToriiLanterns/ToriiLanterns.csproj -c Release`. The build copies the mesh and icons from the read-only research clone (`OriginalModPath`) into the deploy folder only, and `tools/extract_loc.py` converts the clone's text in all four languages into `Localizations/*_ToriiLanterns.csv` there.
- For lanterns with custom materials or spot lights, the asset bundle built first: `python tools/build_bundle.py`, with `UnityEditorPath` (Unity 6000.5.11f1) and `ModdingKitPath` set in `Timberborn.local.props`. It builds `toriilanterns_win` and `_mac` headless into the ignored `unity/Build/AssetBundles/`, and logs the Windows bundle's materials and lights. The production build then copies both into `AssetBundles/` in the deploy folder, under those lowercase names: the game crashes on load if a bundle's file name differs from its `AssetBundle.name`.
- Other mods disabled. One of the user's mods (DeepFrontier) crashes the game on load. Timberborn Dev Tests does this for each run.
- Evidence: `Player.log` in `%USERPROFILE%\AppData\LocalLow\Mechanistry\Timberborn`, or the run folder for a harness run.

### Timberborn Dev Tests

In-game cases run through [Timberborn Dev Tests](E:/Coding/Templates/tools/timberborn-dev-tests/AGENTS.md). Each run keeps this mod and Mod Settings enabled, disables every other mod, starts a new `_Mini` game and puts the settings back afterwards.

- Cases: `DevTests/` (developer-only, never deployed). Config: `DevTests/devtests.json`. Wrapper: `tools/toriilanterns_test.py`, which finds the harness through `TIMBERBORN_DEV_TESTS_ROOT` or `DevTests/DevTests.local.props`, defaulting to `E:/Coding/Templates/tools/timberborn-dev-tests`.
- Build the production project first, then `dotnet build DevTests/ToriiLanterns.DevTests.csproj -c Release`.
- One batch per faction. Run them one at a time, with Steam running and Timberborn closed:

  ~~~powershell
  python tools/toriilanterns_test.py run lantern-tracer-folktails
  python tools/toriilanterns_test.py run lantern-tracer-ironteeth
  python tools/toriilanterns_test.py run lanterns-folktails
  python tools/toriilanterns_test.py run lanterns-ironteeth
  python tools/toriilanterns_test.py run lanterns-loaded-at-night-folktails
  python tools/toriilanterns_test.py run lanterns-loaded-at-night-ironteeth
  python tools/toriilanterns_test.py run torii-gates-folktails
  python tools/toriilanterns_test.py run torii-gates-ironteeth
  python tools/toriilanterns_test.py run huge-torii-gates-folktails
  python tools/toriilanterns_test.py run huge-torii-gates-ironteeth
  python tools/toriilanterns_test.py run wind-sway-folktails
  python tools/toriilanterns_test.py run wind-sway-ironteeth
  python tools/toriilanterns_test.py latest
  ~~~

- Each tracer batch places Modern Lantern 1, puts the one treated plank it needs into its construction site and checks: the template and its values, its place in the Decoration group, beavers finishing it, the light on at night and off after dawn, a beaver gaining the Lantern need, and no material, template, timbermesh, localisation or mod error in the run's log.
- Each lanterns batch checks all six lanterns' template values and the paper lantern's pivot and air blocks. It then places all six, puts each one's full cost into its construction site, and checks that beavers finish them. It reads each lantern's light against the original's type (Spot), colour (red for the paper lantern), intensity, range, angle, position and direction, checks that every lantern glows with its light on at night and is dark with its light off by day, waits for a beaver to gain the Lantern need, then watches the nightfall wave frame by frame at speed 1: each lantern starts to light at its place in the wave, farthest from the map's high corner last, and its spot light's intensity fades in; at dawn each starts to go out within 5 s, unevenly, and fades over about a second; a dawn that catches a lantern part-way through its fade-in fades it from the strength reached; a lantern finished at night (its build time completed with `FinishNow`) is lit at once. It saves the game at night for the loaded-at-night batch, checks that the district centre's materials keep the game's `Shader Graphs/EnvironmentURP` rather than the bundle's copy, and checks the log for load errors.
- Each loaded-at-night batch loads the night save from the newest lanterns run of its faction and checks that every lantern is lit at full intensity on load, with no load error. Run the lanterns batch of that faction first. These two batches are not in RunAll.
- Each torii-gates batch checks the three torii needs (ids, old ids, order, Aesthetics, values) and each small gate's template values and its place in the Decoration group. It then places all five gates, puts each one's full cost into its construction site, and checks that beavers finish them, that the nav mesh crosses each arch, that a beaver gains the Ordinary and the Gorgeous need, and that the log has no load error.
- Each huge-torii-gates batch checks both Huge gates' template values (cost, sound, tool order, pivot, size, Great need and radius, keys, icon). It places both, puts their full cost into the construction sites, checks that each shows its construction model, that beavers finish them and that the finished models wear the bundle's materials. It then waits for a beaver to gain the Great need and checks each effect area against the footprint plus 25 or 35 on every side. On `_Mini` (32 by 32) both areas cover the whole map, so no cell beyond a radius can be probed there.
- The `showcase` batch is not a test and is not in RunAll: it captures Workshop media. It loads a copy of a save named `TEST MAP` from `Documents/Timberborn/Saves`, which must hold a straight street of the mod's buildings with the Great gates at one end. It shoots from the small-gate end toward the Great gates, at day, dusk and night, and writes PNG stills and 30 fps JPG frame sequences (sways, the nightfall wave timed to reach the street, a dolly, an orbit and a crane) to `<run>/showcase/`. It hides the GUI, forces the wind and turns sway on, and restores all three afterwards. `showcase-plains` builds its own street on Plains instead.
- The `localisation` batch is not in RunAll; run it when the text changes. It builds a paper lantern and a Treated gate in a Folktails game, loads enUS, jaJP, ruRU, deDE and zhCN in place, checks that the spot-check keys resolve with no raw key or English fallback, and screenshots both panels to `<run>/localisation/`. It loads the player's language again afterwards. The game caches panel titles and need names, so those stay in the first language in the screenshots.
- Each wind-sway batch checks the Treated gate's and the paper lantern's sway values. It then places and finishes two of each: Treated gates at Cw0 and Cw90, paper lanterns at Cw0 and Cw270. It waits for a wind of at least 0.4 (the paper lantern treats up to 0.2 as calm), then checks that every node (the gate's three paper strips, the lantern's four hanging lanterns) moves within an hour and that every node on all four buildings turns toward the wind and leans about the same level axis across it. It turns the Mod Settings toggle off and checks that the nodes return to their rest pose and stay still for an hour, turns it back on and checks that they sway again, and restores the player's setting, also when the batch ends early. Finally it checks the log for load errors.

## Test tiers

| Tier | When | Runs |
| --- | --- | --- |
| Quick | Every code or blueprint change | Build succeeds and deploys. Then, in one faction, the scenarios covering the changed buildings. |
| Visual | Material, light, bundle or sway changes | Night lighting test and wind sway test for the changed buildings, with screenshots |
| Full | Merging to main, a game or Mod Settings update, a release | Every scenario in Folktails and Iron Teeth, plus a run with Append Vanilla Resources also enabled |

| Area | Covering scenarios |
| --- | --- |
| Blueprints, collections, materials | Building placement test |
| Needs | Need effect test |
| Lights, bundle, wave and fade | Night lighting test |
| Sway component, Mod Settings | Wind sway test |
| Template names | Save compatibility test |

## Building placement test

- Preconditions: a new game on a small map, Folktails or Iron Teeth.
- Actions: open the Decoration group, place each building under test, and let beavers finish it.
- Expected: each building appears in its group at its original tool order, with its name and icon. Its construction model shows, then it finishes. `Player.log` has no exception mentioning a material, template, timbermesh or this mod.
- Status: Pending.

## Need effect test

- Preconditions: a finished gate or lantern, and a beaver within its radius.
- Expected: the right need (Lantern, Ordinary, Gorgeous or Great Torii Gate) shows under Aesthetics and rises while the beaver is in range.
- Status: Pending.

## Night lighting test

- Preconditions: finished lanterns.
- Actions: run past nightfall and past dawn.
- Expected: lanterns glow and cast their downward spot light at night (red for the paper lantern), and go dark by day. They light in a wave from the map edge, each fading in over about a second, and go out unevenly in the first 5 seconds of day.
- Status: Partially passed by Dev Tests in both factions (see the ticket 08 entry); the by-eye look is pending.

## Wind sway test

- Preconditions: a finished paper lantern and Treated gate, each placed at two different rotations.
- Expected: the hanging parts sway with the wind in each orientation. Turning the Mod Settings toggle off stops it, and turning it on resumes it.
- Status: Pending.

## Save compatibility test

- Preconditions: a save containing the original mod's buildings.
- Expected: it loads with no `TemplateMappingException`, the buildings are present, and beavers keep their torii needs.
- Status: Pending, approval-gated (needs the user's save).

## Localisation test

- Preconditions: a finished lantern and gate, a beaver with a torii need, the Mod Settings page open. Until tickets 04 and 06 land, use Modern Lantern 1 and a small gate.
- Actions: switch the game language to English, Japanese, Russian, German and Simplified Chinese in turn. The `localisation` batch does this in place and screenshots the paper lantern's and Treated gate's panels to `<run>/localisation/`.
- Expected: the lantern and gate names, descriptions and flavour text, the need name and the sway setting read in that language, with real „“ and – characters in German. No line falls back to English and no raw `minorunara.` key appears.
- Status: Passed by the `localisation` Dev Tests batch (see the 2026-11-23 entry).

## Not covered

- Mac asset bundle: no Mac to test on.
- Interaction with mods other than Append Vanilla Resources and Moddable Tool Groups.
- The Moddable Tool Groups sub-groups' look in the bottom bar: the runs confirm the groups are nested, not how they render.

## Result recording

Record each run under a dated heading in this file:

~~~md
## YYYY-MM-DD - [Test name]

- Version/environment:
- Configuration differences:
- Actions:
- Expected:
- Observed:
- Evidence:
- Status: Passed | Failed | Blocked | Pending | Partially passed
- Follow-up:
~~~

## 2026-11-23 - Ticket 02 tracer (Modern Lantern 1)

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new game on `_Mini`.
- Configuration differences: batches `lantern-tracer-folktails` and `lantern-tracer-ironteeth`; only this mod and Mod Settings enabled.
- Actions: checked the template values, placed and finished Modern Lantern 1, ran past nightfall and dawn, watched the Lantern need.
- Expected: no load errors; the lantern finishes, lights at night and goes dark by day; the Lantern need rises within radius 2.
- Observed: all five cases passed in both factions, with 0 errors and 0 exceptions. The 0.7 timbermesh loaded. Appending the nine vanilla materials to `Common` raised no "already loaded" error. `Player.log` has the configurator line once.
- Evidence: Dev Tests runs `20261123-081849-lantern-tracer-folktails` and `20261123-081944-lantern-tracer-ironteeth`.
- Status: Passed
- Follow-up: none for the tracer. The spot light comes in ticket 04.

## 2026-11-23 - Ticket 05 small torii gates and torii needs

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new game on `_Mini`.
- Configuration differences: batches `torii-gates-folktails` and `torii-gates-ironteeth`; only this mod and Mod Settings enabled.
- Actions: checked the three needs and five gate templates, placed and finished all five gates, checked nav-mesh paths through each arch, and watched the Ordinary and Gorgeous needs.
- Expected: no load errors; each gate finishes; beavers can path through; the right need rises within radius.
- Observed: all six cases passed in both factions, with 0 errors and 0 exceptions. In the test layout the district centre stands beside the Simple and Treated gates, so those two were checked from their open side only. The Primitive, Demo and Iron gates, with the same block layout, were crossed both ways. The Ordinary need reached about 0.97 and the Gorgeous need 1.
- Evidence: Dev Tests runs `20261123-083911-torii-gates-folktails` and `20261123-083951-torii-gates-ironteeth`. The first run (`20261123-083415`) crashed on two direct construction-base children under `#Unfinished`; they are now grouped under one parent.
- Status: Passed
- Follow-up: the Great need is registered but unused until ticket 06. Look at where the second construction base sits by eye when placing a gate in game.

## 2026-11-23 - Ticket 07 wind sway on the Treated gate

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new Folktails game on `_Mini`.
- Configuration differences: batch `wind-sway-folktails`; only this mod and Mod Settings enabled. The paper lantern isn't built yet (ticket 04).
- Actions: placed and finished Treated gates at Cw0 and Cw90, sampled the `#Empty.005`–`#Empty.007` strips in wind, turned the setting off and on.
- Expected: the strips sway with the wind in both orientations, around the same level axis; they stop at rest with the setting off and move again when it's back on.
- Observed: all five cases passed, with 0 errors and 0 exceptions, at wind strength 0.46. With the setting off, the largest angle from rest was 0 on both gates.
- Evidence: Dev Tests run `20261123-085303-wind-sway-folktails`.
- Status: Partially passed (Treated gate only)
- Follow-up: paper lantern sway with ticket 04. Check by eye that the strips lean downwind.

## 2026-11-23 - All batches on port-to-1-1 after review fixes

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new games on `_Mini`; build from `port-to-1-1` at the review-fix merge.
- Configuration differences: none; only this mod and Mod Settings enabled.
- Actions: ran `lantern-tracer-folktails`, `lantern-tracer-ironteeth`, `nightfall-wave`, `torii-gates-folktails`, `torii-gates-ironteeth`, `wind-sway-folktails` and `wind-sway-ironteeth`.
- Expected: every case passes in both factions, including sway now turning the strips toward the wind.
- Observed: 30 of 30 cases passed, with 0 errors and 0 exceptions in every run.
- Evidence: Dev Tests runs `20261123-091328` to `20261123-091610`.
- Status: Passed
- Follow-up: by-eye checks still open: the second construction base's position on the small gates, and the strips leaning downwind. Ticket 04 still needs the paper lantern's sway and the lights' fade.

## 2026-11-23 - Ticket 09 localisation files

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new Folktails game on `_Mini`; game language English.
- Configuration differences: batch `torii-gates-folktails`; only this mod and Mod Settings enabled.
- Actions: built and deployed with the four converted CSVs (enUS and jaJP 47 rows, deDE 44, ruRU 41), checked them against the enUS validator's rules, then ran the batch.
- Expected: the game loads the new enUS file without a localisation error, and the gates and needs still pass.
- Observed: all six cases passed, with 0 errors and 0 exceptions. `Player.log` has no localisation message.
- Evidence: Dev Tests run `20261123-101517-torii-gates-folktails`.
- Status: Partially passed (English only)
- Follow-up: the [Localisation test](#localisation-test) by a human in all four languages.

## 2026-11-23 - Ticket 06 Huge torii gates

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new games on `_Mini`.
- Configuration differences: batches `huge-torii-gates-folktails` and `huge-torii-gates-ironteeth`; only this mod and Mod Settings enabled. Built with ticket 04's lowercase bundle names cherry-picked.
- Actions: checked both templates, placed both gates with their full cost, watched them build and finish, waited for the Great need and compared each effect area with the original radius.
- Expected: no load errors; each gate shows its construction model and finishes; the finished models use FactionLogoTorii and HugeToriiMetal; the Great need rises within 25 (Iron Teeth gate) or 35 (Folktails gate).
- Observed: all five cases passed in both factions, with 0 errors and 0 exceptions. The construction meshes rendered with 95 and 226 vertices. The Great need reached 0.99999. The areas were the footprint plus the radius on every side, 51 by 59 and 75 by 79 cells, larger than the 32 by 32 map.
- Evidence: Dev Tests runs `20261123-112729-huge-torii-gates-ironteeth` and `20261123-112817-huge-torii-gates-folktails`. The red run `20261123-112639` failed on the missing templates. Run `20261123-112531` crashed on the mixed-case bundle names.
- Status: Partially passed (the by-eye look and the edge of the radius remain)
- Follow-up: a human looks at both construction models and the finished gates' materials in each faction, and checks on a larger map that a beaver past the radius gets no Great need.

## 2026-11-23 - Ticket 04 all six lanterns with spot lights

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new games on `_Mini`; Windows asset bundle from `tools/build_bundle.py` (Unity 6000.5.11f1).
- Configuration differences: batches `lanterns-folktails` and `lanterns-ironteeth`; only this mod and Mod Settings enabled.
- Actions: checked the six lantern templates, placed and finished all six, read each spot light, ran past dawn and nightfall, watched the Lantern need, and compared the district centre's shader with the bundle's copy.
- Expected: no load errors; every lantern finishes; each light is a downward Spot with the original's colour, intensity, range, angle and position, red for the paper lantern; glow and light are on at night and off by day; the Lantern need rises; vanilla materials keep the game's shader.
- Observed: all seven cases passed in both factions, with 0 errors and 0 exceptions. No `Default` material error from the paper lantern. Every light matched the inventory within 0.01; the paper lantern's is (0.973, 0.345, 0.224) at (0.566, 0.919, 1.497). The Lantern need reached about 0.94. Two `Shader Graphs/EnvironmentURP` copies are loaded; `Shader.Find` returns the game's, and all 14 environment materials on the district centre use it, none the bundle's.
- Evidence: Dev Tests runs `20261123-113045-lanterns-folktails` and `20261123-113117-lanterns-ironteeth`. The first run (`20261123-112337`) crashed on load: the bundle file `ToriiLanterns_win` didn't match its lowercase `AssetBundle.name`, so the game loaded it twice. The bundles now deploy as `toriilanterns_win` and `_mac`.
- Status: Partially passed (by-eye check pending)
- Follow-up: a human looks at night in both factions: the paper materials glow, each light lights the ground below its lantern, and the paper lantern's light reads red. Paper lantern sway is ticket 07; the nightfall wave is ticket 08.

## 2026-11-23 - Ticket 07 paper lantern sway

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new games on `_Mini`.
- Configuration differences: batches `wind-sway-folktails` and `wind-sway-ironteeth`; only this mod and Mod Settings enabled.
- Actions: checked both sway specs, placed and finished Treated gates at Cw0 and Cw90 and paper lanterns at Cw0 and Cw270, sampled every node in wind, turned the setting off and on.
- Expected: the paper lantern carries the original's values (speed 1.5, amplitude 10, max amplitude 20, max tilt 10, threshold 0.2); its `#Empty1`–`#Empty4` lanterns and the gate's strips sway in every orientation about one level across-wind axis; all nodes stop at rest with the setting off and move again when it's back on.
- Observed: all five cases passed in both factions, with 0 errors and 0 exceptions, at wind strength 0.91 (Folktails) and 0.95 (Iron Teeth). In an hour of wind each hanging lantern moved 17 to 36 degrees; with the setting off every node's largest angle from rest was 0.
- Evidence: Dev Tests runs `20261123-113611-wind-sway-folktails` and `20261123-113652-wind-sway-ironteeth`.
- Status: Passed (by-eye check pending)
- Follow-up: a human checks by eye that the strips and lanterns lean downwind, and that the paper lantern's light stays put while the lanterns sway.

## 2026-11-23 - Ticket 08 nightfall wave and dawn fade

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new games on `_Mini` (32 by 32), and loads of the night saves those games wrote.
- Configuration differences: batches `lanterns-folktails`, `lanterns-ironteeth`, `lanterns-loaded-at-night-folktails`, `lanterns-loaded-at-night-ironteeth`, `lantern-tracer-folktails` and `lantern-tracer-ironteeth`; only this mod and Mod Settings enabled. The wave cases run at speed 1.
- Actions: swapped `NightTimeLightControllerSpec` for `ToriiNightfallWaveSpec` on the six lanterns, then moved the clock to nightfall and dawn and sampled each spot light every frame. Moved dawn in while the wave was running. Finished a seventh lantern at night. Saved at night and loaded the save.
- Expected: each lantern starts to light at its place in the wave and fades in; each starts to go out within 5 s of dawn, unevenly, and fades over 1 s; a lantern caught mid fade-in by dawn fades from the strength reached; a lantern finished or loaded at night is lit at once at full intensity.
- Observed: all 11 lanterns cases passed in both factions, the two loaded-at-night cases passed in both, and the tracer batches passed, all with 0 errors and 0 exceptions. Onsets ran from 13.1 s (paper lantern, at y 20) to 15.1 s (indoor and garden lanterns, at y 17), each within 0.25 s of its delay. Dawn fade-outs started between 0.9 and 4.6 s (Folktails) and 1.5 and 4.2 s (Iron Teeth) and each lasted 1 s. Dawn caught the paper lantern at 0.217 of full; it held 0.217, then faded, while the five lanterns still waiting stayed dark. The late Indoor Lantern was at intensity 0.2 (full) on the frame it finished. After loading, all seven lanterns were lit at full intensity.
- Evidence: Dev Tests runs `20261123-114218-lanterns-folktails`, `20261123-114352-lanterns-ironteeth`, `20261123-114520-lanterns-loaded-at-night-folktails`, `20261123-114538-lanterns-loaded-at-night-ironteeth`, `20261123-114557-lantern-tracer-folktails` and `20261123-114628-lantern-tracer-ironteeth`. The red run `20261123-114052-lanterns-folktails`, before the blueprint change, had every lantern light at once at nightfall and go out at once at dawn.
- Status: Partially passed (by-eye check pending)
- Follow-up: a human watches a row of lanterns light in a visible wave at nightfall and go out unevenly at dawn. The late lantern's build time was completed with `FinishNow`, not by beavers; the game's own tick finished it.
- After merging ticket 07's paper lantern sway: `wind-sway-folktails` passed (run `20261123-115053`), but `lanterns-folktails` (run `20261123-114921`) failed one step. The paper lantern started to light at 12.62 s, 0.48 s before its 13.10 s delay; the other five matched within 0.03 s, and every other case passed. The sway component doesn't touch lights, so the cause is unknown. Not yet rerun.

## 2026-11-23 - port-to-1-1 after the review fixes

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new games on `_Mini`.
- Configuration differences: the integration branch at `5097c68`, built from the main checkout; only this mod and Mod Settings enabled.
- Actions: reran the lanterns batches after `NightfallWaveLight` switched to timing each phase from `Time.time`, then every batch whose test code the review touched, plus wind sway.
- Expected: every case passes, including the paper lantern's place in the nightfall wave.
- Observed: `lanterns-folktails` and `lanterns-ironteeth` passed 11 of 11, with the paper lantern back in its place in the wave. `lanterns-loaded-at-night-ironteeth`, both tracer batches, both small torii gate batches, both Huge torii gate batches and `wind-sway-folktails` passed. The first `wind-sway-ironteeth` run failed because the wind never reached 0.4 within a day and a half, so the paper lantern (threshold 0.2) never swayed. The rerun had wind 0.64 and passed 5 of 5.
- Evidence: Dev Tests runs `20261123-122733-lanterns-folktails`, `20261123-122902-lanterns-ironteeth`, `20261123-123044` to `20261123-123345`, the failed `20261123-123416-wind-sway-ironteeth` and the passing `20261123-123510-wind-sway-ironteeth`.
- Status: Passed (by-eye checks pending on tickets 04, 06, 07 and 08)
- Follow-up: the wind-sway batches depend on random weather reaching 0.4. Setting the wind in the case would remove that flake.

## 2026-11-23 - Buildings moved into the Decoration group

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, new games on `_Mini`.
- Configuration differences: uncommitted working tree on `master` after `a2119c8`; only this mod and Mod Settings enabled.
- Actions: moved all 13 buildings into the vanilla Decoration group (lanterns at tool orders 200-205, gates at 210-216) and removed the Lanterns and Torii Gates groups, then ran one batch per building set, alternating factions.
- Expected: every building reports `Decoration` and its new order, the mod adds no group of its own, and every other case still passes.
- Observed: `lantern-tracer-folktails` 5 of 5, `lanterns-ironteeth` 11 of 11, `torii-gates-folktails` 6 of 6 and `huge-torii-gates-ironteeth` 5 of 5 passed, with no load errors.
- Evidence: Dev Tests runs `20261123-124823-lantern-tracer-folktails`, `20261123-124854-lanterns-ironteeth`, `20261123-125022-torii-gates-folktails` and `20261123-125052-huge-torii-gates-ironteeth`.
- Status: Passed
- Follow-up: the other faction of each batch runs with the Full tier before release.

## 2026-11-23 - Localisation spot check in five languages

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, a new Folktails game on `_Mini`.
- Configuration differences: the new `localisation` batch, run alone (not in RunAll); only this mod and Mod Settings enabled.
- Actions: built a paper lantern and a Treated gate, loaded each language in place, read the spot-check keys and screenshotted both panels, then loaded the player's language again.
- Expected: every key resolves in each language with no raw key and no English fallback, and the panel text renders.
- Observed: both cases passed with 0 errors. All ten keys resolved in all five languages and none matched English. The Japanese, Chinese, Cyrillic and German text renders in the panels. The panel title and need name stay English after an in-place switch, like vanilla text, because the game caches them; a real language change reloads the game.
- Evidence: Dev Tests run `20261123-143922-localisation`.
- Status: Passed

## 2026-11-23 - Huge gate radius edge on a large map

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Timberborn Dev Tests, a new Folktails game on Plains (256×256).
- Configuration differences: `huge-torii-gates-folktails --map Plains`; only this mod and Mod Settings enabled.
- Actions: the standard Huge gate batch, on a map large enough to hold cells beyond either radius.
- Expected: each gate's effect area is its footprint plus its radius; the edge cell is in the Great effect and the cell beyond it is not.
- Observed: all five cases passed with 0 errors. Areas (103, 111)..(153, 169) for the Metal gate and (93, 102)..(167, 180) for the Wooden gate. Four cells beyond a radius were checked, all on the Wooden gate; the Metal gate's lie inside the Wooden gate's area.
- Evidence: Dev Tests run `20261123-144020-huge-torii-gates-folktails`.
- Status: Passed

## 2026-11-23 - Full tier, with and without Append Vanilla Resources

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Append Vanilla Resources 1.0.8.60 (Workshop 3302215152), Timberborn Dev Tests, new games on `_Mini`.
- Configuration differences: two passes. The first ran with only this mod and Mod Settings. The second also ran with Append Vanilla Resources, which the harness enables only as a required mod, so `AppendVanillaMaterials` was added to `RequiredMods` in the deployed manifest for that pass and removed afterwards by a rebuild. Each AVR run's `Player.log` lists it as loaded.
- Actions: each pass ran the 11 RunAll batches plus both loaded-at-night batches, each right after its faction's lanterns batch, so 13 batches per pass.
- Expected: every case passes in both factions in both passes, with no load error and no material clash.
- Observed: all 26 runs passed, with 0 errors and 0 exceptions, and no "already loaded" material error with Append Vanilla Resources present. The first pass and the first 10 AVR runs were built from `c7cf0e6`. The last three AVR runs were built from `14126c4`, which changes only localisation text and adds the localisation batch.
- Evidence: without AVR, Dev Tests runs `20261123-142313` to `20261123-143030` (13 runs). With AVR, `20261123-143116` to `20261123-143659` (10 runs), then `20261123-144633-huge-torii-gates-ironteeth`, `20261123-144706-wind-sway-folktails` and `20261123-144739-wind-sway-ironteeth`. The first AVR attempts at those three (`20261123-143729`, `-143801` and `-143836`) don't count: another session's build redeployed the shared mod folder, so AVR was off and they ran on that build.
- Status: Passed
- Follow-up: none.

## 2026-11-23 - Moddable Tool Groups sub-groups

- Version/environment: Timberborn 1.1.2.8, Mod Settings 1.1, Moddable Tool Groups 11.1.0 (Workshop 3612110827) with Harmony, Timberborn Dev Tests, new games on `_Mini`.
- Configuration differences: two runs of `torii-gates-folktails`. The first ran with only this mod and Mod Settings. The second also enabled Moddable Tool Groups, added to `RequiredMods` in the deployed manifest for that run and removed afterwards by a rebuild.
- Actions: the standard torii gate batch.
- Expected: both runs pass. Without Moddable Tool Groups, no load error from the two group blueprints. With it, `Player.log` shows both groups nested under Decoration and no Moddable Tool Groups warning about a missing group or template.
- Observed: both runs passed with 0 errors and 0 exceptions. With Moddable Tool Groups, `Player.log` has `ToriiLanterns: nesting ... under Decoration` for both group blueprints and no `does not exist` warning.
- Evidence: Dev Tests runs `20261123-185531-torii-gates-folktails` (without) and `20261123-185638-torii-gates-folktails` (with).
- Status: Passed
- Follow-up: check the sub-groups by eye in the bottom bar.
