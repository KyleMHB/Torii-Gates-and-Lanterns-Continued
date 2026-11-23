# 08: Staggered nightfall wave and dawn fade

**What to build:** the original's night effect on top of vanilla night lighting. At nightfall, lanterns fade in over about 1 second in a wave that starts at the map edge. At dawn, each fades out at a random moment in the first 5 seconds.

**Blocked by:** 04.

**Status:** ready-for-agent (final in-game check is a human step)

- [ ] A lighting component is decorated onto a mod spec added to the six lanterns. It listens for the nighttime-start and daytime-start events and drives the lantern's `Illuminator` through its own `IlluminatorToggle`, using `SetStrength` for the fade.
- [ ] `NightTimeLightControllerSpec` is removed from the six lanterns; `CustomizableIlluminatorSpec` stays. The vanilla controller can't stay alongside the component. Decompiled `Illuminator` is on whenever any toggle is on (`_turnedOnToggles > 0`), so the vanilla toggle would light every lantern at once and cancel the wave.
- [ ] The wave delay is computed from the real map size, not the original's fixed 256 tiles. Fade duration and the random dawn window match the original.
- [ ] A lantern finished during the night lights immediately. A lantern loaded mid-night is lit on load.
- [ ] Human, in game: a row of lanterns lights in a visible wave at nightfall and goes out unevenly at dawn. There is no exception in `Player.log`.
- [ ] Record results in `TESTING.md`.

## Comments

- 2026-11-23: Ticket 03 is blocked (no Unity editor), so the user approved doing the bundle-free part early. The wave-and-fade component (`ToriiNightfallWaveSpec`, `NightfallWaveLight`) is merged to `port-to-1-1`, but no lantern has it yet. The Dev Tests case `wave.delay-from-map-size` passed in game (run `20261123-082520-nightfall-wave`). Still to do, once ticket 04 lands: attach the spec to the six lanterns and, in the same change, remove `NightTimeLightControllerSpec` from them. Then run the in-game wave check.
- 2026-11-23: the fade now scales `Light.intensity` too, from each `IlluminatorLightObjects` light's base intensity, since `SetStrength` only toggles `Light.enabled` on spot lights. A fade-out that starts part-way through a fade-in begins from the strength reached.
- 2026-11-23: Still to check once lanterns carry the component: the `Light.intensity` fade and taking the strength reached when dawn interrupts a fade-in (only the timing function has run in game). Possible follow-up: a nightfall during a fade-out restarts the fade-in from 0.
