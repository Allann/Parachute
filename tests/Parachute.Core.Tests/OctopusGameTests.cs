namespace Parachute.Core.Tests;

public class OctopusGameTests
{
    private const int RopeTentacle = 0;
    private const int TreasureTentacle = 1;
    private const int IdleTentacle = 2;

    // One-second ticks. The first tentacle reaches the top of the rope in one move, or the end of it
    // in two. The second reaches the treasure in two. The third never reaches anyone.
    private static readonly OctopusRules SimpleRules = new()
    {
        Tentacles =
        [
            [new(1, DiverSpot.Rope), new(2, DiverSpot.RopeEnd)],
            [new(2, DiverSpot.Treasure)],
            [new(1, null)],
        ],
        GrabTicks = 2,
        CaughtTicks = 3,
        StartingTickSeconds = 1,
        FastestTickSeconds = 1,
    };

    private static OctopusGame StartGame(params TentacleMove[] moves) => StartGame(SimpleRules, moves);

    private static OctopusGame StartGame(OctopusRules rules, params TentacleMove[] moves)
    {
        var game = new OctopusGame(rules, new ScriptedTentacleSchedule(moves));
        game.Start(GameMode.GameA);
        return game;
    }

    private static void SwimToTreasure(OctopusGame game)
    {
        while (game.DiverSpot != DiverSpot.Treasure) game.MoveRight();
    }

    private static void SwimToBoat(OctopusGame game)
    {
        while (game.DiverSpot != DiverSpot.Boat) game.MoveLeft();
    }

    [Fact]
    public void MoveRight_AtTheTreasure_ScoresAPointWhenTheBagIsFull()
    {
        // Arrange
        var game = StartGame();
        SwimToTreasure(game);
        game.MoveRight();

        // Act
        game.Advance(2);

        // Assert
        Assert.Equal(1, game.Score);
        Assert.Equal(1, game.TreasureCarried);
        Assert.False(game.IsGrabbing);
    }

    [Fact]
    public void MoveRight_WhileStillGrabbing_DoesNotStartAgain()
    {
        // Arrange
        var game = StartGame();
        SwimToTreasure(game);
        game.MoveRight();
        game.Advance(1);
        game.MoveRight();

        // Act
        game.Advance(1);

        // Assert
        Assert.Equal(1, game.Score);
    }

    [Fact]
    public void MoveLeft_BeforeTheBagIsFull_LeavesWithNothing()
    {
        // Arrange
        var game = StartGame();
        SwimToTreasure(game);
        game.MoveRight();
        game.Advance(1);

        // Act
        game.MoveLeft();
        game.Advance(5);

        // Assert
        Assert.Equal(DiverSpot.OpenSand, game.DiverSpot);
        Assert.Equal(0, game.Score);
    }

    [Fact]
    public void MoveLeft_IntoTheBoatWithTreasure_ScoresThreeMore()
    {
        // Arrange: two bags full is two points.
        var game = StartGame();
        SwimToTreasure(game);
        game.MoveRight();
        game.Advance(2);
        game.MoveRight();
        game.Advance(2);

        // Act
        SwimToBoat(game);

        // Assert
        Assert.Equal(5, game.Score);
        Assert.Equal(0, game.TreasureCarried);
    }

    [Fact]
    public void MoveLeft_IntoTheBoatWithNothing_ScoresNothing()
    {
        // Arrange
        var game = StartGame();
        game.MoveRight();

        // Act
        game.MoveLeft();

        // Assert
        Assert.Equal(0, game.Score);
        Assert.Equal(DiverSpot.Boat, game.DiverSpot);
    }

    [Fact]
    public void Advance_TentacleReachesTheDiver_CostsAMissAndTheTreasure()
    {
        // Arrange
        var game = StartGame(
            new TentacleMove(IdleTentacle, 0),
            new TentacleMove(IdleTentacle, 0),
            new TentacleMove(TreasureTentacle, 0),
            new TentacleMove(TreasureTentacle, 0));
        DiverSpot? caughtAt = null;
        game.DiverCaught += spot => caughtAt = spot;
        SwimToTreasure(game);
        game.MoveRight();

        // Act
        game.Advance(4);

        // Assert
        Assert.Equal(DiverSpot.Treasure, caughtAt);
        Assert.Equal(1, game.Misses);
        Assert.Equal(1, game.DiversWaiting);
        Assert.Equal(0, game.TreasureCarried);
        Assert.Equal(DiverSpot.Boat, game.DiverSpot);
    }

    [Fact]
    public void MoveRight_IntoAStretchedOutTentacle_IsCaught()
    {
        // Arrange
        var game = StartGame(new TentacleMove(RopeTentacle, 0));
        game.Advance(1);

        // Act
        game.MoveRight();

        // Assert
        Assert.Equal(1, game.Misses);
    }

    [Fact]
    public void Advance_TentacleTakesItsOtherPath_ReachesSomewhereElse()
    {
        // Arrange
        var game = StartGame(new TentacleMove(RopeTentacle, 1), new TentacleMove(RopeTentacle, 1));

        // Act
        game.Advance(2);

        // Assert
        Assert.Equal(DiverSpot.RopeEnd, game.Tentacles[RopeTentacle].Threatens);
    }

    [Fact]
    public void Advance_TentacleStretchedOut_PullsBackIn()
    {
        // Arrange
        var game = StartGame(new TentacleMove(RopeTentacle, 0), new TentacleMove(RopeTentacle, 0));

        // Act
        game.Advance(2);

        // Assert
        Assert.Equal(0, game.Tentacles[RopeTentacle].SegmentsOut);
        Assert.Null(game.Tentacles[RopeTentacle].Threatens);
    }

