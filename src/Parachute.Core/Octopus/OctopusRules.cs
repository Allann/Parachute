namespace Parachute.Core;

/// <summary>One of the ways a tentacle can reach out.</summary>
/// <param name="Segments">How many steps it takes to stretch out all the way.</param>
/// <param name="Target">Who it grabs when stretched out. Null if it only gets in the way of the view.</param>
public sealed record TentaclePath(int Segments, DiverSpot? Target);

public sealed record OctopusRules : GameRules
{
    public OctopusRules()
    {
        StartingTickSeconds = 0.25;
        FastestTickSeconds = 0.12;
        TickSecondsRemovedPerPoint = 0.001;
        GameBSpeedup = 1.4;
    }

    /// <summary>
    /// Every tentacle, from left to right, with the paths it can choose between. They match the
    /// original, where the first two have two paths each and one of those is too short to grab anyone.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<TentaclePath>> Tentacles { get; init; } =
    [
        [new(3, DiverSpot.Rope), new(4, DiverSpot.RopeEnd)],
        [new(5, DiverSpot.Seaweed), new(3, null)],
        [new(4, DiverSpot.OpenSand)],
        [new(3, DiverSpot.Treasure)],
    ];

    /// <summary>How long it takes to fill the bag once. One tentacle moves in each tick.</summary>
    public int GrabTicks { get; init; } = 3;

    /// <summary>How long the octopus plays with a diver before the next one is ready.</summary>
    public int CaughtTicks { get; init; } = 6;

    public int PointsPerGrab { get; init; } = 1;
    public int PointsForReturning { get; init; } = 3;
}
