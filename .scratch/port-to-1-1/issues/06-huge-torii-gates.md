# 06: The two Huge torii gates

**What to build:** both Huge gates, placeable by either faction, with their own construction models. Each satisfies the Great need: the Folktails gate at radius 35 over a 5×9×7 footprint, the Iron Teeth gate at radius 25 over 1×9×6.

**Blocked by:** 03, 05.

**Status:** resolved

- [x] Two blueprints transcribed from the inventory appendix: every block's matter below and occupations, pivot (0.5, 2.5, 0), all colliders, costs (MetalBlock 100 or TreatedPlank 200, plus BotChassis 1, BotHead 1 and BotLimb 4), tool order 506/507, the TributeToIngenuity sound, loc keys and icons.
- [x] `#Unfinished` uses the original construction models. The finished models use the bundle's FactionLogoTorii and HugeToriiMetal plus the vanilla cross-faction materials already in `Common`.
- [x] Both templates are listed for both factions. enUS loc entries are added.
- [x] Human, in game, both factions: both gates place, construct visibly and finish. The Great need rises within the right radius. There is no exception in `Player.log`.
- [x] Record results in `TESTING.md`.

## Comments

- 2026-11-23: Built on its own branch from `port-to-1-1`. `HugeToriiGate.IronTeeth` and `HugeToriiGate.Folktails` keep the original template names, so old saves map to them. The blocks, pivot and colliders were generated from the original prefabs (`_useNewOccupation` set on every block, -1 written as `All`) and match the inventory's appendix: 57 listed blocks on the Folktails gate and 24 on the Iron Teeth gate. `#Unfinished` has one child, `Model`, holding the construction mesh and its colliders. `ConstructionSiteProgressVisualizer` needs one stage more than there are thresholds, so with no thresholds it takes exactly one child, and shows it for the whole build. The original had no construction base under these gates. The four meshes and two icons deploy from the research clone through `OriginalAsset`. The enUS text needed no change, since `extract_loc.py` already carries the six `HugeToriiGateFT`/`IT` keys into the deployed CSV.
- 2026-11-23: Dev Tests batches `huge-torii-gates-folktails` and `huge-torii-gates-ironteeth` passed all five cases, with 0 errors and 0 exceptions. They check the template values, then show the construction model while each gate is unbuilt (95 vertices on Iron Teeth, 226 on Folktails), have beavers finish both gates and confirm the finished models wear the bundle's HugeToriiMetal and FactionLogoTorii. A beaver reached the Great need at about 1, and each gate's effect area is its footprint plus 35 or 25 on every side. The first run crashed on the mixed-case bundle names; ticket 04's fix (`3794559`, deploy under Unity's lowercase names) was cherry-picked to run.
- 2026-11-23: Still pending, human: in each faction, look at both construction models and the finished gates' materials, and see that beavers ignore the gate beyond its radius. `_Mini` is 32 by 32, smaller than either effect area (51 by 59 and 75 by 79), so no cell beyond the radius, nor at its edge, lies on that map. The batch checks the area's extents only, and needs a larger map to probe the edge.
- 2026-11-23: The user checked by eye in a Folktails game launched with only this mod and Mod Settings (run `20261123-124125-smoke`, no errors or exceptions in `Player.log`) and reported it all looked right. Iron Teeth is covered by the Dev Tests batches. The construction models and finished materials look right. Still open: on a map larger than 32×32, a beaver beyond the radius gets no Great need.
- 2026-11-23: The radius edge passed on Plains (256×256), run `20261123-144020-huge-torii-gates-folktails`: the edge cell on each side of the Wooden gate's 35-tile area is in the Great effect and the cell beyond it is not. The Metal gate's beyond cells all fall inside the Wooden gate's area. The full tier passed both batches in both factions, with and without Append Vanilla Resources.
