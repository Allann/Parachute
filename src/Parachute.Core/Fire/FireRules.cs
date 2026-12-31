namespace Parachute.Core;

public sealed record FireRules : GameRules
{
    public FireRules()
    {
        StartingTickSeconds = 0.4;
        FastestTickSeconds = 0.2;
        TickSecondsRemovedPerPoint = 0.003;
    }

    /// <summary>How many ticks it takes to fall from the top floor to the first landing.</summary>
    public int TopFloorFallSteps { get; init; } = 5;

    public int LowerFloorFallSteps { get; init; } = 3;

    /// <summary>
    /// How many ticks each bounce lasts, starting from the left, middle and right lanes. The last one
    /// ends in the ambulance.
    /// </summary>
    public IReadOnlyList<int> BounceSteps { get; init; } = [7, 5, 4];

    /// <summary>How long someone is in the air before their next landing.</summary>
    /// <param name="bounces">How many times they have bounced so far.</param>
    public int GetArcSteps(Floor floor, int bounces)
    {
        if (bounces > 0) return BounceSteps[bounces - 1];
        return floor == Floor.Top ? TopFloorFallSteps : LowerFloorFallSteps;
    }
}
