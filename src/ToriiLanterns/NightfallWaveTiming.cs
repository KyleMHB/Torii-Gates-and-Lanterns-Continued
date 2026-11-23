using UnityEngine;

namespace ToriiLanterns;

// Timing of the nightfall wave and dawn fade, kept free of game state so Dev Tests can check it without placing a lantern.
// Public for the Dev Tests assembly.
public static class NightfallWaveTiming
{
    // The original lantern's values: a one-second fade, a wave that takes up to 30 s to cross the map, and a random dawn
    // switch-off within the first 5 s of daytime. All are in scaled time, so they follow game speed and stop while paused.
    public const float FadeSeconds = 1f;
    public const float MaxWaveDelaySeconds = 30f;
    public const float DawnWindowSeconds = 5f;

    // Seconds after nightfall before the lantern at these tile coordinates starts to fade in. The wave starts at the
    // high-x, high-y corner and reaches (0, 0) last, as in the original; x distance counts half, so the front is an
    // ellipse. The original assumed a 256-tile map; this scales the same shape to the real map size.
    public static float NightfallDelay(Vector2Int tile, Vector2Int mapSize)
    {
        float dx = Mathf.Max(0, mapSize.x - tile.x) * 0.5f;
        float dy = Mathf.Max(0, mapSize.y - tile.y);
        float farthest = Mathf.Sqrt(mapSize.x * 0.5f * (mapSize.x * 0.5f) + (float)mapSize.y * mapSize.y);
        if (farthest <= 0f) return 0f;
        return Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / farthest) * MaxWaveDelaySeconds;
    }

    public static float DawnDelay() => Random.Range(0f, DawnWindowSeconds);

    // Strength part-way through a fade-out that began at startStrength; progress runs from 0 to 1. Starting from the
    // strength reached, not from full, keeps a lantern caught mid fade-in by dawn from jumping to full brightness.
    public static float FadeOutStrength(float startStrength, float progress) =>
        Mathf.Lerp(startStrength, 0f, Mathf.Clamp01(progress));
}
