namespace Parachute.Core;

/// <param name="Tentacle">Which tentacle to move, counting from the left.</param>
/// <param name="Path">Which path to take, if the tentacle is just setting off.</param>
public readonly record struct TentacleMove(int Tentacle, int Path);

/// <summary>Decides which tentacle moves next. Tests swap in a fixed list so that they are predictable.</summary>
public interface ITentacleSchedule
{
    TentacleMove GetNextMove(int tentacleCount);
}

/// <summary>
/// Every tentacle moves once per round, in a different order each time. So nobody can learn the
/// pattern, but no tentacle ever blocks the way for long either.
/// </summary>
public sealed class RandomTentacleSchedule(Random random) : ITentacleSchedule
{
    private const int MostPaths = 2;

    private readonly Queue<int> _round = [];

    public TentacleMove GetNextMove(int tentacleCount)
    {
        if (_round.Count == 0)
        {
            var tentacles = Enumerable.Range(0, tentacleCount).ToArray();
            random.Shuffle(tentacles);
            foreach (var tentacle in tentacles) _round.Enqueue(tentacle);
        }

        return new TentacleMove(_round.Dequeue(), random.Next(MostPaths));
    }
}