    [Theory]
    [InlineData(2.9, DiverSpot.Boat)]
    [InlineData(3, DiverSpot.Rope)]
    public void MoveRight_AfterSomeoneIsCaught_WaitsForTheNextDiver(double seconds, DiverSpot expectedSpot)
    {
        // Arrange: caught at the end of the rope at 2s, by a tentacle that leaves the top of it free.
        var game = StartGame(new TentacleMove(RopeTentacle, 1), new TentacleMove(RopeTentacle, 1));
        game.MoveRight();
        game.MoveRight();
        game.Advance(2);
        game.Advance(seconds);

        // Act
        game.MoveRight();

        // Assert
        Assert.Equal(expectedSpot, game.DiverSpot);
    }

    [Fact]
    public void Advance_ReturningTreasureJumpsPastABonusScore_ClearsMisses()
    {
        // Arrange: caught once on the rope, then the tentacle pulls back. The score goes from 1 to 4.
        var rules = SimpleRules with { ScoresThatClearMisses = new HashSet<int> { 3 } };
        var game = StartGame(rules, new TentacleMove(RopeTentacle, 0), new TentacleMove(RopeTentacle, 0));
        game.Advance(1);
        game.MoveRight();
        game.Advance(4);
        SwimToTreasure(game);
        game.MoveRight();
        game.Advance(2);

        // Act
        SwimToBoat(game);

        // Assert
        Assert.Equal(4, game.Score);
        Assert.Equal(0, game.Misses);
        Assert.Equal(2, game.DiversWaiting);
    }

    [Fact]
    public void MoveRight_ThirdDiverCaughtBetweenTicks_EndsTheGameOnce()
    {
        // Arrange
        var game = StartGame(new TentacleMove(RopeTentacle, 0));
        var timesEnded = 0;
        game.GameEnded += () => timesEnded++;
        game.Advance(1);
        game.MoveRight();
        game.Advance(3);
        game.MoveRight();
        game.Advance(3);

        // Act
        game.MoveRight();
        game.Advance(10);

        // Assert
        Assert.Equal(GameStatus.GameOver, game.Status);
        Assert.Equal(1, timesEnded);
    }

    [Fact]
    public void GetTickSeconds_GameB_IsFaster()
    {
        // Arrange
        var rules = new OctopusRules { StartingTickSeconds = 1, GameBSpeedup = 2 };

        // Act
        var tickSeconds = rules.GetTickSeconds(0, GameMode.GameB, Difficulty.Normal);

        // Assert
        Assert.Equal(0.5, tickSeconds, precision: 6);
    }

    [Fact]
    public void GetNextMove_EveryRound_MovesEachTentacleOnce()
    {
        // Arrange
        var schedule = new RandomTentacleSchedule(new Random(1));

        // Act
        var rounds = Enumerable.Range(0, 400).Select(_ => schedule.GetNextMove(4).Tentacle).Chunk(4).ToList();

        // Assert
        Assert.All(rounds, round => Assert.Equal([0, 1, 2, 3], round.Order()));
        Assert.True(rounds.Select(round => string.Join(',', round)).Distinct().Count() > 1);
    }

    [Fact]
    public void Advance_CarefulPlayer_KeepsScoring()
    {
        // Arrange
        var rules = new OctopusRules { StartingTickSeconds = 1, FastestTickSeconds = 1 };
        var game = new OctopusGame(rules, new RandomTentacleSchedule(new Random(1)));
        game.Start(GameMode.GameA);

        // Act
        for (var tick = 0; tick < 1_000 && game.Status == GameStatus.Playing; tick++)
        {
            PlayCarefully(game, rules);
            game.Advance(1);
        }

        // Assert
        Assert.True(game.Score > 50, $"Only scored {game.Score}");
    }

    /// <summary>Heads back with two bags. Dodges to whichever side is safe if a tentacle is about to arrive.</summary>
    private static void PlayCarefully(OctopusGame game, OctopusRules rules)
    {
        var isLeftSafe = !IsAlmostReached(game, rules, game.DiverSpot - 1);
        var isRightSafe = !IsAlmostReached(game, rules, game.DiverSpot + 1);
        var hasToMove = IsAlmostReached(game, rules, game.DiverSpot);
        var isHeadingBack = game.TreasureCarried >= 2;

        if (isLeftSafe && (isHeadingBack || (hasToMove && !isRightSafe))) game.MoveLeft();
        else if (isHeadingBack && !hasToMove) return;
        else if (hasToMove && game.DiverSpot == DiverSpot.Treasure) game.MoveLeft();
        else if (isRightSafe) game.MoveRight();
    }

    private static bool IsAlmostReached(OctopusGame game, OctopusRules rules, DiverSpot spot) =>
        game.Tentacles.Zip(rules.Tentacles).Any(pair =>
        {
            var (tentacle, paths) = pair;
            var path = paths[tentacle.PathIndex];
            return path.Target == spot && tentacle.SegmentsOut >= path.Segments - 1;
        });

    /// <summary>Makes the given moves in order, then only moves the tentacle that reaches nobody.</summary>
    private sealed class ScriptedTentacleSchedule(params TentacleMove[] moves) : ITentacleSchedule
    {
        private readonly Queue<TentacleMove> _moves = new(moves);

        public TentacleMove GetNextMove(int tentacleCount) => _moves.TryDequeue(out var move)
            ? move
            : new TentacleMove(IdleTentacle, 0);
    }
}
