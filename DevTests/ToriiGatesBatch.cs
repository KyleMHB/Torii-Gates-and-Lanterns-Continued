using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.BlueprintSystem;
using Timberborn.Buildings;
using Timberborn.ConstructionSites;
using Timberborn.EntitySystem;
using Timberborn.GameFactionSystem;
using Timberborn.Goods;
using Timberborn.Navigation;
using Timberborn.NeedSpecs;
using Timberborn.ScienceSystem;
using Timberborn.TemplateSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 05: the five small torii gates and the three torii needs in one faction's new game. Expected values are literals
// from docs/research/original-mod-inventory.md (the original 0.7 prefabs and need files), not read from the blueprints.
public class ToriiGatesBatch : Batch
{
    private const string Ordinary = "OrdinaryToriiGate";
    private const string Gorgeous = "GorgeousToriiGate";
    private const string Great = "GreatToriiGate";

    private sealed record ExpectedNeed(string Id, int Order, string[] BackwardCompatibleIds);

    private static readonly ExpectedNeed[] Needs =
    {
        new(Ordinary, 55, new[] { "PrimitiveToriiGate", "SimpleToriiGate", "DemoToriiGate" }),
        new(Gorgeous, 56, new[] { "TreatedToriiGate", "IronToriiGate" }),
        new(Great, 57, new[] { "HugeToriiGateFT", "HugeToriiGateIT" }),
    };

    private sealed record ExpectedGate(string Template, string LocName, string Cost, int ToolOrder, string NeedId, int Radius, string Sound);

    private static readonly ExpectedGate[] Gates =
    {
        new("PrimitiveToriiGate.Folktails", "PrimitiveToriiGate", "Log 4", 61, Ordinary, 4, "Agora"),
        new("SimpleToriiGate.Folktails", "SimpleToriiGate", "Plank 10", 62, Ordinary, 5, "Agora"),
        new("DemoToriiGate.Folktails", "DemoToriiGate", "Log 6, Plank 4", 63, Ordinary, 5, "Agora"),
        new("TreatedToriiGate.Folktails", "TreatedToriiGate", "TreatedPlank 10", 64, Gorgeous, 6, "Agora"),
        new("IronToriiGate.IronTeeth", "IronToriiGate", "MetalBlock 5", 65, Gorgeous, 6, "Bell"),
    };

    private readonly string faction;

    public ToriiGatesBatch(string faction)
    {
        this.faction = faction;
    }

    public static string IdFor(string faction) => "torii-gates-" + faction.ToLowerInvariant();

