using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.EntitySystem;
using Timberborn.NeedSystem;
using Timberborn.TemplateSystem;
using TimberbornDevTests;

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
}
