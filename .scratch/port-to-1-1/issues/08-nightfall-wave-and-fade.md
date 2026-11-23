# 08: Staggered nightfall wave and dawn fade

**What to build:** the original's night effect on top of vanilla night lighting. At nightfall, lanterns fade in over about 1 second in a wave that starts at the map edge. At dawn, each fades out at a random moment in the first 5 seconds.

**Blocked by:** 04.

**Status:** ready-for-human (built and checked by Dev Tests; the by-eye wave check remains)

- [x] A lighting component is decorated onto a mod spec added to the six lanterns. It listens for the nighttime-start and daytime-start events and drives the lantern's `Illuminator` through its own `IlluminatorToggle`, using `SetStrength` for the fade.
- [x] `NightTimeLightControllerSpec` is removed from the six lanterns; `CustomizableIlluminatorSpec` stays. The vanilla controller can't stay alongside the component. Decompiled `Illuminator` is on whenever any toggle is on (`_turnedOnToggles > 0`), so the vanilla toggle would light every lantern at once and cancel the wave.
- [x] The wave delay is computed from the real map size, not the original's fixed 256 tiles. Fade duration and the random dawn window match the original.
- [x] A lantern finished during the night lights immediately. A lantern loaded mid-night is lit on load.
- [ ] Human, in game: a row of lanterns lights in a visible wave at nightfall and goes out unevenly at dawn. There is no exception in `Player.log`.
- [x] Record results in `TESTING.md`.

## Comments

- 2026-11-23: Ticket 03 is blocked (no Unity editor), so the user approved doing the bundle-free part early. The wave-and-fade component (`ToriiNightfallWaveSpec`, `NightfallWaveLight`) is merged to `port-to-1-1`, but no lantern has it yet. The Dev Tests case `wave.delay-from-map-size` passed in game (run `20261123-082520-nightfall-wave`). Still to do, once ticket 04 lands: attach the spec to the six lanterns and, in the same change, remove `NightTimeLightControllerSpec` from them. Then run the in-game wave check.
- 2026-11-23: the fade now scales `Light.intensity` too, from each `IlluminatorLightObjects` light's base intensity, since `SetStrength` only toggles `Light.enabled` on spot lights. A fade-out that starts part-way through a fade-in begins from the strength reached.
- 2026-11-23: Still to check once lanterns carry the component: the `Light.intensity` fade and taking the strength reached when dawn interrupts a fade-in (only the timing function has run in game). Possible follow-up: a nightfall during a fade-out restarts the fade-in from 0.
- 2026-11-23: All six lanterns now carry `ToriiNightfallWaveSpec` in place of `NightTimeLightControllerSpec`; `CustomizableIlluminatorSpec` stays. Dev Tests passed in both factions on `_Mini` (runs `20261123-114218-lanterns-folktails` and `20261123-114352-lanterns-ironteeth`, 11 of 11 cases each; red run `20261123-114052` before the blueprint change). The six lanterns started to light 13.1 to 15.1 s after nightfall, each within 0.25 s of its delay, farthest from the (32, 32) corner last. At dawn they started to go out between 0.9 and 4.6 s, each fading over 1 s, and every spot light's `Light.intensity` passed through part strength both ways. Dawn caught the paper lantern at 0.217 of its fade-in; it held 0.217 and faded from there, and the lanterns still waiting in the wave stayed dark. A lantern finished at night (build time completed with `FinishNow`, then finished by the game's tick) was lit at full intensity on the frame it finished. Loading the night save the lanterns batch writes, all seven lanterns were lit at full intensity (runs `20261123-114520-lanterns-loaded-at-night-folktails` and `20261123-114538-lanterns-loaded-at-night-ironteeth`). The tracer batches passed too (`20261123-114557`, `20261123-114628`). Left for the user: watching the wave and the uneven dawn by eye.
- 2026-11-23: After merging ticket 07's paper lantern sway, `wind-sway-folktails` passed (`20261123-115053`), but `lanterns-folktails` (`20261123-114921`) failed one step of `lanterns.nightfall-wave`. The paper lantern started to light 0.48 s before its 13.10 s delay; the other five lanterns and every other case were fine. The sway component doesn't touch lights, and a frame-sampling error can only make an onset late, so the cause is open. Next: rerun `lanterns-folktails` to see whether it repeats.
