using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.Common;
using Timberborn.ConstructionSites;
using Timberborn.Coordinates;
using Timberborn.EntitySystem;
using Timberborn.GameDistricts;
using Timberborn.Goods;
using Timberborn.ScienceSystem;
using Timberborn.TemplateSystem;
using Timberborn.WindSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 07: in one faction's new game, the Treated gate's three paper strips and the paper lantern's four hanging lanterns
// sway with the wind, each building at two rotations, and the Mod Settings toggle stops and resumes it. Expected spec values
// are literals from docs/research/original-mod-inventory.md (the original prefabs).
public class WindSwayBatch : Batch
{
    // A building that sways: its template, the spec it must carry (the original prefab's values), the nodes its mesh names
    // and the two rotations it is placed at.
    private sealed record Swayer(string Template, string Name, string ExpectedSpec, float Speed, float Amplitude, float MaxAmplitude,
                                 float MaxTilt, float Threshold, string[] Nodes, Orientation[] Orientations);

    private static readonly Swayer[] Swayers =
    {
        new("TreatedToriiGate.Folktails", "gate",
            "speed 4, amplitude 10, max amplitude 15, max tilt 60, threshold 0, nodes #Empty* under #Finished",
            4f, 10f, 15f, 60f, 0f, new[] { "#Empty.005", "#Empty.006", "#Empty.007" }, new[] { Orientation.Cw0, Orientation.Cw90 }),
        // The lantern's light is an attachment on #Finished, outside the #Empty nodes, so it hangs still while they sway.
        new("PaperLantern.Folktails", "paper lantern",
            "speed 1.5, amplitude 10, max amplitude 20, max tilt 10, threshold 0.2, nodes #Empty* under #Finished",
            1.5f, 10f, 20f, 10f, 0.2f, new[] { "#Empty1", "#Empty2", "#Empty3", "#Empty4" }, new[] { Orientation.Cw0, Orientation.Cw270 }),
    };

    // Degrees. Sway moves a node by a degree or more within an hour in any wind the case waits for; a still node moves by none.
    private const float MovedDegrees = 0.5f;
    private const float StillDegrees = 0.01f;
    // The paper lantern counts wind up to 0.2 as calm, so at 0.3 it would swing about a degree; at 0.4, about three.
    private const float WindyEnough = 0.4f;
    private const int Samples = 8;

    private readonly string faction;
    // The player's stored sway setting while a case has changed it; the harness's OnBatchEnd puts it back however the
    // batch ended.
    private WindSwingAnimatorSettings settings;
    private bool? playerSetting;

    public WindSwayBatch(string faction)
    {
        this.faction = faction;
    }

    public static string IdFor(string faction) => "wind-sway-" + faction.ToLowerInvariant();

    public override string Id => IdFor(faction);
    public override string Faction => faction;

