namespace Parachute.Core;

/// <summary>Everywhere the diver can be, in order from the boat to the treasure.</summary>
public enum DiverSpot
{
    /// <summary>The only place that no tentacle can reach.</summary>
    Boat,

    Rope,
    RopeEnd,
    Seaweed,
    OpenSand,
    Treasure,
}
