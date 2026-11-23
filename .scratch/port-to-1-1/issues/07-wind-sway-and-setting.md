# 07: Wind sway with a Mod Settings toggle

**What to build:** the paper lantern's four hanging lanterns and the Treated gate's three paper strips sway with the in-game wind, in the building's own orientation. A Mod Settings toggle turns sway off.

**Blocked by:** 04, 05.

**Status:** resolved

**Progress:** the sway component, its spec, the setting and both buildings' sway are built and pass the Dev Tests batches `wind-sway-folktails` and `wind-sway-ironteeth`. Only the by-eye check remains.

- [x] A sway component (a `BaseComponent` with per-frame update, modelled on vanilla `WindRotationAnimator`) is decorated onto a mod spec. The spec carries the original's per-building values for speed, amplitude, max amplitude, max tilt, threshold, node prefix and parent (in the inventory). It is added to the PaperLantern and TreatedToriiGate blueprints. The spec type name is unique to this mod.
- [x] Sway runs only on finished buildings and reads `WindService` direction and strength. It rotates nodes in local space, so a rotated building sways correctly. This fixes the original's world-rotation bug.
- [x] A Mod Settings owner keeps the original setting id, default, header and tooltip loc keys, with `ModId` equal to the manifest Id. It compiles against Mod Settings `version-1.1`.
- [x] Human, in game: both buildings sway at different rotations. Turning the setting off stops sway, and turning it back on resumes it. There is no exception in `Player.log`. (Covered by the Dev Tests wind-sway runs, which check both buildings at two rotations, the setting off and on, and the log; the by-eye look is under Remaining.)
- [x] Record results in `TESTING.md`.

Remaining:

- [x] Paper lantern sway, once ticket 04 builds the lantern: both batches passed (runs `20261123-113611`, `20261123-113652`).
- [x] By eye, in game: the strips lean downwind. (Also look that the paper lantern's lanterns lean downwind and its light stays still.)
- [x] Rerun `wind-sway-folktails` and `wind-sway-ironteeth` after the face-the-wind change: both passed (runs `20261123-091542`, `20261123-091610`).

## Comments

- `ChangeableOn` is deliberately `MainMenu | Game`, not the original's main menu only, because the port reacts to `ValueChanged` and sway stops or resumes at once.
- 2026-11-23: the user decided sway should match the original and turn each node to face the wind. The turn sits on each node's rest pose in its parent's frame, so it follows the building's orientation and strips on rotated buildings lean about the same across-wind axis.
- 2026-11-23: The user chose to keep the face-the-wind turn relative to the building. On a turned gate the strips face the wind in the gate's own frame, not one absolute world heading.
- 2026-11-23: The user confirmed the sway setting stays changeable in game (`ChangeableOn` MainMenu|Game).
- 2026-11-23: The paper lantern now carries `ToriiWindSwaySpec` with the inventory's values (speed 1.5, amplitude 10, max amplitude 20, max tilt 10, threshold 0.2), prefix `#Empty` under `#Finished`. The mesh has no `#Empty` parent node, only `#Empty1`–`#Empty4`, so the prefix matches exactly those four. The light is an attachment on `#Finished`, outside them, so it doesn't sway. The wind-sway batches now cover the gate (Cw0, Cw90) and the paper lantern (Cw0, Cw270) together, and wait for wind 0.4 instead of 0.3 because the lantern's 0.2 threshold would leave it swinging about a degree at 0.3. Both factions passed all five cases (runs `20261123-113611-wind-sway-folktails`, `20261123-113652-wind-sway-ironteeth`).
- 2026-11-23: The user checked by eye in a Folktails game launched with only this mod and Mod Settings (run `20261123-124125-smoke`, no errors or exceptions in `Player.log`) and reported it all looked right. Iron Teeth is covered by the Dev Tests batches.
