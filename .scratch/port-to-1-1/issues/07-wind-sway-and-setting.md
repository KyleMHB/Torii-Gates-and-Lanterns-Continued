# 07: Wind sway with a Mod Settings toggle

**What to build:** the paper lantern's four hanging lanterns and the Treated gate's three paper strips sway with the in-game wind, in the building's own orientation. A Mod Settings toggle turns sway off.

**Blocked by:** 04, 05.

**Status:** ready-for-agent (final in-game check is a human step)

**Progress:** the sway component, its spec, the setting and the Treated gate's sway are built, with the Dev Tests batch `wind-sway-folktails`. The paper lantern's sway waits on ticket 04, which builds the lantern.

- [ ] A sway component (a `BaseComponent` with per-frame update, modelled on vanilla `WindRotationAnimator`) is decorated onto a mod spec. The spec carries the original's per-building values for speed, amplitude, max amplitude, max tilt, threshold, node prefix and parent (in the inventory). It is added to the PaperLantern and TreatedToriiGate blueprints. The spec type name is unique to this mod.
- [ ] Sway runs only on finished buildings and reads `WindService` direction and strength. It rotates nodes in local space, so a rotated building sways correctly. This fixes the original's world-rotation bug.
- [ ] A Mod Settings owner keeps the original setting id, default, header and tooltip loc keys, with `ModId` equal to the manifest Id. It compiles against Mod Settings `version-1.1`.
- [ ] Human, in game: both buildings sway at different rotations. Turning the setting off stops sway, and turning it back on resumes it. There is no exception in `Player.log`.
- [ ] Record results in `TESTING.md`.
