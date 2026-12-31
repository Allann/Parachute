namespace Parachute.Core.Tests;

/// <summary>Makes the given drops in order, then stops.</summary>
internal sealed class ScriptedDropSchedule(params Drop[] drops) : IDropSchedule
{
    private readonly Queue<Drop> _drops = new(drops);

    /// <summary>Drops one parachutist per tick in the given lanes.</summary>
    public ScriptedDropSchedule(params Lane[] lanes)
        : this(lanes.Select(lane => new Drop(lane, DelayTicks: 1)).ToArray())
    {
    }

    public Drop GetNextDrop(GameMode mode) => _drops.TryDequeue(out var drop)
        ? drop
        : new Drop(Lane.Left, DelayTicks: int.MaxValue);
}
