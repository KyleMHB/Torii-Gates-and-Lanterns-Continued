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
