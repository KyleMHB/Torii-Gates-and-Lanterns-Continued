using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.ConstructionSites;
using Timberborn.Coordinates;
using Timberborn.EntitySystem;
using Timberborn.GameDistricts;
using Timberborn.Goods;
using Timberborn.NeedSystem;
using Timberborn.ScienceSystem;
using Timberborn.TemplateSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Readings shared by the batches. Many vanilla specs are internal, so they are found by type name and read by property name.
internal static class CaseHelpers
{
    private static readonly string[] LoadErrorTerms = { "material", "template", "timbermesh", "localization", "ToriiLanterns", "minorunara" };

    public static bool HasSpecNamed(TemplateSpec template, string specName) =>
        template.Blueprint.Specs.Any(s => s.GetType().Name == specName);

    public static object SpecProperty(TemplateSpec template, string specName, string property)
    {
        var spec = template.Blueprint.Specs.FirstOrDefault(s => s.GetType().Name == specName);
        return spec?.GetType().GetProperty(property)?.GetValue(spec);
    }

    public static IEnumerable<NeedManager> NeedHolders(BatchContext ctx, string needId) =>
        ctx.Get<EntityRegistry>().Entities.Select(e => e.GetComponent<NeedManager>()).Where(n => n != null && n.HasNeed(needId));

    public static float MaxNeedPoints(BatchContext ctx, string needId) =>
        NeedHolders(ctx, needId).Select(n => n.GetNeedPoints(needId)).DefaultIfEmpty(0f).Max();

    // A building's cost as "Good amount" pairs in spec order, for example "Log 4, Plank 2".
    public static string FormatCost(BuildingSpec building) =>
        string.Join(", ", building.BuildingCost.Select(g => $"{g.Id} {g.Amount}"));

    // Fails the case when the run logged a material, template, timbermesh, localisation or mod error from game load on.
    public static void CheckNoLoadErrors(CaseScope c)
    {
        var related = CaseErrors.Since(0)
            .Where(l => LoadErrorTerms.Any(t => l.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
        c.Observe("errors logged in the run", CaseErrors.CountSince(0));
        foreach (var line in related) c.Evidence(line);
        // The harness keeps only the first five distinct lines, so more than that leaves some unread.
        bool allRead = !CaseErrors.Since(0).Any(l => l.Contains("more distinct"));
        c.Step(allRead, "every distinct error logged in the run could be inspected (five or fewer)");
        c.Step(related.Count == 0, "no material, template, timbermesh, localisation or mod error was logged");
    }

    // Unlocks the building if it is locked, places it near the district centre and puts its full cost into the
    // construction site, so a case measures building rather than the new game's economy. The site's inventory exists as
    // soon as the entity does (the game's own FinishNow fills it before the entity initialises), so this needs no wait.
    public static BlockObject PlaceUnlockedAndSupplied(BatchContext ctx, CaseScope c, string templateName, Orientation orientation = Orientation.Cw0,
                                                       int maxRing = 12)
    {
        var buildingSpec = ctx.Get<TemplateNameMapper>().GetTemplate(templateName).GetSpec<BuildingSpec>();
        var unlocking = ctx.Get<BuildingUnlockingService>();
        if (!unlocking.Unlocked(buildingSpec))
        {
            unlocking.UnlockIgnoringCost(buildingSpec);
            c.Setup("Developer unlocked " + templateName + " without spending science");
        }
        var building = orientation == Orientation.Cw0 ? Kit.Place(ctx, templateName, maxRing) : PlaceRotated(ctx, templateName, orientation, maxRing);
        var site = building.GetComponent<ConstructionSite>();
        if (site != null)
        {
            foreach (var good in buildingSpec.BuildingCost)
                site.Inventory.GiveExistingIgnoringCapacityReservation(new GoodAmount(good.Id, good.Amount));
            c.Setup($"Developer put the full cost of {templateName} at {building.Coordinates} into its construction site");
        }
        return building;
    }

    // Kit.Place always places at Cw0. The same search and placer, at the given orientation.
    private static BlockObject PlaceRotated(BatchContext ctx, string templateName, Orientation orientation, int maxRing)
    {
        var template = ctx.Get<TemplateNameMapper>().GetTemplate(templateName);
        var blockSpec = template.GetSpec<BlockObjectSpec>();
        var center = ctx.Get<DistrictCenterRegistry>().FinishedDistrictCenters.FirstOrDefault()
            ?? throw new SetupException("no finished district centre to place " + templateName + " near");
        Vector3Int origin = center.CenterCoordinates;
        var previewPlacer = ctx.Get<PreviewPlacerFactory>().Create(template.GetSpec<PlaceableBlockObjectSpec>());
        try
        {
            for (int ring = 2; ring <= maxRing; ring++)
            for (int dx = -ring; dx <= ring; dx++)
            for (int dy = -ring; dy <= ring; dy++)
            {
                if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != ring) continue;
                foreach (int dz in new[] { 0, 1, -1, 2, -2 })
                {
                    var candidate = new Placement(origin + new Vector3Int(dx, dy, dz), orientation, FlipMode.Unflipped);
                    var buildable = previewPlacer.GetBuildableCoordinates(new[] { candidate }).ToList();
                    if (buildable.Count == 0) continue;
                    var at = buildable[0];
                    ctx.Get<BlockObjectPlacerService>().GetMatchingPlacer(blockSpec).Place(new EntitySetup.Builder(blockSpec.Blueprint), at);
                    var placed = ctx.Get<EntityRegistry>().Entities.Select(e => e.GetComponent<BlockObject>())
                        .FirstOrDefault(b => b != null && b.Coordinates == at.Coordinates && b.GetComponent<TemplateSpec>()?.IsNamed(templateName) == true)
                        ?? throw new SetupException($"{templateName} was placed at {at.Coordinates} but no such building is there");
                    ctx.Setup($"Developer placed {templateName} at {at.Coordinates} turned {orientation}, {ring} cells from the district centre");
                    return placed;
                }
            }
        }
        finally
        {
            previewPlacer.HideAllPreviews();
        }
        throw new SetupException($"no buildable spot for {templateName} turned {orientation} near the district centre at {origin}");
    }
}
