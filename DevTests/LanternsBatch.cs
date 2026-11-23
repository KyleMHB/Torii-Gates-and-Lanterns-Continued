using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.ConstructionSites;
using Timberborn.EntitySystem;
using Timberborn.GameDistricts;
using Timberborn.Illumination;
using Timberborn.NeedSpecs;
using Timberborn.NeedSystem;
using Timberborn.Rendering;
using Timberborn.TemplateSystem;
using Timberborn.TimeSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 04: all six lanterns, with their bundle spot lights, in one faction's new game. Expected values are literals from
// docs/research/original-mod-inventory.md (the original 0.7 prefabs and their Unity lights), not read from the blueprints.
public class LanternsBatch : Batch
{
    private const string NeedId = "Lantern";
    private const string EnvironmentShader = "Shader Graphs/EnvironmentURP";
    private static readonly Color Warm = new(0.9725f, 0.8125f, 0.2235f);
    private static readonly Color Red = new(0.9725f, 0.3451f, 0.2235f);

    // Light position is building-local, in Unity axes (y up), as the original prefab had it under #Finished.
    private sealed record ExpectedLantern(string Template, string LocName, string Cost, int ToolOrder, float Rate, int Radius,
        Vector3Int Size, Vector3 LightAt, Color LightColor, float Intensity, float Range, float SpotAngle);

    private static readonly ExpectedLantern[] Lanterns =
    {
        new("IndoorLantern.FolkTails", "IndoorLantern", "Log 2", 50, 0.1f, 1, new(1, 1, 1), new(0.494f, 0.265f, 0.119f), Warm, 0.2f, 1.0f, 120.408f),
        new("StreetLantern.Folktails", "StreetLantern", "Log 2, Plank 4", 51, 0.3f, 1, new(1, 1, 1), new(0.499f, 0.607f, 0.165f), Warm, 0.5f, 1.0f, 160.031f),
        new("GardenLantern.Folktails", "GardenLantern", "Explosives 1", 52, 0.4f, 1, new(1, 1, 1), new(0.499f, 1.14f, 0.113f), Warm, 0.5f, 1.4f, 160.031f),
        new("ModernLantern1.Folktails", "ModernLantern1", "TreatedPlank 1", 53, 0.5f, 2, new(1, 1, 2), new(0.499f, 1.469f, 0.379f), Warm, 0.8f, 2.0f, 65.976f),
        new("ModernLantern2.Folktails", "ModernLantern2", "TreatedPlank 1", 54, 0.5f, 2, new(1, 1, 2), new(0.499f, 1.469f, 0.379f), Warm, 0.8f, 2.0f, 65.976f),
        new("PaperLantern.Folktails", "PaperLantern", "Log 2, Explosives 1", 55, 0.3f, 2, new(1, 3, 2), new(0.566f, 0.919f, 1.497f), Red, 0.3f, 1.4f, 179f),
    };

    private readonly string faction;

    public LanternsBatch(string faction)
    {
        this.faction = faction;
    }

    public static string IdFor(string faction) => "lanterns-" + faction.ToLowerInvariant();

