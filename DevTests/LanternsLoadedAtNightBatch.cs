using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timberborn.EntitySystem;
using Timberborn.Rendering;
using Timberborn.TemplateSystem;
using Timberborn.TimeSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 08: loads the night-time save the newest lanterns batch of this faction wrote, and checks that every lantern is lit
// on load. Run the lanterns batch first; with no such save the batch starts a new game and reports its case as unavailable.
// It is left out of RunAll, since it depends on another run.
public class LanternsLoadedAtNightBatch : Batch
{
    public const string SaveName = "lanterns-at-night";

    private readonly string faction;

    public LanternsLoadedAtNightBatch(string faction)
    {
        this.faction = faction;
    }

    public override string Id => "lanterns-loaded-at-night-" + faction.ToLowerInvariant();
    public override string Faction => faction;

    // Runs share one parent folder, named <stamp>-<batch>, so the newest lanterns run sorts last.
    public override string Fixture
    {
        get
        {
            string runs = Path.GetDirectoryName(Runner.Request?.RunDir ?? "");
            if (string.IsNullOrEmpty(runs) || !Directory.Exists(runs)) return null;
            return Directory.GetDirectories(runs, "*-" + LanternsBatch.IdFor(faction))
                .OrderByDescending(d => Path.GetFileName(d))
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .SelectMany(d => Directory.GetFiles(d, SaveName + ".timber", SearchOption.AllDirectories))
                .FirstOrDefault();
        }
    }

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("lanterns.lit-on-load", Levels.PlayerWorkflow),
        new PlannedCase("lanterns.loaded-without-errors", Levels.Mechanical),
    };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        // Time has not run since the load, so nothing here has had a frame to fade.
        var c = ctx.Begin("lanterns.lit-on-load");
        var cycle = ctx.Get<IDayNightCycle>();
        var expected = LanternsBatch.Lanterns;
        var found = ctx.Get<EntityRegistry>().Entities
            .Select(e => (Entity: e, Template: e.GetComponent<TemplateSpec>()))
            .Select(e => (e.Entity, Lantern: expected.FirstOrDefault(l => e.Template != null && e.Template.IsNamed(l.Template))))
            .Where(e => e.Lantern != null).ToList();
        if (found.Count == 0)
        {
            c.EnvironmentUnavailable($"no lanterns in the game: run {LanternsBatch.IdFor(faction)} first, which saves {SaveName} at night");
            yield break;
        }
        c.Observe("night on load", cycle.IsNighttime).Observe("lanterns loaded", found.Count);
        c.Step(cycle.IsNighttime, "the save loads at night");
        foreach (var (entity, lantern) in found)
        {
            var light = entity.GameObject.GetComponentsInChildren<Light>(true).FirstOrDefault();
            var renderers = entity.GetComponent<MaterialLightingRenderers>();
            c.Observe($"{lantern.LocName} light", light == null ? "none" : $"{light.enabled}, intensity {CaseScope.Format(light.intensity)}");
            c.Step(light != null && light.enabled && Mathf.Abs(light.intensity - lantern.Intensity) < 0.01f,
                $"{lantern.Template}'s spot light is on at full intensity on load");
            c.Step(renderers != null && renderers.Renderers.Any(r => r.GetShaderUserValue() > 0), $"{lantern.Template} glows on load");
        }
        c.Conclude();

        c = ctx.Begin("lanterns.loaded-without-errors");
        CaseHelpers.CheckNoLoadErrors(c);
        c.Conclude();
    }
}
