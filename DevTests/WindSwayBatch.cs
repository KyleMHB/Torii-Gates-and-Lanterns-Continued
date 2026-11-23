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

// Ticket 07: in one faction's new game, the Treated gate's three paper strips sway with the wind at two rotations, and the
// Mod Settings toggle stops and resumes it. Expected spec values are literals from docs/research/original-mod-inventory.md (the original prefab).
public class WindSwayBatch : Batch
{
    private const string Gate = "TreatedToriiGate.Folktails";
    private static readonly string[] SwayNodes = { "#Empty.005", "#Empty.006", "#Empty.007" };
    // Degrees. Sway moves a strip by several degrees a second in any wind the case waits for; a still strip moves by none.
    private const float MovedDegrees = 0.5f;
    private const float StillDegrees = 0.01f;
    private const float WindyEnough = 0.3f;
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

    private sealed class PlacedGate
    {
        public string Label;
        public BlockObject Building;
        public List<Transform> Nodes;
        public Quaternion[] Rest;
    }

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        // ---- The Treated gate carries the sway spec with the original's values ----------------------------------------------
        var c = ctx.Begin("sway.spec-values");
        if (!c.Step(ctx.Get<TemplateNameMapper>().TryGetTemplate(Gate, out var template), $"{Gate} is a template in a {faction} game")) yield break;
        var spec = template.GetSpec<ToriiWindSwaySpec>();
        if (c.Step(spec != null, $"{Gate} carries ToriiWindSwaySpec"))
        {
            c.Observe("spec", $"speed {CaseScope.Format(spec.Speed)}, amplitude {CaseScope.Format(spec.Amplitude)}, " +
                              $"max amplitude {CaseScope.Format(spec.MaxAmplitude)}, max tilt {CaseScope.Format(spec.MaxTilt)}, " +
                              $"threshold {CaseScope.Format(spec.Threshold)}, nodes {spec.NodePrefix}* under {spec.Parent}")
             .Expect("spec", "speed 4, amplitude 10, max amplitude 15, max tilt 60, threshold 0, nodes #Empty* under #Finished");
            c.Step(Mathf.Approximately(spec.Speed, 4f) && Mathf.Approximately(spec.Amplitude, 10f)
                   && Mathf.Approximately(spec.MaxAmplitude, 15f) && Mathf.Approximately(spec.MaxTilt, 60f)
                   && Mathf.Approximately(spec.Threshold, 0f), "the spec keeps the original gate's speed, amplitudes, tilt and threshold");
            // The port's blueprint puts the mesh straight on #Finished; the original prefab had a Model child in between.
            c.Step(spec.NodePrefix == "#Empty" && spec.Parent == "#Finished", "the spec sways the #Empty nodes under #Finished");
        }
        c.Conclude();
        if (spec == null) yield break;

