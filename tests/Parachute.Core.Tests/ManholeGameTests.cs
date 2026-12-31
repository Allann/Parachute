namespace Parachute.Core.Tests;

public class ManholeGameTests
{
    // One-second ticks. Someone who arrives at 1s crosses the holes at 2s and 4s, and is gone at 5s.
    private static readonly ManholeRules SimpleRules = new()
    {
        WalkSteps = 4,
        HoleSteps = [1, 3],
        MinTicksBetweenCrossings = 1,
        StartingTickSeconds = 1,
        FastestTickSeconds = 1,
    };

    private static ManholeGame StartGame(params Arrival[] arrivals)
    {
        var game = new ManholeGame(SimpleRules, new ScriptedWalkerSchedule(arrivals));
        game.Start(GameMode.GameA);
        return game;
    }

    [Theory]
    [InlineData(Road.Upper, Hole.UpperLeft, Hole.UpperRight)]
    [InlineData(Road.Lower, Hole.LowerRight, Hole.LowerLeft)]
    public void Advance_BothHolesCoveredInTime_ScoresAPointForEach(Road road, Hole firstHole, Hole secondHole)
    {
        // Arrange
        var game = StartGame(new Arrival(road, DelayTicks: 1));
        game.Cover(firstHole);
        game.WalkerCrossed += _ => game.Cover(secondHole);

        // Act
        game.Advance(5);

        // Assert
        Assert.Equal(2, game.Score);
        Assert.Equal(0, game.Misses);
        Assert.Empty(game.Walkers);
    }

    [Theory]
    [InlineData(Hole.UpperRight)]
    [InlineData(Hole.LowerLeft)]
    [InlineData(Hole.LowerRight)]
    public void Advance_AnotherHoleCovered_WalkerFallsIn(Hole coveredHole)
    {
        // Arrange
        var game = StartGame(new Arrival(Road.Upper, DelayTicks: 1));
        game.Cover(coveredHole);

        // Act
        game.Advance(2);

        // Assert
        Assert.Equal(0, game.Score);
        Assert.Equal(1, game.Misses);
        Assert.Empty(game.Walkers);
    }

    [Fact]
    public void Advance_CrossingsWouldClash_SecondWalkerWaits()
    {
        // Arrange: arriving at 3s would mean crossing at 4s, the same time as the first.
        var game = StartGame(new Arrival(Road.Upper, DelayTicks: 1), new Arrival(Road.Lower, DelayTicks: 2));

        // Act
        game.Advance(3);

        // Assert
        Assert.Single(game.Walkers);
    }

    [Fact]
    public void Advance_ThirdMiss_EndsTheGame()
    {
        // Arrange
        var game = StartGame(Enumerable.Repeat(new Arrival(Road.Lower, DelayTicks: 5), 4).ToArray());

        // Act
        game.Advance(60);

        // Assert
        Assert.Equal(GameStatus.GameOver, game.Status);
        Assert.Equal(3, game.Misses);
    }

    [Fact]
    public void Cover_BeforeStart_IsIgnored()
    {
        // Arrange
        var game = new ManholeGame(SimpleRules, new ScriptedWalkerSchedule());

        // Act
        game.Cover(Hole.LowerRight);

        // Assert
        Assert.Equal(Hole.UpperLeft, game.CoveredHole);
    }

    [Theory]
    [InlineData(GameMode.GameA)]
    [InlineData(GameMode.GameB)]
    public void Advance_PlayerMovingOncePerTick_CanSaveEveryone(GameMode mode)
    {
        // Arrange
        var rules = new ManholeRules { StartingTickSeconds = 1, FastestTickSeconds = 1 };
        var game = new ManholeGame(rules, new RandomWalkerSchedule(new Random(1)));
        game.Start(mode);

        // Act
        for (var tick = 0; tick < 5_000; tick++)
        {
            CoverHoleAboutToBeCrossed(game, rules);
            game.Advance(1);
        }

        // Assert
        Assert.Equal(0, game.Misses);
        Assert.InRange(game.Score, 1_000, 5_000);
    }

    private static void CoverHoleAboutToBeCrossed(ManholeGame game, ManholeRules rules)
    {
        foreach (var walker in game.Walkers)
        {
            var isAtLeftOfRoad = walker.Road == Road.Upper;
            if (walker.StepsWalked + 1 == rules.HoleSteps[1]) isAtLeftOfRoad = !isAtLeftOfRoad;
            else if (walker.StepsWalked + 1 != rules.HoleSteps[0]) continue;

            game.Cover((walker.Road, isAtLeftOfRoad) switch
            {
                (Road.Upper, true) => Hole.UpperLeft,
                (Road.Upper, false) => Hole.UpperRight,
                (Road.Lower, true) => Hole.LowerLeft,
                _ => Hole.LowerRight,
            });
        }
    }

    /// <summary>Sends the given people in order, then stops.</summary>
    private sealed class ScriptedWalkerSchedule(params Arrival[] arrivals) : IWalkerSchedule
    {
        private readonly Queue<Arrival> _arrivals = new(arrivals);

        public Arrival GetNextArrival(GameMode mode) => _arrivals.TryDequeue(out var arrival)
            ? arrival
            : new Arrival(Road.Upper, DelayTicks: int.MaxValue);
    }
}
