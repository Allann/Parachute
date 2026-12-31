namespace Parachute.Core.Tests;

public class FireGameTests
{
    // One-second ticks. Someone who jumps from the top at 1s lands on the left at 3s, in the middle
    // at 5s and on the right at 7s, and reaches the ambulance at 9s.
    private static readonly FireRules SimpleRules = new()
    {
        TopFloorFallSteps = 2,
        LowerFloorFallSteps = 1,
        BounceSteps = [2, 2, 2],
        StartingTickSeconds = 1,
        FastestTickSeconds = 1,
    };

    private static FireGame StartGame(params Jump[] jumps)
    {
        var game = new FireGame(SimpleRules, new ScriptedJumpSchedule(jumps));
        game.Start(GameMode.GameB);
        return game;
    }

    [Fact]
    public void Advance_NetUnderEveryLanding_ScoresOnceInTheAmbulance()
    {
        // Arrange
        var game = StartGame(new Jump(Floor.Top, DelayTicks: 1));
        var bounces = 0;
        game.JumperBounced += _ =>
        {
            bounces++;
            game.MoveNetRight();
        };

        // Act
        game.Advance(9);

        // Assert
        Assert.Equal(3, bounces);
        Assert.Equal(1, game.Score);
        Assert.Equal(0, game.Misses);
        Assert.Empty(game.Jumpers);
    }

    [Fact]
    public void Advance_BeforeReachingTheAmbulance_ScoresNothing()
    {
        // Arrange
        var game = StartGame(new Jump(Floor.Top, DelayTicks: 1));
        game.JumperBounced += _ => game.MoveNetRight();

        // Act
        game.Advance(8.9);

        // Assert
        Assert.Equal(0, game.Score);
        Assert.True(Assert.Single(game.Jumpers).IsHeadingForAmbulance);
    }

    [Fact]
    public void Advance_NetStaysPutAfterFirstBounce_MissesTheSecond()
    {
        // Arrange
        var game = StartGame(new Jump(Floor.Top, DelayTicks: 1));

        // Act
        game.Advance(5);

        // Assert
        Assert.Equal(1, game.Misses);
        Assert.Empty(game.Jumpers);
    }

    [Fact]
    public void Advance_JumpFromLowerFloor_LandsSooner()
    {
        // Arrange
        var game = StartGame(new Jump(Floor.Lower, DelayTicks: 1));

        // Act
        game.Advance(2);

        // Assert
        Assert.Equal(1, Assert.Single(game.Jumpers).Bounces);
    }

    [Fact]
    public void Advance_JumpWouldLandTogetherWithAnother_WaitsAtTheWindow()
    {
        // Arrange: jumping at 3s would mean landing on the left at 5s, when the first is in the middle.
        var game = StartGame(new Jump(Floor.Top, DelayTicks: 1), new Jump(Floor.Top, DelayTicks: 2));

        // Act
        game.Advance(3);

        // Assert
        Assert.Single(game.Jumpers);
    }

    [Fact]
    public void Advance_ThirdMiss_EndsTheGameAfterAnnouncingTheMiss()
    {
        // Arrange
        var game = StartGame(Enumerable.Repeat(new Jump(Floor.Top, DelayTicks: 10), 4).ToArray());
        game.MoveNetRight();
        var announcements = new List<string>();
        game.JumperMissed += _ => announcements.Add("miss");
        game.GameEnded += () => announcements.Add("end");

        // Act
        game.Advance(100);

        // Assert
        Assert.Equal(GameStatus.GameOver, game.Status);
        Assert.Equal(["miss", "miss", "miss", "end"], announcements);
    }

    [Fact]
    public void GetArcProgress_BetweenTicks_MovesSmoothly()
    {
        // Arrange
        var game = StartGame(new Jump(Floor.Top, DelayTicks: 1));

        // Act
        game.Advance(1.5);

        // Assert
        Assert.Equal(0.25, game.GetArcProgress(Assert.Single(game.Jumpers)), precision: 6);
    }

    [Theory]
    [InlineData(GameMode.GameA)]
    [InlineData(GameMode.GameB)]
    public void Advance_PlayerMovingOneLanePerTick_CanSaveEveryone(GameMode mode)
    {
        // Arrange
        var rules = SimpleRules with
        {
            TopFloorFallSteps = new FireRules().TopFloorFallSteps,
            LowerFloorFallSteps = new FireRules().LowerFloorFallSteps,
            BounceSteps = new FireRules().BounceSteps,
        };
        var game = new FireGame(rules, new RandomJumpSchedule(new Random(1)));
        game.Start(mode);

        // Act
        for (var tick = 0; tick < 5_000; tick++)
        {
            MoveTowardsNextLanding(game, rules);
            game.Advance(1);
        }

        // Assert
        Assert.Equal(0, game.Misses);
        Assert.InRange(game.Score, 500, 1_500);
    }

    private static void MoveTowardsNextLanding(FireGame game, FireRules rules)
    {
        var nextToLand = game.Jumpers
            .Where(jumper => !jumper.IsHeadingForAmbulance)
            .MinBy(jumper => rules.GetArcSteps(jumper.Floor, jumper.Bounces) - jumper.StepsIntoArc);
        var target = nextToLand?.NextLane ?? Lane.Left;
        if (target < game.NetLane) game.MoveNetLeft();
        else if (target > game.NetLane) game.MoveNetRight();
    }

    /// <summary>Makes the given jumps in order, then stops.</summary>
    private sealed class ScriptedJumpSchedule(params Jump[] jumps) : IJumpSchedule
    {
        private readonly Queue<Jump> _jumps = new(jumps);

        public Jump GetNextJump(GameMode mode) => _jumps.TryDequeue(out var jump)
            ? jump
            : new Jump(Floor.Top, DelayTicks: int.MaxValue);
    }
}