        // ---- Place two gates at different rotations and let beavers build them -------------------------------------------
        c = ctx.Begin("sway.place-and-finish");
        // A new game has no treated planks, so each site gets its full cost.
        var gates = new List<PlacedGate>
        {
            new() { Label = "gate at Cw0", Building = CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, Gate) },
            new() { Label = "gate at Cw90", Building = CaseHelpers.PlaceUnlockedAndSupplied(ctx, c, Gate, Orientation.Cw90) },
        };
        yield return Wait.Frames(2);
        foreach (var gate in gates)
        {
            c.Observe(gate.Label, $"{gate.Building.Coordinates}, {gate.Building.Orientation}");
            // The finished model exists, untouched, while the site is built, so its nodes' rotations here are the rest pose.
            gate.Nodes = gate.Building.GameObject.GetAllChildren().Where(g => g.name.StartsWith("#Empty")).Select(g => g.transform)
                .OrderBy(t => t.name).ToList();
            gate.Rest = gate.Nodes.Select(t => t.localRotation).ToArray();
            c.Step(gate.Nodes.Select(t => t.name).SequenceEqual(SwayNodes),
                $"the {gate.Label} has the three paper-strip nodes {string.Join(", ", SwayNodes)} (found {string.Join(", ", gate.Nodes.Select(t => t.name))})");
            c.Step(gate.Building.GetComponent<ConstructionSite>() != null && !gate.Building.IsFinished, $"the {gate.Label} starts as a construction site");
        }
        c.Step(gates[1].Building.Orientation == Orientation.Cw90, "the second gate stands at a quarter turn from the first");
        var built = Wait.Until(() => gates.All(g => g.Building.IsFinished), 72f);
        yield return built;
        foreach (var gate in gates) c.Step(gate.Building.IsFinished, $"beavers finish the {gate.Label} within three days");
        c.Conclude();
        gates = gates.Where(g => g.Building.IsFinished && g.Nodes.Count == SwayNodes.Length).ToList();
        if (gates.Count == 0) yield break;

        // ---- In wind, every strip on both gates moves -------------------------------------------------------------------------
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
        var moved = new Movement(gates);
        foreach (var wait in moved.SampleOverAnHour()) yield return wait;
        moved.Report(c, "in an hour of wind");
        foreach (var gate in gates)
            for (int i = 0; i < gate.Nodes.Count; i++)
                c.Step(moved.Largest[gate][i] > MovedDegrees, $"{gate.Nodes[i].name} on the {gate.Label} sways in an hour of wind");
        // Both gates feel the same wind, so each strip's world-space turn away from its rest pose tips about the same level
        // axis on either gate. Writing the sway as a world rotation, as the original did, would turn the quarter-turned gate's
        // strips about an axis a quarter turn off.
        var axes = new List<(string Name, Vector3 Axis)>();
        foreach (var gate in gates)
            for (int i = 0; i < gate.Nodes.Count; i++)
            {
                var node = gate.Nodes[i];
                var turn = node.rotation * Quaternion.Inverse(node.parent.rotation * gate.Rest[i]);
                turn.ToAngleAxis(out float angle, out Vector3 axis);
                if (angle > MovedDegrees) axes.Add(($"{node.name} on the {gate.Label}", axis.normalized));
            }
        c.Evidence("world sway axes: " + string.Join(", ", axes.Select(a => $"{a.Name} {a.Axis}")));
        if (c.Step(axes.Select(a => a.Name).Distinct().Count() > 1 && axes.Any(a => a.Name.Contains("Cw0")) && axes.Any(a => a.Name.Contains("Cw90")),
                "strips on both gates stand away from rest at the end of the hour"))
        {
            var reference = axes[0].Axis;
            c.Step(axes.All(a => Mathf.Abs(a.Axis.y) < 0.05f && Mathf.Abs(Vector3.Dot(a.Axis, reference)) > 0.99f),
                "every strip on both gates tips about the same level axis, across the wind, whatever the gate's rotation");
        }
        c.Conclude();

        // ---- The setting stops sway, returns the strips to rest, and resumes it -----------------------------------------------
        c = ctx.Begin("sway.setting-stops-and-resumes");
        setting.SetValue(false);
        c.Setup("Developer turned the wind sway setting off");
        yield return Wait.Frames(2);
        foreach (var gate in gates)
        {
            float offRest = gate.Nodes.Select((t, i) => Quaternion.Angle(gate.Rest[i], t.localRotation)).Max();
            c.Observe($"{gate.Label}: largest angle from rest when off", offRest);
            c.Step(offRest < 0.1f, $"turning sway off puts the {gate.Label}'s strips back at their rest pose");
        }
        moved = new Movement(gates);
        foreach (var wait in moved.SampleOverAnHour()) yield return wait;
        c.Observe("wind strength while off", wind.WindStrength);
        moved.Report(c, "while off");
        c.Step(gates.All(g => moved.Largest[g].Max() < StillDegrees), "no strip moves for an hour while sway is off");

        setting.SetValue(true);
        c.Setup("Developer turned the wind sway setting back on");
        var windyAgain = Wait.Until(() => wind.WindStrength >= WindyEnough, 36f);
        yield return windyAgain;
        c.Observe("wind strength when resumed", wind.WindStrength);
        c.Step(!windyAgain.TimedOut, $"the wind was {WindyEnough} or more when sway resumed");
        moved = new Movement(gates);
        foreach (var wait in moved.SampleOverAnHour()) yield return wait;
        moved.Report(c, "after turning on");
        c.Step(gates.All(g => moved.Largest[g].Min() > MovedDegrees), "every strip sways again once the setting is back on");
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
        private readonly List<PlacedGate> gates;
        private readonly Dictionary<PlacedGate, Quaternion[]> start;
        public readonly Dictionary<PlacedGate, float[]> Largest;

        public Movement(List<PlacedGate> gates)
        {
            this.gates = gates;
            start = gates.ToDictionary(g => g, g => g.Nodes.Select(t => t.localRotation).ToArray());
            Largest = gates.ToDictionary(g => g, g => new float[g.Nodes.Count]);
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
            foreach (var gate in gates)
                for (int i = 0; i < gate.Nodes.Count; i++)
                    Largest[gate][i] = Mathf.Max(Largest[gate][i], Quaternion.Angle(start[gate][i], gate.Nodes[i].localRotation));
        }

        public void Report(CaseScope c, string when)
        {
            foreach (var gate in gates)
                c.Evidence($"{gate.Label} {when}: " + string.Join(", ", gate.Nodes.Select((t, i) => $"{t.name} moved up to {Largest[gate][i]:0.##} deg")));
        }
    }
}
