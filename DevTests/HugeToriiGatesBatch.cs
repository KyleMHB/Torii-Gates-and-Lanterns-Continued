using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.ConstructionSites;
using Timberborn.Coordinates;
using Timberborn.EntitySystem;
using Timberborn.NeedSpecs;
using Timberborn.RangedEffectSystem;
using Timberborn.TemplateSystem;
using Timberborn.TerrainSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 06: the two Huge torii gates in one faction's new game. Expected values are literals from
// docs/research/original-mod-inventory.md (the original 0.7 prefabs), not read from the blueprints.
public class HugeToriiGatesBatch : Batch
{
    private const string Great = "GreatToriiGate";

    private sealed record ExpectedGate(string Template, string LocName, string Cost, int ToolOrder, int Radius, Vector3Int Size,
                                       string[] CustomMaterials);

    private static readonly ExpectedGate[] Gates =
    {
        new("HugeToriiGate.IronTeeth", "HugeToriiGateIT", "MetalBlock 100, BotChassis 1, BotHead 1, BotLimb 4", 506, 25,
            new Vector3Int(1, 9, 6), new[] { "FactionLogoTorii", "HugeToriiMetal" }),
        new("HugeToriiGate.Folktails", "HugeToriiGateFT", "TreatedPlank 200, BotChassis 1, BotHead 1, BotLimb 4", 507, 35,
            new Vector3Int(5, 9, 7), new[] { "FactionLogoTorii" }),
    };

    private readonly string faction;

    public HugeToriiGatesBatch(string faction)
    {
        this.faction = faction;
    }

