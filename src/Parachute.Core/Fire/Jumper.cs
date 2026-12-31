namespace Parachute.Core;

public sealed class Jumper
{
    private const int BouncesNeeded = 3;

    internal Jumper(int id, Floor floor)
    {
        Id = id;
        Floor = floor;
    }

    public int Id { get; }
    public Floor Floor { get; }

    /// <summary>How many times the net has caught them. They move one lane to the right each time.</summary>
    public int Bounces { get; private set; }

    /// <summary>Whole steps since they jumped or last bounced.</summary>
    public int StepsIntoArc { get; private set; }

    /// <summary>True after the last bounce, when nothing more can go wrong.</summary>
    public bool IsHeadingForAmbulance => Bounces == BouncesNeeded;

    /// <summary>Where the net has to be next. Has no meaning once heading for the ambulance.</summary>
    public Lane NextLane => (Lane)Bounces;

    internal void RunTick() => StepsIntoArc++;

    internal void Bounce()
    {
        Bounces++;
        StepsIntoArc = 0;
    }

    /// <summary>Every landing still to come, and how many ticks away each one is.</summary>
    internal IEnumerable<(Lane Lane, int Ticks)> GetLandings(FireRules rules)
    {
        var ticks = -StepsIntoArc;
        for (var bounces = Bounces; bounces < BouncesNeeded; bounces++)
        {
            ticks += rules.GetArcSteps(Floor, bounces);
            yield return ((Lane)bounces, ticks);
        }
    }
}
