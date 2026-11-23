# 06: The two Huge torii gates

**What to build:** both Huge gates, placeable by either faction, with their own construction models. Each satisfies the Great need: the Folktails gate at radius 35 over a 5×9×7 footprint, the Iron Teeth gate at radius 25 over 1×9×6.

**Blocked by:** 03, 05.

**Status:** ready-for-agent (final in-game check is a human step)

- [ ] Two blueprints transcribed from the inventory appendix: every block's matter below and occupations, pivot (0.5, 2.5, 0), all colliders, costs (MetalBlock 100 or TreatedPlank 200, plus BotChassis 1, BotHead 1 and BotLimb 4), tool order 506/507, the TributeToIngenuity sound, loc keys and icons.
- [ ] `#Unfinished` uses the original construction models. The finished models use the bundle's FactionLogoTorii and HugeToriiMetal plus the vanilla cross-faction materials already in `Common`.
- [ ] Both templates are listed for both factions. enUS loc entries are added.
- [ ] Human, in game, both factions: both gates place, construct visibly and finish. The Great need rises within the right radius. There is no exception in `Player.log`.
- [ ] Record results in `TESTING.md`.
