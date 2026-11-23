using Timberborn.BlueprintSystem;

namespace ToriiLanterns;

// Spec types are looked up by type name across every loaded assembly, so the name carries the mod's prefix.
// Public for the Dev Tests assembly. Angles are in degrees; speed is in radians of swing phase per second.
public record ToriiWindSwaySpec : ComponentSpec
{
    // Swing speed in calm air; each node gets 80 to 120 % of it, and full wind doubles it.
    [Serialize]
    public float Speed { get; init; }

    // Swing amplitude in light wind, growing toward MaxAmplitude as the wind rises.
    [Serialize]
    public float Amplitude { get; init; }

    [Serialize]
    public float MaxAmplitude { get; init; }

    // Steady lean away from the wind at full strength.
    [Serialize]
    public float MaxTilt { get; init; }

    // Wind strength (0 to 1) below which the nodes hang still.
    [Serialize]
    public float Threshold { get; init; }

    // Every descendant of Parent whose name starts with this sways.
    [Serialize]
    public string NodePrefix { get; init; }

    [Serialize]
    public string Parent { get; init; }
}
