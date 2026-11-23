# 02: Tracer: Modern Lantern 1 builds, lights and satisfies Lantern in both factions

**What to build:** the thinnest complete path through the port. A player enables the mod in 1.1.2.8, opens a new "Lanterns" tool group in either faction, places Modern Lantern 1, beavers build it, it lights at night and switches off by day, and beavers nearby gain the Lantern need. Modern Lantern 1 is the tracer because it uses only vanilla materials, Folktails and Iron Teeth mixed, so it needs no asset bundle. It still exercises the cross-faction material problem.

This ticket also sets up:

- the build: csproj, untracked `Timberborn.local.props` and deploy to the Mods folder;
- the manifest: Id, version, minimum game version and the Mod Settings dependency per the spec;
- an empty configurator that logs once on load.

**Blocked by:** None (can start immediately).

**Status:** ready-for-agent (final in-game check is a human step)

- [ ] The project builds with the existing .NET SDK and deploys the DLL, manifest and content to `Documents\Timberborn\Mods\<folder>`. Add `Timberborn.local.props` to `.gitignore` coverage (already `*.local.props`).
- [ ] The manifest has `Name`, `Version` 3.0.0, `Id`, `MinimumGameVersion` 1.1.1.0 and `RequiredMods` eMka.ModSettings ≥ 1.1.1.0, and parses as strict JSON. The `Description` follows the Templates manifest template.
- [ ] The `ModernLantern1.Folktails` blueprint matches the inventory: cost TreatedPlank 1, science 30, 1×1×2 blocks, collider box and sphere, tool order 53, Lantern 0.5/h, radius 2, Campfire sound, loc keys and icon. Vanilla night lighting (`NightTimeLightControllerSpec`, `CustomizableIlluminatorSpec`) is copied from the vanilla Lantern blueprint, without the spot light (that is ticket 04).
- [ ] The template is listed in both factions' building collections. The nine cross-faction vanilla materials from the inventory are appended to the `Common` material collection.
- [ ] A top-level "Lanterns" `BlockObjectToolGroupSpec` exists, with the original order, loc key and icon.
- [ ] enUS loc entries exist for this building and the group, sourced from the original's text.
- [ ] Original files (mesh, icon, text) are read from the research clone at build or deploy time, or copied only into the untracked deploy folder. They are not committed while ticket 01 is open.
- [ ] Human, in game, by hand, in Folktails **and** Iron Teeth:
  - `Player.log` shows the configurator line and no material, template or timbermesh exception;
  - the lantern places and finishes;
  - its illuminator switches on after nightfall and off after dawn. A glow may not show: this lantern has only vanilla materials and no spot light until ticket 04. Confirm the switch through the building's light colour option or a temporary log line, not by eye;
  - the Lantern need rises for a beaver standing within radius 2.
- [ ] Record the result (including whether the 0.7 timbermesh loaded and whether `Common` material appends raised "already loaded") in `TESTING.md`. If the material append fails, switch to the faction-collection fallback in the spec and re-test.
