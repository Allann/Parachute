namespace Parachute.Core;

public sealed class Walker
{
    internal Walker(int id, Road road)
    {
        Id = id;
        Road = road;
    }

    public int Id { get; }
    public Road Road { get; }

    /// <summary>Whole steps taken along the road so far.</summary>
    public int StepsWalked { get; private set; }

    internal void RunTick() => StepsWalked++;

    /// <summary>The hole they are standing over right now, if any.</summary>
    internal Hole? GetHoleUnderfoot(ManholeRules rules)
    {
        if (StepsWalked == rules.HoleSteps[0]) return Road == Road.Upper ? Hole.UpperLeft : Hole.LowerRight;
        if (StepsWalked == rules.HoleSteps[1]) return Road == Road.Upper ? Hole.UpperRight : Hole.LowerLeft;
        return null;
    }

    /// <summary>How many ticks away each hole still ahead of them is.</summary>
    internal IEnumerable<int> GetTicksUntilCrossings(ManholeRules rules) =>
        rules.HoleSteps.Select(holeStep => holeStep - StepsWalked).Where(ticks => ticks > 0);
}
