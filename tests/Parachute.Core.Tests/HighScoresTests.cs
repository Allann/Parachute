namespace Parachute.Core.Tests;

public class HighScoresTests
{
    [Theory]
    [InlineData(11, true, 11)]
    [InlineData(10, false, 10)]
    [InlineData(9, false, 10)]
    public void TryBeat_AgainstABestOfTen_OnlyAcceptsAHigherScore(int score, bool expectedIsNewBest, int expectedBest)
    {
        // Arrange
        var highScores = new HighScores();
        highScores.TryBeat(GameMode.GameA, 10);

        // Act
        var isNewBest = highScores.TryBeat(GameMode.GameA, score);

        // Assert
        Assert.Equal(expectedIsNewBest, isNewBest);
        Assert.Equal(expectedBest, highScores.GetBest(GameMode.GameA));
    }

    [Fact]
    public void TryBeat_GameA_LeavesGameBAlone()
    {
        // Arrange
        var highScores = new HighScores();

        // Act
        highScores.TryBeat(GameMode.GameA, 10);

        // Assert
        Assert.Equal(0, highScores.GetBest(GameMode.GameB));
    }
}