    public void RestorePlayerSetting()
    {
        if (playerSetting is bool value) settings.WindSwingEnabledSetting.SetValue(value);
        playerSetting = null;
    }

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("sway.spec-values", Levels.Mechanical),
        new PlannedCase("sway.place-and-finish", Levels.PlayerWorkflow),
        new PlannedCase("sway.nodes-move-with-wind", Levels.PlayerWorkflow),
        new PlannedCase("sway.setting-stops-and-resumes", Levels.PlayerWorkflow),
        new PlannedCase("sway.no-load-errors", Levels.Mechanical),
    };

    private sealed class Placed
    {
        public Swayer Swayer;
        public string Label;
        public BlockObject Building;
        public List<Transform> Nodes;
        public Quaternion[] Rest;
    }

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        // ---- Each swaying building carries the sway spec with the original's values --------------------------------------
        var c = ctx.Begin("sway.spec-values");
        var mapper = ctx.Get<TemplateNameMapper>();
        var withSpec = new List<Swayer>();
        foreach (var swayer in Swayers)
        {
            if (!c.Step(mapper.TryGetTemplate(swayer.Template, out var template), $"{swayer.Template} is a template in a {faction} game")) continue;
            var spec = template.GetSpec<ToriiWindSwaySpec>();
            if (!c.Step(spec != null, $"{swayer.Template} carries ToriiWindSwaySpec")) continue;
            withSpec.Add(swayer);
            c.Observe($"{swayer.Name} spec", $"speed {CaseScope.Format(spec.Speed)}, amplitude {CaseScope.Format(spec.Amplitude)}, " +
                                             $"max amplitude {CaseScope.Format(spec.MaxAmplitude)}, max tilt {CaseScope.Format(spec.MaxTilt)}, " +
                                             $"threshold {CaseScope.Format(spec.Threshold)}, nodes {spec.NodePrefix}* under {spec.Parent}")
             .Expect($"{swayer.Name} spec", swayer.ExpectedSpec);
            c.Step(Mathf.Approximately(spec.Speed, swayer.Speed) && Mathf.Approximately(spec.Amplitude, swayer.Amplitude)
                   && Mathf.Approximately(spec.MaxAmplitude, swayer.MaxAmplitude) && Mathf.Approximately(spec.MaxTilt, swayer.MaxTilt)
                   && Mathf.Approximately(spec.Threshold, swayer.Threshold),
                $"the {swayer.Name}'s spec keeps the original's speed, amplitudes, tilt and threshold");
            // The port's blueprints put the mesh straight on #Finished; the original prefabs had a Model child in between.
            c.Step(spec.NodePrefix == "#Empty" && spec.Parent == "#Finished", $"the {swayer.Name}'s spec sways the #Empty nodes under #Finished");
        }
        c.Conclude();
        if (withSpec.Count == 0) yield break;

        // ---- Place each building at two rotations and let beavers build them ----------------------------------------------
        c = ctx.Begin("sway.place-and-finish");
        // A new game has no treated planks or explosives, so each site gets its full cost.
        var placed = withSpec.SelectMany(s => s.Orientations.Select(o => new Placed
        {
            Swayer = s,
            Label = $"{s.Name} at {o}",
            Building = CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, s.Template, o),
        })).ToList();
        yield return Wait.Frames(2);
        foreach (var p in placed)
        {
            c.Observe(p.Label, $"{p.Building.Coordinates}, {p.Building.Orientation}");
            // The finished model exists, untouched, while the site is built, so its nodes' rotations here are the rest pose.
            p.Nodes = p.Building.GameObject.GetAllChildren().Where(g => g.name.StartsWith("#Empty")).Select(g => g.transform)
                .OrderBy(t => t.name).ToList();
            p.Rest = p.Nodes.Select(t => t.localRotation).ToArray();
            c.Step(p.Nodes.Select(t => t.name).SequenceEqual(p.Swayer.Nodes),
                $"the {p.Label} has the nodes {string.Join(", ", p.Swayer.Nodes)} (found {string.Join(", ", p.Nodes.Select(t => t.name))})");
            c.Step(p.Building.GetComponent<ConstructionSite>() != null && !p.Building.IsFinished, $"the {p.Label} starts as a construction site");
        }
        foreach (var group in placed.GroupBy(p => p.Swayer))
            c.Step(group.Select(p => p.Building.Orientation).SequenceEqual(group.Key.Orientations),
                $"the two {group.Key.Name}s stand at {string.Join(" and ", group.Key.Orientations)}");
        var built = Wait.Until(() => placed.All(p => p.Building.IsFinished), 72f);
        yield return built;
        foreach (var p in placed) c.Step(p.Building.IsFinished, $"beavers finish the {p.Label} within three days");
        c.Conclude();
        placed = placed.Where(p => p.Building.IsFinished && p.Nodes.Count == p.Swayer.Nodes.Length).ToList();
        if (placed.Count == 0) yield break;

        // ---- In wind, every node on every building moves ----------------------------------------------------------------------
        c = ctx.Begin("sway.nodes-move-with-wind");
        settings = ctx.Get<WindSwingAnimatorSettings>();
        var setting = settings.WindSwingEnabledSetting;
        // The setting keeps the original's key, so the player's stored choice, or the 0.7 mod's, applies to this run too.
        playerSetting = setting.Value;
        c.Observe("setting before the case", setting.Value);
        if (!setting.Value)
        {
            setting.SetValue(true);
            c.Setup("Developer turned the wind sway setting on; it was off in the player's settings");
        }
        var wind = ctx.Get<WindService>();
        // A new game's wind is random from 0 to 1 and changes every 5 to 12 hours, so wait for a breeze rather than read a calm.
        var windy = Wait.Until(() => wind.WindStrength >= WindyEnough, 36f);
        yield return windy;
        c.Observe("wind strength", wind.WindStrength).Observe("wind direction", wind.WindDirection.ToString());
        c.Step(!windy.TimedOut, $"the wind reached {WindyEnough} within a day and a half");
        var moved = new Movement(placed);
        foreach (var wait in moved.SampleOverAnHour()) yield return wait;
        moved.Report(c, "in an hour of wind");
        foreach (var p in placed)
            for (int i = 0; i < p.Nodes.Count; i++)
                c.Step(moved.Largest[p][i] > MovedDegrees, $"{p.Nodes[i].name} on the {p.Label} sways in an hour of wind");
        // As in the original, each node turns toward the wind and then leans and swings across it. The turn sits on each
        // node's rest pose in its parent's frame, so a node's world-space turn from rest is the same on every building at
        // every rotation: its across-the-wind axis (turn * right, unchanged by leaning and swinging) is level and shared by
        // every node. Cancelling the turn toward the wind, or writing an absolute world rotation, would leave the turned
        // buildings' nodes a quarter turn off.
        var axes = new List<(string Name, Vector3 Axis)>();
        foreach (var p in placed)
            for (int i = 0; i < p.Nodes.Count; i++)
            {
                var node = p.Nodes[i];
                var turn = node.rotation * Quaternion.Inverse(node.parent.rotation * p.Rest[i]);
                axes.Add(($"{node.name} on the {p.Label}", (turn * Vector3.right).normalized));
            }
        c.Evidence("across-the-wind axes: " + string.Join(", ", axes.Select(a => $"{a.Name} {a.Axis}")));
        var reference = axes[0].Axis;
        c.Step(axes.All(a => Mathf.Abs(a.Axis.y) < 0.05f && Vector3.Dot(a.Axis, reference) > 0.99f),
            "every node on every building turns toward the wind and leans about the same level axis across it");
        c.Conclude();

        // ---- The setting stops sway, returns the nodes to rest, and resumes it ------------------------------------------------
        c = ctx.Begin("sway.setting-stops-and-resumes");
        setting.SetValue(false);
        c.Setup("Developer turned the wind sway setting off");
        yield return Wait.Frames(2);
        foreach (var p in placed)
        {
            float offRest = p.Nodes.Select((t, i) => Quaternion.Angle(p.Rest[i], t.localRotation)).Max();
            c.Observe($"{p.Label}: largest angle from rest when off", offRest);
            c.Step(offRest < 0.1f, $"turning sway off puts the {p.Label}'s nodes back at their rest pose");
        }
        moved = new Movement(placed);
        foreach (var wait in moved.SampleOverAnHour()) yield return wait;
        c.Observe("wind strength while off", wind.WindStrength);
        moved.Report(c, "while off");
        c.Step(placed.All(p => moved.Largest[p].Max() < StillDegrees), "no node moves for an hour while sway is off");

        setting.SetValue(true);
        c.Setup("Developer turned the wind sway setting back on");
        var windyAgain = Wait.Until(() => wind.WindStrength >= WindyEnough, 36f);
        yield return windyAgain;
        c.Observe("wind strength when resumed", wind.WindStrength);
        c.Step(!windyAgain.TimedOut, $"the wind was {WindyEnough} or more when sway resumed");
        moved = new Movement(placed);
        foreach (var wait in moved.SampleOverAnHour()) yield return wait;
        moved.Report(c, "after turning on");
        foreach (var p in placed)
            c.Step(moved.Largest[p].Min() > MovedDegrees, $"every node on the {p.Label} sways again once the setting is back on");
        c.Setup($"Developer put the setting back to {playerSetting}");
        RestorePlayerSetting();
        c.Conclude();

        c = ctx.Begin("sway.no-load-errors");
        CaseHelpers.CheckNoLoadErrors(c);
        c.Conclude();
    }

    // The largest angle each node reaches from where it stood at the start of a window. Two lone samples could land on the
    // same point of a swing, so a window samples several times.
    private sealed class Movement
    {
        private readonly List<Placed> placed;
        private readonly Dictionary<Placed, Quaternion[]> start;
        public readonly Dictionary<Placed, float[]> Largest;

        public Movement(List<Placed> placed)
        {
            this.placed = placed;
            start = placed.ToDictionary(p => p, p => p.Nodes.Select(t => t.localRotation).ToArray());
            Largest = placed.ToDictionary(p => p, p => new float[p.Nodes.Count]);
        }

        // Samples evenly over an hour of game time.
        public IEnumerable<Wait> SampleOverAnHour()
        {
            for (int k = 0; k < Samples; k++)
            {
                yield return Wait.Hours(1f / Samples);
                Sample();
            }
        }

        private void Sample()
        {
            foreach (var p in placed)
                for (int i = 0; i < p.Nodes.Count; i++)
                    Largest[p][i] = Mathf.Max(Largest[p][i], Quaternion.Angle(start[p][i], p.Nodes[i].localRotation));
        }

        public void Report(CaseScope c, string when)
        {
            foreach (var p in placed)
                c.Evidence($"{p.Label} {when}: " + string.Join(", ", p.Nodes.Select((t, i) => $"{t.name} moved up to {Largest[p][i]:0.##} deg")));
        }
    }
}
