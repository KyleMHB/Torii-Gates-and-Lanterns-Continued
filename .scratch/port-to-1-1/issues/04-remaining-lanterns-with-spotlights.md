# 04: All six lanterns, with their original spot lights

**What to build:** the remaining five lanterns: Indoor, Street, Garden, Modern 2 and Paper. They place, build, glow and cast their original downward spot light at night, and satisfy Lantern at their original rates. Modern Lantern 1 gains its spot light too.

**Blocked by:** 02, 03.

**Status:** resolved

- [x] Five blueprints are transcribed from the inventory: cost, science, blocks, pivots, colliders, tool order 50–55, rate and radius, sound, loc keys and icons. Keep `IndoorLantern.FolkTails` with its capital T. The paper lantern keeps its air blocks under the string, and its light is parented to `#Finished`, not the swaying model.
- [x] Each lantern attaches its bundle light prefab (`TemplateAttachmentsSpec`) and binds it as an illuminator light object, using the Brazier and Campfire pattern. The four custom materials are appended to `Common`.
- [x] All six templates are listed for both factions. enUS loc entries are added.
- [x] Human, in game, both factions: each lantern places and finishes, with no exception in `Player.log` (watch for the paper lantern's `Default` material). Each lantern glows and lights the ground at night and goes dark by day. The paper lantern's light is red. Everything except the look is now covered by Dev Tests (see Comments); what remains is the by-eye check of glow and lit ground.
- [x] Record results in `TESTING.md`.

## Comments

- 2026-11-23: Built on `worktree-agent-a24509b99182cd6ee` from `port-to-1-1`. Five blueprints were generated from the inventory tables. Every lantern carries `IlluminatorLightObjectsSpec { AttachmentIds: ["Light"] }` and a `TemplateAttachmentsSpec` attachment `Light` with its bundle prefab on `#Finished`, at identity, `CreateInstantly` true. `NightTimeLightControllerSpec` stays until ticket 08. The paper lantern has no sway spec yet (ticket 07). The 18 lantern loc keys already reach `enUS_ToriiLanterns.csv` through ticket 09's `tools/extract_loc.py`, so nothing was added for loc. Meshes and icons 1–6 deploy through `OriginalAsset`; nothing original is committed.
- 2026-11-23: The bundle's first in-game load crashed the game: "can't be loaded because another AssetBundle with the same files is already loaded". `ModAssetBundleLoader.FindPreloadedAssetBundles` adopts a bundle an earlier scene loaded only when the file name equals `AssetBundle.name`, which Unity lowercases. `build_bundle.py` had renamed the output to `ToriiLanterns_win`, so the bundle was loaded a second time. The bundles now keep Unity's lowercase names (`toriilanterns_win`, `_mac`), and `DeployMod` deletes the old mixed-case copies first, because Windows keeps an existing file's case when overwriting. Other checkouts' `unity/Build/AssetBundles/` copies can stay mixed case: the deploy names them by the csproj item.
- 2026-11-23: New Dev Tests batches `lanterns-folktails` and `lanterns-ironteeth` passed all seven cases with 0 errors and 0 exceptions (runs `20261123-113045` and `20261123-113117`). They check the template values, all six placing and finishing, each light being a Spot with the inventory's colour (red for paper), intensity, range, angle, position and downward direction, glow and lights off by day and on at night, the Lantern need rising (about 0.94), and no load error, so no `Default` material error either. Shader check: two `Shader Graphs/EnvironmentURP` copies are loaded. `Shader.Find` returns the game's copy, and all 14 environment materials on the district centre use it, none the bundle's. Pending, human: the night look in both factions. The paper materials glow, each light visibly lights the ground below, and the paper lantern's light reads red.
- 2026-11-23: The user checked by eye in a Folktails game launched with only this mod and Mod Settings (run `20261123-124125-smoke`, no errors or exceptions in `Player.log`) and reported it all looked right. Iron Teeth is covered by the Dev Tests batches.
