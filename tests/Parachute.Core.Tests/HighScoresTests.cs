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
        highScores.TryBeat(GameMode.GameA, Difficulty.Normal, 10);

        // Act
        var isNewBest = highScores.TryBeat(GameMode.GameA, Difficulty.Normal, score);

        // Assert
        Assert.Equal(expectedIsNewBest, isNewBest);
        Assert.Equal(expectedBest, highScores.GetBest(GameMode.GameA, Difficulty.Normal));
    }

    [Fact]
    public void TryBeat_GameA_LeavesGameBAlone()
    {
        // Arrange
        var highScores = new HighScores();

        // Act
        highScores.TryBeat(GameMode.GameA, Difficulty.Normal, 10);

        // Assert
        Assert.Equal(0, highScores.GetBest(GameMode.GameB, Difficulty.Normal));
    }

    [Fact]
    public void TryBeat_KidsMode_LeavesNormalAlone()
    {
        // Arrange
        var highScores = new HighScores();

        // Act
        highScores.TryBeat(GameMode.GameA, Difficulty.Kids, 10);

        // Assert
        Assert.Equal(10, highScores.GetBest(GameMode.GameA, Difficulty.Kids));
        Assert.Equal(0, highScores.GetBest(GameMode.GameA, Difficulty.Normal));
    }
}