    public override string Id => IdFor(faction);
    public override string Faction => faction;

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("gates.needs-registered", Levels.Mechanical),
        new PlannedCase("gates.templates-loaded", Levels.Mechanical),
        new PlannedCase("gates.place-and-finish", Levels.PlayerWorkflow),
        new PlannedCase("gates.beavers-walk-through", Levels.PlayerWorkflow),
        new PlannedCase("gates.needs-rise", Levels.PlayerWorkflow),
        new PlannedCase("gates.no-load-errors", Levels.Mechanical),
    };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        // ---- The three torii needs, as this faction's beavers have them ---------------------------------------------------
        var c = ctx.Begin("gates.needs-registered");
        var beaverNeeds = ctx.Get<FactionNeedService>().GetBeaverNeeds().ToList();
        foreach (var expected in Needs)
        {
            var need = beaverNeeds.FirstOrDefault(n => n.Id == expected.Id);
            if (!c.Step(need != null, $"beavers in a {faction} game have the {expected.Id} need")) continue;
            string compat = string.Join(", ", need.BackwardCompatibleIds);
            c.Observe(expected.Id, $"order {need.Order}, {need.NeedGroupId}, {CaseScope.Format(need.DailyDelta)}/day, " +
                                   $"wastable {need.Wastable}, wellbeing {need.GetFavorableWellbeing()}, old ids [{compat}]")
             .Expect(expected.Id, $"order {expected.Order}, Aesthetics, -2/day, wastable False, wellbeing 1, old ids [{string.Join(", ", expected.BackwardCompatibleIds)}]");
            c.Step(need.BackwardCompatibleIds.SequenceEqual(expected.BackwardCompatibleIds),
                $"{expected.Id} keeps the original per-gate ids, so old saves keep their values");
            c.Step(need.Order == expected.Order, $"{expected.Id} is listed at order {expected.Order}");
            c.Step(need.NeedGroupId == "Aesthetics", $"{expected.Id} shows under Aesthetics");
            c.Step(Mathf.Approximately(need.DailyDelta, -2f) && !need.Wastable && need.GetFavorableWellbeing() == 1,
                $"{expected.Id} falls by 2 a day, is not wastable and gives 1 wellbeing, as in the original");
            c.Step(need.DisplayNameLocKey == $"minorunara.ToriiGates.{expected.Id}Need.DisplaynameLocKey",
                $"{expected.Id} keeps the original name key");
        }
        var holder = CaseHelpers.NeedHolders(ctx, Ordinary).FirstOrDefault();
        c.Step(holder != null && Needs.All(n => holder.HasNeed(n.Id)), "a living beaver carries all three torii needs");
        c.Conclude();

        // ---- Each gate's template and the Torii Gates tool group -------------------------------------------------------------
        c = ctx.Begin("gates.templates-loaded");
        var mapper = ctx.Get<TemplateNameMapper>();
        var templates = new Dictionary<ExpectedGate, TemplateSpec>();
        foreach (var gate in Gates)
        {
            if (!c.Step(mapper.TryGetTemplate(gate.Template, out var template), $"{gate.Template} is a template in a {faction} game")) continue;
            templates[gate] = template;
            var building = template.GetSpec<BuildingSpec>();
            string cost = string.Join(", ", building.BuildingCost.Select(g => $"{g.Id} {g.Amount}"));
            var placeable = template.GetSpec<PlaceableBlockObjectSpec>();
            var blocks = template.GetSpec<BlockObjectSpec>();
            int radius = CaseHelpers.SpecProperty(template, "RangedEffectBuildingSpec", "EffectRadius") is int r ? r : -1;
            var effects = (CaseHelpers.SpecProperty(template, "ContinuousEffectBuildingSpec", "Effects") as IEnumerable<ContinuousEffectSpec>
                           ?? Enumerable.Empty<ContinuousEffectSpec>()).Select(e => $"{e.NeedId} {CaseScope.Format(e.PointsPerHour)}").ToList();
            var labels = template.GetSpec<LabeledEntitySpec>();

            c.Observe(gate.Template, $"{cost}; science {building.ScienceCost}; {building.SelectionSoundName}; " +
                                     $"{placeable.ToolGroupId} #{placeable.ToolOrder}; {string.Join(", ", effects)} within {radius}")
             .Expect(gate.Template, $"{gate.Cost}; science 0; {gate.Sound}; ToriiGates #{gate.ToolOrder}; {gate.NeedId} 1 within {gate.Radius}");
            c.Step(cost == gate.Cost && building.ScienceCost == 0, $"{gate.Template} costs {gate.Cost} and no science");
            c.Step(building.SelectionSoundName == gate.Sound, $"selecting {gate.Template} plays the {gate.Sound} sound");
            c.Step(placeable.ToolGroupId == "ToriiGates" && placeable.ToolOrder == gate.ToolOrder,
                $"{gate.Template} sits in the Torii Gates group at order {gate.ToolOrder}");
            c.Step(placeable.CustomPivot.HasCustomPivot && placeable.CustomPivot.Coordinates == new Vector3(0.5f, 0.5f, 0f),
                $"{gate.Template} rotates about the original pivot");
            c.Step(blocks.Size == new Vector3Int(1, 3, 2), $"{gate.Template} is 1 wide, 3 long and 2 tall (observed {blocks.Size})");
            c.Step(radius == gate.Radius && effects.Count == 1 && effects[0] == $"{gate.NeedId} 1",
                $"{gate.Template} raises {gate.NeedId} by 1 an hour within {gate.Radius} tiles");
            c.Step(CaseHelpers.HasSpecNamed(template, "BlockObjectNavMeshSettingsSpec"), $"{gate.Template} uses the nav-mesh settings spec");
            string loc = "minorunara.ToriiGates." + gate.LocName;
            c.Step(labels.DisplayNameLocKey == loc + ".DisplayName" && labels.DescriptionLocKey == loc + ".Description"
                   && labels.FlavorDescriptionLocKey == loc + ".Flavor", $"{gate.Template} keeps the original name, description and flavour keys");
        }
        var group = ctx.Get<ISpecService>().GetSpecs<BlockObjectToolGroupSpec>().FirstOrDefault(g => g.Id == "ToriiGates");
        if (c.Step(group != null, "the bottom bar has a top-level Torii Gates group"))
        {
            c.Observe("group", $"order {group.Order}, {group.NameLocKey}").Expect("group", "order 310, minorunara.ToriiGates.ToriiCategory.DisplayName");
            c.Step(group.Order == 310 && group.NameLocKey == "minorunara.ToriiGates.ToriiCategory.DisplayName",
                "the group keeps the original order 310 and name key");
        }
        c.Conclude();
        if (templates.Count == 0) yield break;

        // ---- Place all five as the player would and let beavers build them together -----------------------------------------
        c = ctx.Begin("gates.place-and-finish");
        // Torii needs before any gate exists, so the need case can tell a rise from a seeded value.
        float ordinaryBefore = CaseHelpers.MaxNeedPoints(ctx, Ordinary);
        float gorgeousBefore = CaseHelpers.MaxNeedPoints(ctx, Gorgeous);
        c.Observe("torii needs before placing", $"{Ordinary} {ordinaryBefore:0.###}, {Gorgeous} {gorgeousBefore:0.###}");
        var unlocking = ctx.Get<BuildingUnlockingService>();
        var placed = new Dictionary<ExpectedGate, BlockObject>();
        foreach (var pair in templates)
        {
            var buildingSpec = pair.Value.GetSpec<BuildingSpec>();
            if (!unlocking.Unlocked(buildingSpec))
            {
                unlocking.UnlockIgnoringCost(buildingSpec);
                c.Setup("Developer unlocked " + pair.Key.Template + " without spending science");
            }
            placed[pair.Key] = Kit.Place(ctx, pair.Key.Template);
        }
        yield return Wait.Frames(2);
        foreach (var pair in placed)
        {
            var site = pair.Value.GetComponent<ConstructionSite>();
            c.Step(site != null && !pair.Value.IsFinished, $"{pair.Key.Template} starts as a construction site");
            if (site == null) continue;
            // A new game lacks most of these goods (treated planks, metal blocks, Iron Teeth planks); deliver the full cost
            // so the case measures building, not the economy.
            foreach (var good in templates[pair.Key].GetSpec<BuildingSpec>().BuildingCost)
                site.Inventory.GiveExistingIgnoringCapacityReservation(new GoodAmount(good.Id, good.Amount));
            c.Setup($"Developer put the full cost of {pair.Key.Template} into its construction site");
        }
        var built = Wait.Until(() => placed.Values.All(b => b.IsFinished), 72f);
        yield return built;
        foreach (var pair in placed)
        {
            c.Step(pair.Value.IsFinished, $"beavers finish {pair.Key.Template} within three days");
            var site = pair.Value.GetComponent<ConstructionSite>();
            if (!pair.Value.IsFinished && site != null)
                c.Evidence($"{pair.Key.Template}: build progress {site.BuildTimeProgress:P0}, ready to finish {site.IsReadyToFinish}");
        }
        c.Conclude();
        var finished = placed.Where(p => p.Value.IsFinished).ToList();
        if (finished.Count == 0) yield break;
        yield return Wait.Frames(3);

        // ---- Beavers can walk through each finished gate -------------------------------------------------------------------
        c = ctx.Begin("gates.beavers-walk-through");
        var nav = ctx.Get<INavMeshService>();
        var blockService = ctx.Get<IBlockService>();
        int crossable = 0, entered = 0;
        foreach (var pair in finished)
        {
            var gate = pair.Value;
            var ground = gate.PositionedBlocks.GetAllBlocks().Where(b => b.Coordinates.z == gate.Coordinates.z).ToList();
            c.Step(ground.All(b => (b.Occupation & (BlockOccupations.Bottom | BlockOccupations.Floor)) == 0),
                $"{pair.Key.Template} leaves its ground cells open to walk on");
            // Through the arch: from the cell before the middle of the gate, across it, to the cell beyond. AreConnected reads
            // the direct nav-mesh edge, so it cannot route around the gate.
            Vector3Int before = gate.TransformCoordinates(new Vector3Int(-1, 1, 0));
            Vector3Int middle = gate.TransformCoordinates(new Vector3Int(0, 1, 0));
            Vector3Int beyond = gate.TransformCoordinates(new Vector3Int(1, 1, 0));
            // Kit.Place can put a gate against another building, whose walls block the edge from outside: in the first run
            // the district centre stood beside the Simple and Treated gates. A side like that says nothing about the gate,
            // so only the open side is checked there, and a full crossing needs both sides open.
            var open = new List<Vector3Int>();
            foreach (var side in new[] { before, beyond })
            {
                var obstacle = blockService.GetBottomObjectAt(side);
                if (obstacle != null && obstacle != gate)
                    c.Note($"{pair.Key.Template}: {obstacle.GetComponent<TemplateSpec>()?.TemplateName ?? obstacle.Name} stands at {side}, beside the arch");
                else if (!nav.IsOnNavMesh(side))
                    c.Note($"{pair.Key.Template}: the ground at {side}, beside the arch, is not walkable terrain here");
                else
                    open.Add(side);
            }
            if (open.Count == 0) continue;
            entered++;
            bool reachable = open.All(s => nav.AreConnected(s, middle) && nav.AreConnected(middle, s));
            c.Observe(pair.Key.Template, $"{string.Join(", ", open)} <-> {middle}: {(reachable ? "connected" : "blocked")}");
            if (open.Count == 2)
            {
                crossable++;
                c.Step(reachable, $"beavers can walk through {pair.Key.Template} in both directions");
            }
            else
            {
                c.Step(reachable, $"beavers can walk into and out of {pair.Key.Template}'s arch from its open side");
            }
        }
        c.Step(entered == finished.Count, "every finished gate has an open side to check its arch from");
        c.Step(crossable > 0, "at least one gate stands with walkable ground on both sides of its arch");
        c.Conclude();

        // ---- A beaver within radius gains the right torii need -------------------------------------------------------------
        c = ctx.Begin("gates.needs-rise");
        foreach (var (needId, baseline) in new[] { (Ordinary, ordinaryBefore), (Gorgeous, gorgeousBefore) })
        {
            var sources = finished.Where(p => p.Key.NeedId == needId).ToList();
            if (sources.Count == 0)
            {
                c.Step(false, $"a finished gate gives {needId}");
                continue;
            }
            // Nothing else on a new map supplies these needs, so a value above the pre-placement maximum came from a gate.
            if (baseline > 0.01f) c.Note($"beavers already had {needId} {baseline:0.###} before placing; the check needs a rise above it");
            float threshold = Mathf.Max(baseline, 0f) + 0.01f;
            Timberborn.NeedSystem.NeedManager raised = null;
            var rise = Wait.Until(() =>
            {
                raised = CaseHelpers.NeedHolders(ctx, needId).FirstOrDefault(n => n.GetNeedPoints(needId) > threshold);
                return raised != null;
            }, 48f);
            yield return rise;
            c.Step(!rise.TimedOut, $"a beaver near the {string.Join(" or ", sources.Select(s => s.Key.LocName))} gains {needId} within two days");
            if (raised == null) continue;
            var nearest = sources.OrderBy(s => Vector3.Distance(s.Value.Transform.position, raised.Transform.position)).First();
            float distance = Vector3.Distance(nearest.Value.Transform.position, raised.Transform.position);
            c.Observe(needId, raised.GetNeedPoints(needId));
            c.Evidence($"{raised.Name} gained {needId} {raised.GetNeedPoints(needId):0.###}, {distance:0.#} m from {nearest.Key.Template} " +
                       $"(radius {nearest.Key.Radius})");
        }
        c.Conclude();

        // ---- Errors logged anywhere in this run, from game load on ----------------------------------------------------------
        c = ctx.Begin("gates.no-load-errors");
        CaseHelpers.CheckNoLoadErrors(c);
        c.Conclude();
    }
}