    public override string Id => IdFor(faction);
    public override string Faction => faction;

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("lanterns.templates-loaded", Levels.Mechanical),
        new PlannedCase("lanterns.place-and-finish", Levels.PlayerWorkflow),
        new PlannedCase("lanterns.spot-lights", Levels.Mechanical),
        new PlannedCase("lanterns.lit-at-night", Levels.PlayerWorkflow),
        new PlannedCase("lanterns.lantern-need", Levels.PlayerWorkflow),
        new PlannedCase("lanterns.vanilla-shader-kept", Levels.Mechanical),
        new PlannedCase("lanterns.no-load-errors", Levels.Mechanical),
    };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        // ---- Each lantern's template, as this faction's game loaded it ------------------------------------------------------
        var c = ctx.Begin("lanterns.templates-loaded");
        var mapper = ctx.Get<TemplateNameMapper>();
        var loaded = new List<ExpectedLantern>();
        foreach (var lantern in Lanterns)
        {
            if (!c.Step(mapper.TryGetTemplate(lantern.Template, out var template), $"{lantern.Template} is a template in a {faction} game")) continue;
            loaded.Add(lantern);
            var building = template.GetSpec<BuildingSpec>();
            string cost = string.Join(", ", building.BuildingCost.Select(g => $"{g.Id} {g.Amount}"));
            var placeable = template.GetSpec<PlaceableBlockObjectSpec>();
            var size = template.GetSpec<BlockObjectSpec>().Size;
            int radius = CaseHelpers.SpecProperty(template, "RangedEffectBuildingSpec", "EffectRadius") is int r ? r : -1;
            var effects = (CaseHelpers.SpecProperty(template, "ContinuousEffectBuildingSpec", "Effects") as IEnumerable<ContinuousEffectSpec>
                           ?? Enumerable.Empty<ContinuousEffectSpec>()).Select(e => $"{e.NeedId} {CaseScope.Format(e.PointsPerHour)}").ToList();
            var labels = template.GetSpec<LabeledEntitySpec>();
            string effect = $"{NeedId} {CaseScope.Format(lantern.Rate)}";

            c.Observe(lantern.Template, $"{cost}; science {building.ScienceCost}; {building.SelectionSoundName}; " +
                                        $"{placeable.ToolGroupId} #{placeable.ToolOrder}; {size}; {string.Join(", ", effects)} within {radius}")
             .Expect(lantern.Template, $"{lantern.Cost}; science 30; Campfire; Lanterns #{lantern.ToolOrder}; {lantern.Size}; {effect} within {lantern.Radius}");
            c.Step(cost == lantern.Cost && building.ScienceCost == 30, $"{lantern.Template} costs {lantern.Cost} and 30 science");
            c.Step(building.SelectionSoundName == "Campfire" && building.FinishableWithBeaversOnSite,
                $"{lantern.Template} plays the campfire sound and can finish with beavers on site");
            c.Step(placeable.ToolGroupId == "Lanterns" && placeable.ToolOrder == lantern.ToolOrder,
                $"{lantern.Template} sits in the Lanterns group at order {lantern.ToolOrder}");
            c.Step(size == lantern.Size, $"{lantern.Template} is {lantern.Size.x}×{lantern.Size.y}×{lantern.Size.z}");
            c.Step(radius == lantern.Radius && effects.Count == 1 && effects[0] == effect,
                $"{lantern.Template} raises Lantern by {CaseScope.Format(lantern.Rate)} an hour within {lantern.Radius}");
            string loc = "minorunara.Lantern." + lantern.LocName;
            c.Step(labels.DisplayNameLocKey == loc + ".DisplayName" && labels.DescriptionLocKey == loc + ".Description"
                   && labels.FlavorDescriptionLocKey == loc + ".Flavor", $"{lantern.Template} keeps the original name, description and flavour keys");
            c.Step(CaseHelpers.HasSpecNamed(template, "NightTimeLightControllerSpec") && CaseHelpers.HasSpecNamed(template, "IlluminatorLightObjectsSpec"),
                $"{lantern.Template} has the night-time light controller and binds a light object to its illuminator");
        }
        // The paper lantern keeps the original pivot and the air under its string.
        if (mapper.TryGetTemplate("PaperLantern.Folktails", out var paper))
        {
            var pivot = paper.GetSpec<PlaceableBlockObjectSpec>().CustomPivot;
            c.Step(pivot.HasCustomPivot && pivot.Coordinates == new Vector3(0.5f, 0.5f, 0f), "the paper lantern rotates about the original pivot");
            var upper = paper.GetSpec<BlockObjectSpec>().Blocks.Skip(3).ToList();
            c.Step(upper.Count == 3 && upper.All(b => b.MatterBelow == MatterBelow.Air),
                "nothing can be built under the paper lantern's string");
        }
        c.Conclude();
        if (loaded.Count == 0) yield break;

        // ---- Place all six as the player would and let beavers build them together -------------------------------------------
        c = ctx.Begin("lanterns.place-and-finish");
        float baseline = CaseHelpers.MaxNeedPoints(ctx, NeedId);
        c.Observe("Lantern need before placing", baseline);
        var placed = loaded.ToDictionary(l => l, l => CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, l.Template));
        yield return Wait.Frames(2);
        foreach (var pair in placed)
            c.Step(pair.Value.GetComponent<ConstructionSite>() != null && !pair.Value.IsFinished, $"{pair.Key.Template} starts as a construction site");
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

        // ---- Each lantern's light is the original downward spot ----------------------------------------------------------------
        c = ctx.Begin("lanterns.spot-lights");
        var lights = finished.ToDictionary(p => p.Key, p => p.Value.GameObject.GetComponentsInChildren<Light>(true).ToList());
        foreach (var pair in finished)
        {
            var expected = pair.Key;
            var found = lights[expected];
            if (!c.Step(found.Count == 1, $"{expected.Template} has one light (observed {found.Count})")) continue;
            var light = found[0];
            Vector3 at = pair.Value.Transform.InverseTransformPoint(light.transform.position);
            Vector3 down = pair.Value.Transform.InverseTransformDirection(light.transform.forward);
            c.Observe(expected.Template, $"{light.type}, colour {Format(light.color)}, intensity {CaseScope.Format(light.intensity)}, " +
                                         $"range {CaseScope.Format(light.range)}, angle {CaseScope.Format(light.spotAngle)}, at {Format(at)}, facing {Format(down)}")
             .Expect(expected.Template, $"Spot, colour {Format(expected.LightColor)}, intensity {CaseScope.Format(expected.Intensity)}, " +
                                        $"range {CaseScope.Format(expected.Range)}, angle {CaseScope.Format(expected.SpotAngle)}, at {Format(expected.LightAt)}, facing (0, -1, 0)");
            c.Step(light.type == LightType.Spot, $"{expected.Template}'s light is a spot light");
            c.Step(Close(light.color, expected.LightColor), expected.LightColor == Red ? "the paper lantern's light is red" : $"{expected.Template}'s light is warm yellow");
            c.Step(Mathf.Abs(light.intensity - expected.Intensity) < 0.01f && Mathf.Abs(light.range - expected.Range) < 0.01f
                   && Mathf.Abs(light.spotAngle - expected.SpotAngle) < 0.01f, $"{expected.Template}'s light keeps the original intensity, range and angle");
            c.Step(Vector3.Distance(at, expected.LightAt) < 0.01f, $"{expected.Template}'s light sits where the original's did");
            c.Step(Vector3.Distance(down, Vector3.down) < 0.01f, $"{expected.Template}'s light points straight down");
            c.Step(light.shadows == LightShadows.None, $"{expected.Template}'s light casts no shadows");
        }
        c.Conclude();

        // ---- Lit at night, dark by day ----------------------------------------------------------------------------------------
        c = ctx.Begin("lanterns.lit-at-night");
        var cycle = ctx.Get<IDayNightCycle>();
        var renderers = finished.ToDictionary(p => p.Key, p => p.Value.GetComponent<MaterialLightingRenderers>());
        bool Glows(ExpectedLantern l) => renderers[l] != null && renderers[l].Renderers.Any(r => r.GetShaderUserValue() > 0);
        bool LightOn(ExpectedLantern l) => lights[l].Count > 0 && lights[l].All(x => x.enabled);
        bool AllLit() => finished.All(p => Glows(p.Key) && LightOn(p.Key));
        bool AllDark() => finished.All(p => !Glows(p.Key) && !LightOn(p.Key));
        c.Observe("night at finish", cycle.IsNighttime).Observe("lit at finish", string.Join(", ", finished.Where(p => LightOn(p.Key)).Select(p => p.Key.LocName)));
        if (cycle.IsNighttime)
        {
            // Finished during the night: let the day pass first, so both switches are seen.
            var day = Wait.Until(() => cycle.IsDaytime, 30f);
            yield return day;
            yield return Wait.Frames(3);
        }
        foreach (var pair in finished)
            c.Step(!LightOn(pair.Key) && !Glows(pair.Key), $"{pair.Key.Template} is dark by day");
        var on = Wait.Until(() => cycle.IsNighttime && AllLit(), 30f);
        yield return on;
        foreach (var pair in finished)
            c.Step(LightOn(pair.Key) && Glows(pair.Key), $"{pair.Key.Template} glows and turns its spot light on after nightfall");
        var dawn = Wait.Until(() => cycle.IsDaytime, 30f);
        yield return dawn;
        yield return Wait.Frames(3);
        c.Step(!dawn.TimedOut && AllDark(), "every lantern goes dark and turns its spot light off after dawn");
        c.Conclude();

        // ---- A beaver near a lantern gains the Lantern need ----------------------------------------------------------------
        c = ctx.Begin("lanterns.lantern-need");
        if (baseline > 0.01f) c.Note($"beavers already had Lantern {baseline:0.###} before placing; the check needs a rise above it");
        float threshold = Mathf.Max(baseline, 0f) + 0.01f;
        NeedManager raised = null;
        var need = Wait.Until(() =>
        {
            raised = CaseHelpers.NeedHolders(ctx, NeedId).FirstOrDefault(n => n.GetNeedPoints(NeedId) > threshold);
            return raised != null;
        }, 48f);
        yield return need;
        c.Step(!need.TimedOut, "a beaver near the lanterns gains the Lantern need within two days");
        if (raised != null)
        {
            var nearest = finished.OrderBy(p => Vector3.Distance(p.Value.Transform.position, raised.Transform.position)).First();
            c.Observe("need points", raised.GetNeedPoints(NeedId));
            c.Evidence($"{raised.Name} gained Lantern {raised.GetNeedPoints(NeedId):0.###}, " +
                       $"{Vector3.Distance(nearest.Value.Transform.position, raised.Transform.position):0.#} m from {nearest.Key.Template} (radius {nearest.Key.Radius})");
        }
        c.Conclude();

        // ---- The bundle's copy of the environment shader doesn't replace the game's on vanilla buildings ---------------------
        c = ctx.Begin("lanterns.vanilla-shader-kept");
        CheckVanillaShader(ctx, c);
        c.Conclude();

        // ---- Errors logged anywhere in this run, from game load on ------------------------------------------------------------
        c = ctx.Begin("lanterns.no-load-errors");
        CaseHelpers.CheckNoLoadErrors(c);
        c.Conclude();
    }

    // The bundle ships its own compiled `Shader Graphs/EnvironmentURP`, and VertexColorPrefabOptimizer rebuilds materials
    // with Shader.Find(name). If Find returned the bundle's copy, vanilla buildings would render with it too.
    private static void CheckVanillaShader(BatchContext ctx, CaseScope c)
    {
        var bundle = AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(b => b.name.StartsWith("toriilanterns_", System.StringComparison.OrdinalIgnoreCase));
        if (!c.Step(bundle != null, "the game loaded the ToriiLanterns asset bundle")) return;
        c.Observe("bundle", bundle.name);
        string paperPath = bundle.GetAllAssetNames().FirstOrDefault(n => n.EndsWith("custommaterial/paperlantern.mat"));
        var bundleMaterial = paperPath == null ? null : bundle.LoadAsset<Material>(paperPath);
        if (!c.Step(bundleMaterial != null, "the bundle holds the PaperLantern material")) return;
        Shader bundleShader = bundleMaterial.shader;

        var copies = Resources.FindObjectsOfTypeAll<Shader>().Where(s => s.name == EnvironmentShader).ToList();
        var found = Shader.Find(EnvironmentShader);
        c.Observe("bundle shader", $"{bundleShader.name} #{bundleShader.GetEntityId()}, supported {bundleShader.isSupported}")
         .Observe("copies loaded", string.Join(", ", copies.Select(s => $"#{s.GetEntityId()}")))
         .Observe("Shader.Find", found == null ? "null" : $"#{found.GetEntityId()} ({(found == bundleShader ? "bundle" : "game")})");
        var gameCopies = copies.Where(s => s != bundleShader).ToList();
        c.Step(gameCopies.Count >= 1, "the game's own environment shader is loaded beside the bundle's");

        // Vanilla materials on the district centre, a building with no mod content.
        var center = ctx.Get<DistrictCenterRegistry>().FinishedDistrictCenters.FirstOrDefault();
        var vanilla = center == null ? new List<Material>() : center.GameObject.GetComponentsInChildren<MeshRenderer>(true)
            .SelectMany(r => r.sharedMaterials).Where(m => m != null && m.shader != null && m.shader.name == EnvironmentShader).Distinct().ToList();
        if (!c.Step(vanilla.Count > 0, "the district centre has materials on the environment shader")) return;
        var onBundle = vanilla.Where(m => m.shader == bundleShader).ToList();
        c.Observe("district centre materials", $"{vanilla.Count} on #{string.Join(", #", vanilla.Select(m => m.shader.GetEntityId()).Distinct())}");
        foreach (var m in onBundle) c.Evidence($"{m.name} uses the bundle's shader");
        c.Step(onBundle.Count == 0, "vanilla building materials keep the game's environment shader, not the bundle's");
    }

    private static bool Close(Color a, Color b) =>
        Mathf.Abs(a.r - b.r) < 0.01f && Mathf.Abs(a.g - b.g) < 0.01f && Mathf.Abs(a.b - b.b) < 0.01f;

    private static string Format(Color c) => $"({c.r:0.###}, {c.g:0.###}, {c.b:0.###})";
    private static string Format(Vector3 v) => $"({v.x:0.###}, {v.y:0.###}, {v.z:0.###})";
}