    public override string Id => "huge-torii-gates-" + faction.ToLowerInvariant();
    public override string Faction => faction;

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("huge.templates-loaded", Levels.Mechanical),
        new PlannedCase("huge.place-and-finish", Levels.PlayerWorkflow),
        new PlannedCase("huge.need-rises", Levels.PlayerWorkflow),
        new PlannedCase("huge.radius-bounds", Levels.Mechanical),
        new PlannedCase("huge.no-load-errors", Levels.Mechanical),
    };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        // ---- Both templates, as this faction's build menu has them ----------------------------------------------------------
        var c = ctx.Begin("huge.templates-loaded");
        var mapper = ctx.Get<TemplateNameMapper>();
        var templates = new List<ExpectedGate>();
        foreach (var gate in Gates)
        {
            if (!c.Step(mapper.TryGetTemplate(gate.Template, out var template), $"{gate.Template} is a template in a {faction} game")) continue;
            templates.Add(gate);
            var building = template.GetSpec<BuildingSpec>();
            string cost = string.Join(", ", building.BuildingCost.Select(g => $"{g.Id} {g.Amount}"));
            var placeable = template.GetSpec<PlaceableBlockObjectSpec>();
            var blocks = template.GetSpec<BlockObjectSpec>();
            int radius = CaseHelpers.SpecProperty(template, "RangedEffectBuildingSpec", "EffectRadius") is int r ? r : -1;
            var effects = (CaseHelpers.SpecProperty(template, "ContinuousEffectBuildingSpec", "Effects") as IEnumerable<ContinuousEffectSpec>
                           ?? Enumerable.Empty<ContinuousEffectSpec>()).Select(e => $"{e.NeedId} {CaseScope.Format(e.PointsPerHour)}").ToList();
            var labels = template.GetSpec<LabeledEntitySpec>();

            c.Observe(gate.Template, $"{cost}; science {building.ScienceCost}; {building.SelectionSoundName}; " +
                                     $"{placeable.ToolGroupId} #{placeable.ToolOrder}; {blocks.Size}; {string.Join(", ", effects)} within {radius}")
             .Expect(gate.Template, $"{gate.Cost}; science 0; TributeToIngenuity; ToriiGates #{gate.ToolOrder}; {gate.Size}; {Great} 1 within {gate.Radius}");
            c.Step(cost == gate.Cost && building.ScienceCost == 0, $"{gate.Template} costs {gate.Cost} and no science");
            c.Step(building.SelectionSoundName == "TributeToIngenuity", $"selecting {gate.Template} plays the TributeToIngenuity sound");
            c.Step(placeable.ToolGroupId == "ToriiGates" && placeable.ToolOrder == gate.ToolOrder,
                $"{gate.Template} sits in the Torii Gates group at order {gate.ToolOrder}");
            c.Step(placeable.CustomPivot.HasCustomPivot && placeable.CustomPivot.Coordinates == new Vector3(0.5f, 2.5f, 0f),
                $"{gate.Template} rotates about the original pivot (0.5, 2.5, 0)");
            c.Step(blocks.Size == gate.Size, $"{gate.Template} is {gate.Size.x}×{gate.Size.y}×{gate.Size.z} (observed {blocks.Size})");
            c.Step(radius == gate.Radius && effects.Count == 1 && effects[0] == $"{Great} 1",
                $"{gate.Template} raises {Great} by 1 an hour within {gate.Radius} tiles");
            c.Step(CaseHelpers.HasSpecNamed(template, "BlockObjectNavMeshSettingsSpec"), $"{gate.Template} uses the nav-mesh settings spec");
            string loc = "minorunara.ToriiGates." + gate.LocName;
            c.Step(labels.DisplayNameLocKey == loc + ".DisplayName" && labels.DescriptionLocKey == loc + ".Description"
                   && labels.FlavorDescriptionLocKey == loc + ".Flavor", $"{gate.Template} keeps the original name, description and flavour keys");
            c.Step(labels.Icon.Path == $"Buildings/Decorations/ToriiGate/{gate.LocName}Icon" && labels.Icon.Asset,
                $"{gate.Template} uses the original icon, and it loads");
        }
        c.Conclude();
        if (templates.Count == 0) yield break;

        // ---- Place both as the player would and let beavers build them --------------------------------------------------------
        c = ctx.Begin("huge.place-and-finish");
        float greatBefore = CaseHelpers.MaxNeedPoints(ctx, Great);
        c.Observe("Great need before placing", $"{greatBefore:0.###}");
        // A new game has none of the treated planks, metal blocks or bot parts, so each site gets its full cost. The Folktails
        // gate is 5×9, so the search reaches further than the default.
        var placed = templates.ToDictionary(g => g, g => CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, g.Template, maxRing: 24));
        yield return Wait.Frames(2);
        foreach (var pair in placed)
        {
            c.Step(pair.Value.GetComponent<ConstructionSite>() != null && !pair.Value.IsFinished, $"{pair.Key.Template} starts as a construction site");
            var model = pair.Value.GetComponent<BuildingModel>();
            var unfinished = model.UnfinishedModel;
            var renderers = unfinished ? unfinished.GetComponentsInChildren<MeshRenderer>(false) : new MeshRenderer[0];
            int vertices = renderers.Select(r => r.GetComponent<MeshFilter>()).Where(f => f && f.sharedMesh).Sum(f => f.sharedMesh.vertexCount);
            c.Observe($"{pair.Key.Template} construction model", $"{renderers.Length} renderers, {vertices} vertices, " +
                      $"materials [{string.Join(", ", renderers.SelectMany(r => r.sharedMaterials).Where(m => m).Select(m => m.name).Distinct())}]");
            c.Step(unfinished && unfinished.activeInHierarchy && vertices > 0,
                $"{pair.Key.Template} shows its original construction model while unbuilt");
        }
        var built = Wait.Until(() => placed.Values.All(b => b.IsFinished), 72f);
        yield return built;
        foreach (var pair in placed)
        {
            c.Step(pair.Value.IsFinished, $"beavers finish {pair.Key.Template} within three days");
            var site = pair.Value.GetComponent<ConstructionSite>();
            if (!pair.Value.IsFinished && site != null)
                c.Evidence($"{pair.Key.Template}: build progress {site.BuildTimeProgress:P0}, ready to finish {site.IsReadyToFinish}");
            if (!pair.Value.IsFinished) continue;
            // The bundle's materials resolved on the finished model, rather than the error shader or nothing.
            var materials = pair.Value.GetComponent<BuildingModel>().FinishedModel.GetComponentsInChildren<MeshRenderer>(false)
                .SelectMany(r => r.sharedMaterials).Where(m => m).Select(m => m.name).Distinct().ToList();
            c.Observe($"{pair.Key.Template} finished materials", string.Join(", ", materials));
            foreach (var custom in pair.Key.CustomMaterials)
                c.Step(materials.Any(m => m.Contains(custom)), $"the finished {pair.Key.Template} wears the bundle's {custom} material");
        }
        c.Conclude();
        var finished = placed.Where(p => p.Value.IsFinished).ToList();
        if (finished.Count == 0) yield break;

        // ---- A beaver within radius gains the Great need ----------------------------------------------------------------------
        c = ctx.Begin("huge.need-rises");
        if (greatBefore > 0.01f) c.Note($"beavers already had {Great} {greatBefore:0.###} before placing; the check needs a rise above it");
        float threshold = Mathf.Max(greatBefore, 0f) + 0.01f;
        Timberborn.NeedSystem.NeedManager raised = null;
        var rise = Wait.Until(() =>
        {
            raised = CaseHelpers.NeedHolders(ctx, Great).FirstOrDefault(n => n.GetNeedPoints(Great) > threshold);
            return raised != null;
        }, 48f);
        yield return rise;
        c.Step(!rise.TimedOut, $"a beaver near a Huge gate gains {Great} within two days");
        if (raised != null)
        {
            Vector3Int cell = CoordinateSystem.WorldToGridInt(raised.Transform.position);
            var within = finished.Where(p => InArea(ExpectedArea(p.Value, p.Key.Radius), cell)).Select(p => p.Key.Template).ToList();
            c.Observe(Great, raised.GetNeedPoints(Great));
            c.Evidence($"{raised.Name} gained {Great} {raised.GetNeedPoints(Great):0.###} at {cell}, within the area of " +
                       $"[{string.Join(", ", within)}]");
            c.Step(within.Count > 0, "the beaver that gained the need stands within a Huge gate's radius");
        }
        c.Conclude();

        // ---- The effect reaches the radius and stops there ---------------------------------------------------------------------
        c = ctx.Begin("huge.radius-bounds");
        var mapSize = ctx.Get<ITerrainService>().Size;
        c.Observe("map size", $"{mapSize.x}×{mapSize.y}");
        var areas = finished.ToDictionary(p => p.Key, p => ExpectedArea(p.Value, p.Key.Radius));
        int beyondChecked = 0;
        foreach (var pair in finished)
        {
            var (min, max) = areas[pair.Key];
            // The game's own area for this gate (what RangedEffectBuilding hands its applier) against the footprint plus the
            // original radius on every side.
            var game = pair.Value.GetComponent<BlockObjectRange>().GetBlocksInRectangularRadius(pair.Key.Radius).ToList();
            var gameMin = new Vector2Int(game.Min(v => v.x), game.Min(v => v.y));
            var gameMax = new Vector2Int(game.Max(v => v.x), game.Max(v => v.y));
            c.Observe($"{pair.Key.Template} area", $"{gameMin}..{gameMax}").Expect($"{pair.Key.Template} area", $"{min}..{max}");
            c.Step(gameMin == min && gameMax == max, $"{pair.Key.Template}'s effect area is its footprint plus {pair.Key.Radius} tiles on every side");

            int midX = (min.x + max.x) / 2, midY = (min.y + max.y) / 2;
            var edges = new[]
            {
                (new Vector2Int(max.x, midY), new Vector2Int(max.x + 1, midY)),
                (new Vector2Int(min.x, midY), new Vector2Int(min.x - 1, midY)),
                (new Vector2Int(midX, max.y), new Vector2Int(midX, max.y + 1)),
                (new Vector2Int(midX, min.y), new Vector2Int(midX, min.y - 1)),
            };
            foreach (var (edge, beyond) in edges)
            {
                if (OnMap(mapSize, edge))
                    c.Step(GreatActiveAt(ctx, edge), $"a beaver at {edge}, {pair.Key.Radius} tiles out from {pair.Key.Template}, is in the {Great} effect");
                if (!OnMap(mapSize, beyond))
                {
                    c.Note($"{beyond}, just beyond {pair.Key.Template}'s radius, is off the {mapSize.x}×{mapSize.y} map");
                    continue;
                }
                if (areas.Values.Any(a => InArea(a, new Vector3Int(beyond.x, beyond.y, 0))))
                {
                    c.Note($"{beyond}, just beyond {pair.Key.Template}'s radius, is inside the other gate's radius");
                    continue;
                }
                beyondChecked++;
                c.Step(!GreatActiveAt(ctx, beyond), $"a beaver at {beyond}, one tile beyond {pair.Key.Template}'s radius, gets no {Great}");
            }
        }
        if (beyondChecked == 0) c.Note("no cell just beyond either radius lies on this map outside the other gate's radius");
        c.Observe("cells checked beyond a radius", beyondChecked);
        c.Conclude();

        // ---- Errors logged anywhere in this run, from game load on ----------------------------------------------------------
        c = ctx.Begin("huge.no-load-errors");
        CaseHelpers.CheckNoLoadErrors(c);
        c.Conclude();
    }

    // The footprint's cells widened by the radius on every side, inclusive.
    private static (Vector2Int Min, Vector2Int Max) ExpectedArea(BlockObject gate, int radius)
    {
        var cells = gate.PositionedBlocks.GetAllBlocks().Select(b => b.Coordinates).ToList();
        return (new Vector2Int(cells.Min(v => v.x) - radius, cells.Min(v => v.y) - radius),
                new Vector2Int(cells.Max(v => v.x) + radius, cells.Max(v => v.y) + radius));
    }

    private static bool InArea((Vector2Int Min, Vector2Int Max) area, Vector3Int cell) =>
        cell.x >= area.Min.x && cell.x <= area.Max.x && cell.y >= area.Min.y && cell.y <= area.Max.y;

    private static bool OnMap(Vector3Int size, Vector2Int cell) => cell.x >= 0 && cell.y >= 0 && cell.x < size.x && cell.y < size.y;

    // The active ranged effects a beaver standing outdoors on this cell receives, as RangedEffectSubject reads them. The
    // service is internal, so it is reached by name.
    private static bool GreatActiveAt(BatchContext ctx, Vector2Int cell)
    {
        var serviceType = typeof(RangedEffectBuilding).Assembly.GetType("Timberborn.RangedEffectSystem.RangedEffectService", true);
        var service = typeof(BatchContext).GetMethod(nameof(BatchContext.Get)).MakeGenericMethod(serviceType).Invoke(ctx, null);
        var effects = (IEnumerable)serviceType.GetMethod("GetEffectsAffectingCoordinates").Invoke(service, new object[] { cell });
        foreach (var effect in effects)
        {
            var baseEffect = effect.GetType().GetProperty("BaseEffect").GetValue(effect);
            if ((string)baseEffect.GetType().GetProperty("NeedId").GetValue(baseEffect) == Great) return true;
        }
        return false;
    }
}
