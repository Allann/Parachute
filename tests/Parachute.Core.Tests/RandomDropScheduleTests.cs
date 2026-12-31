namespace Parachute.Core.Tests;

public class RandomDropScheduleTests
{
    [Theory]
    [InlineData(GameMode.GameA)]
    [InlineData(GameMode.GameB)]
    public void GetNextDrop_ManyDrops_NeverUsesTheSameLaneMoreThanThreeTimesInARow(GameMode mode)
    {
        // Arrange
        var schedule = new RandomDropSchedule(new Random(1));

        // Act
        var lanes = Enumerable.Range(0, 5_000).Select(_ => schedule.GetNextDrop(mode).Lane).ToList();

        // Assert: runs of three still happen, but never four.
        Assert.Equal(3, GetLongestRun(lanes));
    }

    private static int GetLongestRun(IReadOnlyList<Lane> lanes)
    {
        var longestRun = 1;
        var currentRun = 1;
        for (var i = 1; i < lanes.Count; i++)
        {
            currentRun = lanes[i] == lanes[i - 1] ? currentRun + 1 : 1;
            longestRun = Math.Max(longestRun, currentRun);
        }

        return longestRun;
    }
}
