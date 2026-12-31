namespace Parachute.Core.Tests;

public class ParachuteGameBTests
{
    // One-second ticks. The first parachutist jumps at 1s, reaches the tree at 2s, and
    // would land at 3s if the tree were not in the way.
    private static readonly ParachuteRules SimpleRules = new()
    {
        FallSteps = 2,
        SnagStep = 1,
        StartingTickSeconds = 1,
        FastestTickSeconds = 1,
    };

    private static ParachuteGame StartGame(ParachuteRules rules, params Drop[] drops)
    {
        var game = new ParachuteGame(rules, new ScriptedDropSchedule(drops));
        game.Start(GameMode.GameB);
        return game;
    }

    [Fact]
    public void Advance_CaughtInTree_HangsInsteadOfLanding()
    {
        // Arrange
        var game = StartGame(SimpleRules, new Drop(Lane.Right, DelayTicks: 1, SnagTicks: 3));

        // Act
        game.Advance(4.5);

        // Assert
        var parachutist = Assert.Single(game.Parachutists);
        Assert.True(parachutist.IsSnagged);
        Assert.Equal(0.5, game.GetFallProgress(parachutist), precision: 6);
        Assert.Equal(0, game.Misses);
    }

    [Fact]
    public void Advance_AfterTimeInTree_DropsAndCanBeCaught()
    {
        // Arrange
        var game = StartGame(SimpleRules, new Drop(Lane.Right, DelayTicks: 1, SnagTicks: 3));
        game.MoveBoatRight();

        // Act
        game.Advance(6);

        // Assert
        Assert.Equal(1, game.Score);
        Assert.Empty(game.Parachutists);
    }

    [Fact]
    public void Advance_TreeAlreadyTaken_NextParachutistFallsPast()
    {
        // Arrange
        var game = StartGame(
            SimpleRules,
            new Drop(Lane.Right, DelayTicks: 1, SnagTicks: 50),
            new Drop(Lane.Right, DelayTicks: 1, SnagTicks: 50));
        game.MoveBoatRight();

        // Act
        game.Advance(4);

        // Assert
        Assert.Equal(1, game.Score);
        Assert.True(Assert.Single(game.Parachutists).IsSnagged);
    }

    [Fact]
    public void Advance_TreeDropWouldMatchAnotherLanding_WaitsSoTheyLandSeparately()
    {
        // Arrange: free to leave the tree at 4s, just as the second one passes it in the same lane.
        var game = StartGame(
            SimpleRules,
            new Drop(Lane.Right, DelayTicks: 1, SnagTicks: 2),
            new Drop(Lane.Right, DelayTicks: 2));

        // Act
        game.Advance(5);

        // Assert
        Assert.Equal(1, game.Misses);
        Assert.Single(game.Parachutists);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Advance_PlayerRowingOneLanePerTick_CanAlwaysCatchEveryone(int seed)
    {
        // Arrange
        var rules = new ParachuteRules { MaxMisses = 1, StartingTickSeconds = 1, FastestTickSeconds = 1 };
        var game = new ParachuteGame(rules, new RandomDropSchedule(new Random(seed)));
        var snaggedIds = new HashSet<int>();
        game.Start(GameMode.GameB);

        // Act
        for (var tick = 0; tick < 5_000; tick++)
        {
            RowTowardsNextLanding(game);
            game.Advance(1);
            snaggedIds.UnionWith(game.Parachutists.Where(p => p.IsSnagged).Select(p => p.Id));
        }

        // Assert
        Assert.Equal(GameStatus.Playing, game.Status);
        Assert.True(snaggedIds.Count > 50, $"Only {snaggedIds.Count} were caught in the tree.");
    }

    [Fact]
    public void GetNextDrop_GameA_NeverUsesTheTree()
    {
        // Arrange
        var schedule = new RandomDropSchedule(new Random(1));

        // Act
        var drops = Enumerable.Range(0, 500).Select(_ => schedule.GetNextDrop(GameMode.GameA)).ToList();

        // Assert
        Assert.All(drops, drop => Assert.Equal(0, drop.SnagTicks));
    }

    private static void RowTowardsNextLanding(ParachuteGame game)
    {
        var nextToLand = game.Parachutists.Where(p => !p.IsSnagged).MaxBy(p => p.StepsFallen);
        if (nextToLand is null) return;

        if (nextToLand.Lane < game.BoatLane) game.MoveBoatLeft();
        else if (nextToLand.Lane > game.BoatLane) game.MoveBoatRight();
    }
}
