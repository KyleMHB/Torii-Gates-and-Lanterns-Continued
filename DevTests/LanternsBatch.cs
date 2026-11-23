using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.ConstructionSites;
using Timberborn.EntitySystem;
using Timberborn.GameDistricts;
using Timberborn.Illumination;
using Timberborn.MapStateSystem;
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
    internal sealed record ExpectedLantern(string Template, string LocName, string Cost, int ToolOrder, float Rate, int Radius,
        Vector3Int Size, Vector3 LightAt, Color LightColor, float Intensity, float Range, float SpotAngle);

    internal static readonly ExpectedLantern[] Lanterns =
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
        new PlannedCase("lanterns.nightfall-wave", Levels.PlayerWorkflow),
        new PlannedCase("lanterns.dawn-fade", Levels.PlayerWorkflow),
        new PlannedCase("lanterns.dawn-interrupts-fade-in", Levels.Mechanical),
        new PlannedCase("lanterns.finished-at-night", Levels.PlayerWorkflow),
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
            // Ticket 08: the nightfall wave replaces the vanilla controller, which would light every lantern at once.
            c.Step(CaseHelpers.HasSpecNamed(template, "ToriiNightfallWaveSpec") && !CaseHelpers.HasSpecNamed(template, "NightTimeLightControllerSpec")
                   && CaseHelpers.HasSpecNamed(template, "CustomizableIlluminatorSpec") && CaseHelpers.HasSpecNamed(template, "IlluminatorLightObjectsSpec"),
                $"{lantern.Template} lights with the nightfall wave, not the vanilla controller, and binds a light object to its illuminator");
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
            // Finished during the night: let the day pass first, so both switches are seen. Lanterns go out within 6 s of dawn.
            var day = Wait.Until(() => cycle.IsDaytime && AllDark(), 30f);
            yield return day;
        }
        foreach (var pair in finished)
            c.Step(!LightOn(pair.Key) && !Glows(pair.Key), $"{pair.Key.Template} is dark by day");
        var on = Wait.Until(() => cycle.IsNighttime && AllLit(), 30f);
        yield return on;
        foreach (var pair in finished)
            c.Step(LightOn(pair.Key) && Glows(pair.Key), $"{pair.Key.Template} glows and turns its spot light on after nightfall");
        // Each lantern goes out at a random moment in the first 5 s of day, then fades for 1 s.
        var dawn = Wait.Until(() => cycle.IsDaytime && AllDark(), 30f);
        yield return dawn;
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

        // ---- Ticket 08: the wave, the dawn fade and a lantern finished at night, watched frame by frame at speed 1 -----------
        // Case code runs with time stopped, so every reading is taken inside a wait's condition, once a frame. The component
        // times itself in scaled seconds, so the readings use Time.time; at speed 1 a 1 s fade spans dozens of frames.
        float batchSpeed = ctx.Speed;
        Kit.Speed(ctx, 1f);
        var single = finished.Where(p => lights[p.Key].Count == 1).Select(p => p.Key).ToList();
        var blocks = finished.ToDictionary(p => p.Key, p => p.Value);
        // A lantern's spot light as a share of the original's intensity, 0 while the light is off.
        float Ratio(ExpectedLantern l) => lights[l][0].enabled ? lights[l][0].intensity / l.Intensity : 0f;
        bool AllFull() => single.All(l => Mathf.Abs(Ratio(l) - 1f) < 0.01f && Glows(l));
        float Hours(float seconds) => cycle.SecondsToHours(seconds);
        if (!cycle.IsDaytime) Kit.SkipTo(ctx, TimeOfDay.Daytime);
        var settled = Wait.Until(AllDark, Hours(10f));
        yield return settled;

        c = ctx.Begin("lanterns.nightfall-wave");
        var mapSize = ctx.Get<MapSize>().TerrainSize2D;
        var onset = new Dictionary<ExpectedLantern, float>();
        var midFadeIn = new HashSet<ExpectedLantern>();
        c.Step(!settled.TimedOut, "every lantern is dark by day before nightfall");
        Kit.SkipTo(ctx, TimeOfDay.Nighttime);
        float nightfall = Time.time;
        var wave = Wait.Until(() =>
        {
            foreach (var l in single)
            {
                if (lights[l][0].enabled && !onset.ContainsKey(l)) onset[l] = Time.time - nightfall;
                float r = Ratio(l);
                if (r > 0.05f && r < 0.95f) midFadeIn.Add(l);
            }
            return AllFull();
        }, Hours(NightfallWaveTiming.MaxWaveDelaySeconds + 10f));
        yield return wave;
        c.Observe("map size", mapSize.ToString());
        c.Step(!wave.TimedOut, "every lantern is lit at full strength within 40 s of nightfall");
        // The expected onset is the timing function that wave.delay-from-map-size checked against hand-worked values; this
        // case checks that each lantern waits its own delay.
        var expectedDelay = single.ToDictionary(l => l, l =>
            NightfallWaveTiming.NightfallDelay(new Vector2Int(blocks[l].Coordinates.x, blocks[l].Coordinates.y), mapSize));
        foreach (var l in single)
        {
            bool seen = onset.TryGetValue(l, out float litAt);
            c.Observe($"{l.LocName} onset", seen ? $"{litAt:0.00} s at {blocks[l].Coordinates}" : "never")
             .Expect($"{l.LocName} onset", $"{expectedDelay[l]:0.00} s");
            c.Step(seen && Mathf.Abs(litAt - expectedDelay[l]) < 0.25f, $"{l.Template} starts to light {expectedDelay[l]:0.00} s after nightfall, its place in the wave");
            c.Step(midFadeIn.Contains(l), $"{l.Template}'s spot light passes through part strength as it fades in");
        }
        var byDistance = single.OrderBy(l => expectedDelay[l]).ToList();
        bool ordered = true;
        for (int i = 1; i < byDistance.Count; i++)
        {
            var nearer = byDistance[i - 1];
            var farther = byDistance[i];
            if (expectedDelay[farther] - expectedDelay[nearer] > 0.25f && onset.ContainsKey(nearer) && onset.ContainsKey(farther))
                ordered &= onset[nearer] < onset[farther];
        }
        c.Step(ordered, "lanterns nearer the far corner of the map light first");
        float spread = onset.Count > 0 ? onset.Values.Max() - onset.Values.Min() : 0f;
        c.Observe("onset spread", spread);
        c.Step(spread > 0.5f, $"the lanterns light one after another, not at once (first to last {spread:0.00} s)");
        c.Conclude();

        c = ctx.Begin("lanterns.dawn-fade");
        var fadeOutStart = new Dictionary<ExpectedLantern, float>();
        var off = new Dictionary<ExpectedLantern, float>();
        var midFadeOut = new HashSet<ExpectedLantern>();
        Kit.SkipTo(ctx, TimeOfDay.Daytime);
        float dawnAt = Time.time;
        var fade = Wait.Until(() =>
        {
            foreach (var l in single)
            {
                float t = Time.time - dawnAt, r = Ratio(l);
                if (r < 0.99f && !fadeOutStart.ContainsKey(l)) fadeOutStart[l] = t;
                if (r > 0.05f && r < 0.95f) midFadeOut.Add(l);
                if (!lights[l][0].enabled && !off.ContainsKey(l)) off[l] = t;
            }
            return AllDark();
        }, Hours(NightfallWaveTiming.DawnWindowSeconds + 10f));
        yield return fade;
        c.Step(!fade.TimedOut, "every lantern is dark within 15 s of dawn");
        foreach (var l in single)
        {
            bool started = fadeOutStart.TryGetValue(l, out float startAt);
            bool ended = off.TryGetValue(l, out float endAt);
            c.Observe($"{l.LocName} fade-out", started && ended ? $"{startAt:0.00} s to {endAt:0.00} s" : "not seen");
            c.Step(started && startAt <= NightfallWaveTiming.DawnWindowSeconds + 0.1f, $"{l.Template} starts to go out within the first 5 s of day");
            c.Step(started && ended && endAt - startAt > 0.8f && endAt - startAt < 1.3f, $"{l.Template} fades out over about a second");
            c.Step(midFadeOut.Contains(l), $"{l.Template}'s spot light passes through part strength as it fades out");
        }
        float outSpread = fadeOutStart.Count > 0 ? fadeOutStart.Values.Max() - fadeOutStart.Values.Min() : 0f;
        c.Observe("fade-out start spread", outSpread);
        c.Step(outSpread > 0.3f, $"the lanterns go out unevenly, not at once (first to last {outSpread:0.00} s)");
        c.Conclude();

        // Dawn while the wave is still running: a lantern caught part-way through its fade-in fades out from there.
        c = ctx.Begin("lanterns.dawn-interrupts-fade-in");
        Kit.SkipTo(ctx, TimeOfDay.Nighttime);
        ExpectedLantern caught = null;
        float reached = 0f;
        var midway = Wait.Until(() =>
        {
            caught = single.FirstOrDefault(l => Ratio(l) > 0.2f && Ratio(l) < 0.8f);
            if (caught != null) reached = Ratio(caught);
            return caught != null;
        }, Hours(NightfallWaveTiming.MaxWaveDelaySeconds + 10f));
        yield return midway;
        if (c.Step(caught != null, "a lantern is caught part-way through its fade-in"))
        {
            var waiting = single.Where(l => !lights[l][0].enabled).ToList();
            c.Observe("caught", $"{caught.LocName} at {reached:0.###}").Observe("still waiting", string.Join(", ", waiting.Select(l => l.LocName)));
            Kit.SkipTo(ctx, TimeOfDay.Daytime);
            float first = -1f, highest = 0f;
            bool waitingLit = false;
            var down = Wait.Until(() =>
            {
                float r = Ratio(caught);
                if (first < 0f) first = r;
                highest = Mathf.Max(highest, r);
                waitingLit |= waiting.Any(l => lights[l][0].enabled);
                return AllDark();
            }, Hours(NightfallWaveTiming.DawnWindowSeconds + 10f));
            yield return down;
            c.Observe("first strength after dawn", first).Observe("highest strength after dawn", highest);
            c.Step(Mathf.Abs(first - reached) < 0.02f, $"after dawn {caught.Template} holds the strength it had reached ({reached:0.###})");
            c.Step(highest <= reached + 0.01f, $"{caught.Template} fades out from there and never brightens to full");
            c.Step(!waitingLit, "lanterns still waiting their turn in the wave stay dark");
            c.Step(!down.TimedOut, "every lantern is dark within 15 s of dawn");
        }
        c.Conclude();

        // A lantern finished at night lights at once, at full strength, without waiting for a wave.
        c = ctx.Begin("lanterns.finished-at-night");
        var late = Lanterns[0];
        var extra = CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, late.Template);
        Kit.SkipTo(ctx, TimeOfDay.Nighttime);
        var night = Wait.Until(AllFull, Hours(NightfallWaveTiming.MaxWaveDelaySeconds + 10f));
        yield return night;
        c.Step(!night.TimedOut, "the other lanterns are lit at full strength");
        var extraSite = extra.GetComponent<ConstructionSite>();
        if (extraSite != null)
        {
            extraSite.FinishNow();
            c.Setup($"Developer completed the build time of {late.Template} with the construction site's FinishNow; the game finishes it on its next tick");
        }
        var done = Wait.Until(() => extra.IsFinished, Hours(10f));
        yield return done;
        // Time is stopped again, on the frame the lantern finished.
        var extraLight = extra.GameObject.GetComponentsInChildren<Light>(true).FirstOrDefault();
        var extraRenderers = extra.GetComponent<MaterialLightingRenderers>();
        c.Observe("finished at night", extra.IsFinished && cycle.IsNighttime)
         .Observe("light on finishing", extraLight == null ? "none" : $"{extraLight.enabled}, intensity {CaseScope.Format(extraLight.intensity)}");
        c.Step(extra.IsFinished && cycle.IsNighttime, $"{late.Template} finishes during the night");
        c.Step(extraLight != null && extraLight.enabled && Mathf.Abs(extraLight.intensity - late.Intensity) < 0.01f,
            $"{late.Template}'s spot light is on at full intensity as soon as it finishes");
        c.Step(extraRenderers != null && extraRenderers.Renderers.Any(r => r.GetShaderUserValue() > 0), $"{late.Template} glows as soon as it finishes");
        c.Conclude();

        // A save at night, for LanternsLoadedAtNightBatch to load.
        if (cycle.IsNighttime) yield return Kit.SaveFixture(ctx, LanternsLoadedAtNightBatch.SaveName);
        Kit.Speed(ctx, batchSpeed);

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
