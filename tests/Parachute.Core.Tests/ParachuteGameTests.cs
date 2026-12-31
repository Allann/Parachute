namespace Parachute.Core.Tests;

public class ParachuteGameTests
{
    // One-second ticks and a two-step fall keep the timing easy to follow:
    // the first parachutist jumps at 1s and lands at 3s, the second lands at 4s, and so on.
    private static readonly ParachuteRules SimpleRules = new()
    {
        FallSteps = 2,
        StartingTickSeconds = 1,
        FastestTickSeconds = 1,
    };

    private static ParachuteGame StartGame(ParachuteRules rules, params Lane[] drops)
    {
        var game = new ParachuteGame(rules, new ScriptedDropSchedule(drops));
        game.Start(GameMode.GameA);
        return game;
    }

    [Fact]
    public void Advance_BoatUnderParachutist_ScoresAPoint()
    {
        // Arrange
        var game = StartGame(SimpleRules, Lane.Middle);

        // Act
        game.Advance(3);

        // Assert
        Assert.Equal(1, game.Score);
        Assert.Equal(0, game.Misses);
        Assert.Empty(game.Parachutists);
    }

    [Fact]
    public void Advance_BoatInAnotherLane_CountsAMiss()
    {
        // Arrange
        var game = StartGame(SimpleRules, Lane.Left);

        // Act
        game.Advance(3);

        // Assert
        Assert.Equal(0, game.Score);
        Assert.Equal(1, game.Misses);
        Assert.Equal(GameStatus.Playing, game.Status);
    }

    [Fact]
    public void Advance_ThirdMiss_EndsTheGame()
    {
        // Arrange
        var game = StartGame(SimpleRules, Lane.Left, Lane.Left, Lane.Left, Lane.Left);

        // Act
        game.Advance(60);

        // Assert
        Assert.Equal(GameStatus.GameOver, game.Status);
        Assert.Equal(3, game.Misses);
    }

    [Fact]
    public void Advance_ThirdMiss_RaisesGameEndedOnce()
    {
        // Arrange
        var game = StartGame(SimpleRules, Lane.Left, Lane.Left, Lane.Left, Lane.Left);
        var timesEnded = 0;
        game.GameEnded += () => timesEnded++;

        // Act
        game.Advance(60);

        // Assert
        Assert.Equal(1, timesEnded);
    }

    [Fact]
    public void Advance_WithSomeoneInTheAir_RaisesStepTakenEachTick()
    {
        // Arrange: one jumps at 1s and is still falling at 2s, but has landed by 3s.
        var game = StartGame(SimpleRules, Lane.Middle);
        var stepsTaken = 0;
        game.StepTaken += () => stepsTaken++;

        // Act
        game.Advance(10);

        // Assert
        Assert.Equal(2, stepsTaken);
    }

    [Fact]
    public void Advance_ReachingBonusScore_ClearsMisses()
    {
        // Arrange
        var rules = SimpleRules with { ScoresThatClearMisses = new HashSet<int> { 1 } };
        var game = StartGame(rules, Lane.Left, Lane.Middle);

        // Act
        game.Advance(4);

        // Assert
        Assert.Equal(1, game.Score);
        Assert.Equal(0, game.Misses);
    }

    [Fact]
    public void Advance_ManySmallFrames_MatchesOneLargeFrame()
    {
        // Arrange
        var game = StartGame(SimpleRules, Lane.Middle, Lane.Left);

        // Act
        for (var frame = 0; frame < 32; frame++) game.Advance(0.125);

        // Assert
        Assert.Equal(1, game.Score);
        Assert.Equal(1, game.Misses);
    }

    [Fact]
    public void GetFallProgress_BetweenTicks_MovesSmoothly()
    {
        // Arrange
        var game = StartGame(SimpleRules, Lane.Middle);

        // Act
        game.Advance(1.5);

        // Assert
        Assert.Equal(0.25, game.GetFallProgress(Assert.Single(game.Parachutists)), precision: 6);
    }

    [Fact]
    public void MoveBoatLeft_AtLeftEdge_StaysPut()
    {
        // Arrange
        var game = StartGame(SimpleRules);
        game.MoveBoatLeft();

        // Act
        game.MoveBoatLeft();

        // Assert
        Assert.Equal(Lane.Left, game.BoatLane);
    }

    [Fact]
    public void MoveBoatRight_BeforeStart_IsIgnored()
    {
        // Arrange
        var game = new ParachuteGame(SimpleRules, new ScriptedDropSchedule(Array.Empty<Drop>()));

        // Act
        game.MoveBoatRight();

        // Assert
        Assert.Equal(Lane.Middle, game.BoatLane);
    }

    [Fact]
    public void Start_AfterGameOver_ResetsEverything()
    {
        // Arrange
        var game = StartGame(SimpleRules, Lane.Left, Lane.Left, Lane.Left);
        game.Advance(60);

        // Act
        game.Start(GameMode.GameA);

        // Assert
        Assert.Equal(GameStatus.Playing, game.Status);
        Assert.Equal(0, game.Misses);
        Assert.Empty(game.Parachutists);
    }

    [Theory]
    [InlineData(5.9, 0)]
    [InlineData(6, 1)]
    public void Advance_KidsMode_CountsTheMissWhenTheSlowerFallEnds(double seconds, int expectedMisses)
    {
        // Arrange: twice as slow, so the landing at 3s moves to 6s.
        var rules = SimpleRules with { KidsSlowdown = 2 };
        var game = new ParachuteGame(rules, new ScriptedDropSchedule(Lane.Left));
        game.Start(GameMode.GameA, Difficulty.Kids);

        // Act
        game.Advance(seconds);

        // Assert
        Assert.Equal(expectedMisses, game.Misses);
    }

    [Theory]
    [InlineData(Difficulty.Normal, 0, 0.55)]
    [InlineData(Difficulty.Normal, 50, 0.35)]
    [InlineData(Difficulty.Normal, 1000, 0.22)]
    [InlineData(Difficulty.Kids, 0, 1.375)]
    [InlineData(Difficulty.Kids, 50, 0.875)]
    [InlineData(Difficulty.Kids, 1000, 0.55)]
    public void GetTickSeconds_AsScoreRises_SpeedsUpToALimit(Difficulty difficulty, int score, double expectedSeconds)
    {
        // Arrange
        var rules = new GameRules();

        // Act
        var tickSeconds = rules.GetTickSeconds(score, GameMode.GameA, difficulty);

        // Assert
        Assert.Equal(expectedSeconds, tickSeconds, precision: 6);
    }
}
