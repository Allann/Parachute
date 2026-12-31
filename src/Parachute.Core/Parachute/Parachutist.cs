namespace Parachute.Core;

public sealed class Parachutist
{
    private int _snagTicksLeft;

    internal Parachutist(int id, Lane lane, int snagTicks)
    {
        Id = id;
        Lane = lane;
        IsHeadingThroughTree = snagTicks > 0;
        _snagTicksLeft = snagTicks;
    }

    public int Id { get; }
    public Lane Lane { get; }

    /// <summary>Whole steps fallen so far. Zero means just out of the helicopter.</summary>
    public int StepsFallen { get; private set; }

    /// <summary>True for the whole fall if the palm tree is in the way, even once free of it.</summary>
    public bool IsHeadingThroughTree { get; }

    public bool IsSnagged { get; private set; }

    internal bool IsReadyToDropFromTree => IsSnagged && _snagTicksLeft <= 0;

    internal void RunTick(int snagStep)
    {
        if (IsSnagged)
        {
            _snagTicksLeft--;
            return;
        }

        StepsFallen++;
        IsSnagged = IsHeadingThroughTree && StepsFallen == snagStep;
    }

    internal void DropFromTree() => IsSnagged = false;
}
