using System.Collections.Generic;
using Timberborn.MapStateSystem;
using TimberbornDevTests;
using UnityEngine;

namespace ToriiLanterns.DevTests;

// Ticket 08: the nightfall wave's timing, checked without placing a lantern. Expected values are worked by hand from
// the original's formula (docs/research/original-mod-inventory.md), not recomputed by the code under test.
public class NightfallWaveBatch : Batch
{
    public const string BatchId = "nightfall-wave";
    private const float Tolerance = 0.05f;

    public override string Id => BatchId;
    public override string Faction => "Folktails";

    public override IReadOnlyList<PlannedCase> Plan { get; } = new[]
    {
        new PlannedCase("wave.delay-from-map-size", Levels.Mechanical),
    };

    public override IEnumerable<Wait> Segment(int index, BatchContext ctx)
    {
        var c = ctx.Begin("wave.delay-from-map-size");
        var map256 = new Vector2Int(256, 256);
        Check(c, map256, new Vector2Int(0, 0), 30f, "on a 256 map the (0, 0) corner lights last, 30 s after nightfall");
        Check(c, map256, new Vector2Int(128, 0), 27.66f, "on a 256 map (128, 0) waits about 27.7 s, as in the original");
        // The original's fixed 256 gave this tile about 22.6 s; the real map size puts it at the front of the wave.
        Check(c, new Vector2Int(64, 64), new Vector2Int(63, 63), 0.47f, "on a 64 map the far corner lights within half a second");

        var size = ctx.Get<MapSize>().TerrainSize2D;
        c.Observe("map size", size.ToString());
        float first = NightfallWaveTiming.NightfallDelay(size - Vector2Int.one, size);
        float last = NightfallWaveTiming.NightfallDelay(Vector2Int.zero, size);
        c.Observe("this map's first delay", first).Observe("this map's last delay", last);
        c.Step(first < 1f && Mathf.Abs(last - 30f) < Tolerance, "on this game's map the wave runs from the far corner to (0, 0) in 30 s");
        c.Conclude();
        yield break;
    }

    private static void Check(CaseScope c, Vector2Int mapSize, Vector2Int tile, float expected, string step)
    {
        float delay = NightfallWaveTiming.NightfallDelay(tile, mapSize);
        c.Observe($"delay at {tile} on {mapSize.x}x{mapSize.y}", delay);
        c.Step(Mathf.Abs(delay - expected) < Tolerance, $"{step} (observed {delay:0.##} s)");
    }
}
