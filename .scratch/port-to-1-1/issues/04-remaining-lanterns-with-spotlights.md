# 04: All six lanterns, with their original spot lights

**What to build:** the remaining five lanterns: Indoor, Street, Garden, Modern 2 and Paper. They place, build, glow and cast their original downward spot light at night, and satisfy Lantern at their original rates. Modern Lantern 1 gains its spot light too.

**Blocked by:** 02, 03.

**Status:** ready-for-agent (final in-game check is a human step)

- [ ] Five blueprints are transcribed from the inventory: cost, science, blocks, pivots, colliders, tool order 50–55, rate and radius, sound, loc keys and icons. Keep `IndoorLantern.FolkTails` with its capital T. The paper lantern keeps its air blocks under the string, and its light is parented to `#Finished`, not the swaying model.
- [ ] Each lantern attaches its bundle light prefab (`TemplateAttachmentsSpec`) and binds it as an illuminator light object, using the Brazier and Campfire pattern. The four custom materials are appended to `Common`.
- [ ] All six templates are listed for both factions. enUS loc entries are added.
- [ ] Human, in game, both factions: each lantern places and finishes, with no exception in `Player.log` (watch for the paper lantern's `Default` material). Each lantern glows and lights the ground at night and goes dark by day. The paper lantern's light is red.
- [ ] Record results in `TESTING.md`.
