namespace Parachute.Core.Tests;

public class HighScoresTests
{
    private static readonly GameChoice ParachuteGameA = new(GameTitle.Parachute, GameMode.GameA, Difficulty.Normal);

    [Theory]
    [InlineData(11, true, 11)]
    [InlineData(10, false, 10)]
    [InlineData(9, false, 10)]
    public void TryBeat_AgainstABestOfTen_OnlyAcceptsAHigherScore(int score, bool expectedIsNewBest, int expectedBest)
    {
        // Arrange
        var highScores = new HighScores();
        highScores.TryBeat(ParachuteGameA, 10);

        // Act
        var isNewBest = highScores.TryBeat(ParachuteGameA, score);

        // Assert
        Assert.Equal(expectedIsNewBest, isNewBest);
        Assert.Equal(expectedBest, highScores.GetBest(ParachuteGameA));
    }

    [Fact]
    public void TryBeat_OneKindOfGame_LeavesAllOthersAlone()
    {
        // Arrange
        var highScores = new HighScores();

        // Act
        highScores.TryBeat(ParachuteGameA, 10);

        // Assert
        var otherChoices = GameChoice.All.Where(choice => choice != ParachuteGameA).ToList();
        Assert.NotEmpty(otherChoices);
        Assert.All(otherChoices, choice => Assert.Equal(0, highScores.GetBest(choice)));
    }
}
