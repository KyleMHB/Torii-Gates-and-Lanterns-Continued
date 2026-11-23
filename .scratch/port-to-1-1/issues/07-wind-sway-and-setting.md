# 07: Wind sway with a Mod Settings toggle

**What to build:** the paper lantern's four hanging lanterns and the Treated gate's three paper strips sway with the in-game wind, in the building's own orientation. A Mod Settings toggle turns sway off.

**Blocked by:** 04, 05.

**Status:** ready-for-agent (final in-game check is a human step)

**Progress:** the sway component, its spec, the setting and the Treated gate's sway are built, with the Dev Tests batches `wind-sway-folktails` and `wind-sway-ironteeth`. The paper lantern's sway waits on ticket 04, which builds the lantern.

- [x] A sway component (a `BaseComponent` with per-frame update, modelled on vanilla `WindRotationAnimator`) is decorated onto a mod spec. The spec carries the original's per-building values for speed, amplitude, max amplitude, max tilt, threshold, node prefix and parent (in the inventory). It is added to the PaperLantern and TreatedToriiGate blueprints. The spec type name is unique to this mod. (PaperLantern pending 04)
- [x] Sway runs only on finished buildings and reads `WindService` direction and strength. It rotates nodes in local space, so a rotated building sways correctly. This fixes the original's world-rotation bug.
- [x] A Mod Settings owner keeps the original setting id, default, header and tooltip loc keys, with `ModId` equal to the manifest Id. It compiles against Mod Settings `version-1.1`.
- [x] Human, in game: both buildings sway at different rotations. Turning the setting off stops sway, and turning it back on resumes it. There is no exception in `Player.log`. (PaperLantern pending 04)
- [x] Record results in `TESTING.md`. (PaperLantern pending 04)

Remaining:

- [ ] Paper lantern sway, once ticket 04 builds the lantern.
- [ ] By eye, in game: the strips lean downwind.
- [x] Rerun `wind-sway-folktails` and `wind-sway-ironteeth` after the face-the-wind change: both passed (runs `20261123-091542`, `20261123-091610`).

## Comments

- `ChangeableOn` is deliberately `MainMenu | Game`, not the original's main menu only, because the port reacts to `ValueChanged` and sway stops or resumes at once.
- 2026-11-23: the user decided sway should match the original and turn each node to face the wind. The turn sits on each node's rest pose in its parent's frame, so it follows the building's orientation and strips on rotated buildings lean about the same across-wind axis.
- 2026-11-23: The user chose to keep the face-the-wind turn relative to the building. On a turned gate the strips face the wind in the gate's own frame, not one absolute world heading.
- 2026-11-23: The user confirmed the sway setting stays changeable in game (`ChangeableOn` MainMenu|Game).
