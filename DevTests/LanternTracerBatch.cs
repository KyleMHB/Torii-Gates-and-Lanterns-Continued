using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.BlueprintSystem;
using Timberborn.Buildings;
using Timberborn.ConstructionSites;
using Timberborn.EntitySystem;
using Timberborn.Goods;
using Timberborn.Illumination;
using Timberborn.NeedSystem;
using Timberborn.BaseComponentSystem;
using Timberborn.NeedSpecs;
using Timberborn.Rendering;
using Timberborn.ScienceSystem;
using Timberborn.TemplateSystem;
using Timberborn.TimeSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 02 tracer: Modern Lantern 1 in one faction's new game. Expected values come from
// docs/research/original-mod-inventory.md (the original 0.7 prefab), not from the blueprint under test.
public class LanternTracerBatch : Batch
{
    private const string Template = "ModernLantern1.Folktails";
    private const string NeedId = "Lantern";
    private const string ConstructionGood = "TreatedPlank";

    private static readonly string[] LoadErrorTerms = { "material", "template", "timbermesh", "localization", "ToriiLanterns", "minorunara" };

    private readonly string faction;

    public LanternTracerBatch(string faction)
    {
        this.faction = faction;
    }

    public static string IdFor(string faction) => "lantern-tracer-" + faction.ToLowerInvariant();

