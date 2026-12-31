namespace Parachute.Core;

public sealed record ParachuteRules : GameRules
{
    /// <summary>How many ticks a parachutist takes to fall from the helicopter to the water.</summary>
    public int FallSteps { get; init; } = 8;

    /// <summary>In Game B, how many steps into the fall the palm tree is.</summary>
    public int SnagStep { get; init; } = 4;
}