    public override string Id => IdFor(faction);
    public override string Faction => faction;

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("tracer.template-loaded", Levels.Mechanical),
        new PlannedCase("tracer.places-and-finishes", Levels.PlayerWorkflow),
        new PlannedCase("tracer.lights-at-night", Levels.PlayerWorkflow),
        new PlannedCase("tracer.lantern-need", Levels.PlayerWorkflow),
        new PlannedCase("tracer.no-load-errors", Levels.Mechanical),
    };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        // ---- The template, its values and its tool group, as this faction's game loaded them -------------------------------
        var c = ctx.Begin("tracer.template-loaded");
        bool loaded = ctx.Get<TemplateNameMapper>().TryGetTemplate(Template, out var template);
        c.Step(loaded, $"{Template} is a template in a {faction} game");
        if (loaded)
        {
            var building = template.GetSpec<BuildingSpec>();
            var cost = building.BuildingCost.Select(g => $"{g.Id} {g.Amount}").ToList();
            c.Observe("cost", string.Join(", ", cost)).Expect("cost", "TreatedPlank 1");
            c.Step(cost.Count == 1 && cost[0] == "TreatedPlank 1", "it costs one treated plank");
            c.Observe("science", building.ScienceCost).Expect("science", 30);
            c.Step(building.ScienceCost == 30, "it costs 30 science");
            c.Step(building.SelectionSoundName == "Campfire", "selecting it plays the campfire sound");

            var placeable = template.GetSpec<PlaceableBlockObjectSpec>();
            c.Observe("tool", $"{placeable.ToolGroupId} #{placeable.ToolOrder}").Expect("tool", "Lanterns #53");
            c.Step(placeable.ToolGroupId == "Lanterns" && placeable.ToolOrder == 53, "it sits in the Lanterns tool group at order 53");

            var size = template.GetSpec<BlockObjectSpec>().Size;
            c.Step(size == new Vector3Int(1, 1, 2), $"it is one tile wide and two tall (observed {size})");

            // Both effect specs are internal; read their public properties by name.
            int radius = SpecProperty(template, "RangedEffectBuildingSpec", "EffectRadius") is int r ? r : -1;
            var effects = (SpecProperty(template, "ContinuousEffectBuildingSpec", "Effects") as IEnumerable<ContinuousEffectSpec> ?? Enumerable.Empty<ContinuousEffectSpec>())
                .Select(e => $"{e.NeedId} {CaseScope.Format(e.PointsPerHour)}").ToList();
            c.Observe("need effect", $"{string.Join(", ", effects)} within {radius}").Expect("need effect", "Lantern 0.5 within 2");
            c.Step(radius == 2 && effects.Count == 1 && effects[0] == "Lantern 0.5", "it raises the Lantern need by 0.5 an hour within 2 tiles");

            // Both vanilla specs are internal, so they are found by type name.
            c.Step(HasSpecNamed(template, "NightTimeLightControllerSpec"), "it carries the vanilla night-time light controller");
            c.Step(HasSpecNamed(template, "CustomizableIlluminatorSpec"), "it carries the vanilla customisable illuminator");
        }
        var group = ctx.Get<ISpecService>().GetSpecs<BlockObjectToolGroupSpec>().FirstOrDefault(g => g.Id == "Lanterns");
        c.Step(group != null, "the bottom bar has a top-level Lanterns group");
        if (group != null)
        {
            c.Observe("group", $"order {group.Order}, {group.NameLocKey}");
            c.Step(group.Order == 300 && group.NameLocKey == "minorunara.Lantern.LanternCategory.DisplayName", "the group keeps the original order 300 and name key");
        }
        c.Conclude();
        if (!loaded) yield break;

        // ---- Place it as the player would and let beavers build it --------------------------------------------------------
        c = ctx.Begin("tracer.places-and-finishes");
        // Lantern need before the lantern exists, so the need case can tell a rise from a seeded value.
        float baseline = LanternPoints(ctx).DefaultIfEmpty(0f).Max();
        c.Observe("Lantern need before placing", baseline);
        var unlocking = ctx.Get<BuildingUnlockingService>();
        var buildingSpec = template.GetSpec<BuildingSpec>();
        if (!unlocking.Unlocked(buildingSpec))
        {
            unlocking.UnlockIgnoringCost(buildingSpec);
            c.Setup("Developer unlocked " + Template + " without spending science");
        }
        var lantern = Kit.Place(ctx, Template);
        yield return Wait.Frames(2);
        var site = lantern.GetComponent<ConstructionSite>();
        c.Step(site != null && !lantern.IsFinished, "the lantern starts as a construction site");
        if (site != null)
        {
            // A new game has no treated planks; deliver the one the site needs so beavers can build it.
            site.Inventory.GiveExistingIgnoringCapacityReservation(new GoodAmount(ConstructionGood, 1));
            c.Setup($"Developer put 1 {ConstructionGood} into the construction site");
        }
        var built = Wait.Until(() => lantern.IsFinished, 48f);
        yield return built;
        c.Step(!built.TimedOut, "beavers finish the lantern within two days");
        c.Observe("finished", lantern.IsFinished);
        c.Conclude();
        if (!lantern.IsFinished) yield break;

        // ---- Lit at night, dark by day -------------------------------------------------------------------------------------
        c = ctx.Begin("tracer.lights-at-night");
        var cycle = ctx.Get<IDayNightCycle>();
        var renderers = lantern.GetComponent<MaterialLightingRenderers>();
        c.Step(renderers != null && renderers.Renderers.Count > 0, "the lantern has renderers the illuminator drives");
        c.Step(lantern.GetComponent<CustomizableIlluminator>() != null, "the lantern offers the vanilla light colour option");
        bool Lit() => renderers != null && renderers.Renderers.Any(r => r.GetShaderUserValue() > 0);
        c.Observe("lit at finish", Lit()).Observe("night at finish", cycle.IsNighttime);
        var on = Wait.Until(() => cycle.IsNighttime && Lit(), 30f);
        yield return on;
        c.Step(!on.TimedOut, "the lantern lights up after nightfall");
        var dawn = Wait.Until(() => cycle.IsDaytime, 30f);
        yield return dawn;
        yield return Wait.Frames(3);
        c.Observe("lit after dawn", Lit());
        c.Step(!dawn.TimedOut && !Lit(), "the lantern goes dark after dawn");
        c.Conclude();

        // ---- A beaver near it gains the Lantern need --------------------------------------------------------------------
        c = ctx.Begin("tracer.lantern-need");
        var registry = ctx.Get<EntityRegistry>();
        Vector3 lanternAt = lantern.Transform.position;
        NeedManager raised = null;
        // Nothing else on a new map supplies Lantern, so a value above the pre-placement maximum came from this lantern.
        c.Observe("Lantern need before placing", baseline);
        if (baseline > 0.01f) c.Note($"beavers already had Lantern {baseline:0.###} before placing; the check needs a rise above it");
        float threshold = Mathf.Max(baseline, 0f) + 0.01f;
        var need = Wait.Until(() =>
        {
            raised = registry.Entities.Select(e => e.GetComponent<NeedManager>())
                .FirstOrDefault(n => n != null && n.HasNeed(NeedId) && n.GetNeedPoints(NeedId) > threshold);
            return raised != null;
        }, 48f);
        yield return need;
        c.Step(!need.TimedOut, "a beaver near the lantern gains the Lantern need within two days");
        if (raised != null)
        {
            c.Observe("need points", raised.GetNeedPoints(NeedId));
            c.Evidence($"{raised.Name} gained Lantern {raised.GetNeedPoints(NeedId):0.###}, " +
                       $"{Vector3.Distance(raised.Transform.position, lanternAt):0.#} m from the lantern");
        }
        c.Conclude();

        // ---- Errors logged anywhere in this run, from game load on ------------------------------------------------------
        c = ctx.Begin("tracer.no-load-errors");
        var related = CaseErrors.Since(0)
            .Where(l => LoadErrorTerms.Any(t => l.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
        c.Observe("errors logged in the run", CaseErrors.CountSince(0));
        foreach (var line in related) c.Evidence(line);
        // The harness keeps only the first five distinct lines, so more than that leaves some unread.
        bool allRead = !CaseErrors.Since(0).Any(l => l.Contains("more distinct"));
        c.Step(allRead, "every distinct error logged in the run could be inspected (five or fewer)");
        c.Step(related.Count == 0,"no material, template, timbermesh, localisation or mod error was logged");
        c.Conclude();
    }

    private static bool HasSpecNamed(TemplateSpec template, string specName) =>
        template.Blueprint.Specs.Any(s => s.GetType().Name == specName);

    private static IEnumerable<float> LanternPoints(BatchContext ctx) =>
        ctx.Get<EntityRegistry>().Entities.Select(e => e.GetComponent<NeedManager>())
            .Where(n => n != null && n.HasNeed(NeedId)).Select(n => n.GetNeedPoints(NeedId));

    private static object SpecProperty(TemplateSpec template, string specName, string property)
    {
        var spec = template.Blueprint.Specs.FirstOrDefault(s => s.GetType().Name == specName);
        return spec?.GetType().GetProperty(property)?.GetValue(spec);
    }
}
