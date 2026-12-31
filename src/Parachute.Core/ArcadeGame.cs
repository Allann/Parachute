namespace Parachute.Core;

/// <summary>
/// What all the games share: the clock, the score and the misses, with no knowledge of graphics.
/// Like the originals, the rules only change once per tick. <see cref="TickProgress"/> fills in
/// the time between ticks, which lets a renderer show smooth movement on top of stepped rules.
/// </summary>
public abstract class ArcadeGame(GameRules rules)
{
    private double _secondsIntoTick;
    private bool _hasAnnouncedEnd;

    /// <summary>Raised on every tick that leaves someone on the move. The originals beep on each one.</summary>
    public event Action? StepTaken;

    /// <summary>Raised last, after the game has announced the miss that ended it.</summary>
    public event Action? GameEnded;

    public GameStatus Status { get; private set; } = GameStatus.ReadyToStart;
    public GameMode Mode { get; private set; } = GameMode.GameA;
    public Difficulty Difficulty { get; private set; } = Difficulty.Normal;
    public int Score { get; private set; }
    public int Misses { get; private set; }

    /// <summary>How far through the current tick we are, from 0 to 1.</summary>
    protected double TickProgress => Math.Min(1, _secondsIntoTick / TickSeconds);

    private double TickSeconds => rules.GetTickSeconds(Score, Mode, Difficulty);

    public void Start(GameMode mode, Difficulty difficulty = Difficulty.Normal)
    {
        Mode = mode;
        Difficulty = difficulty;
        _secondsIntoTick = 0;
        _hasAnnouncedEnd = false;
        Score = 0;
        Misses = 0;
        Status = GameStatus.Playing;
        Reset();
    }

    /// <summary>Call once per frame. Runs however many ticks are due, which is usually none.</summary>
    public void Advance(double elapsedSeconds)
    {
        if (Status == GameStatus.Playing) RunDueTicks(elapsedSeconds);

        // Checked here instead of after each tick, because the player's own move can end a game too.
        if (Status == GameStatus.GameOver && !_hasAnnouncedEnd) AnnounceEnd();
    }

    private void RunDueTicks(double elapsedSeconds)
    {
        _secondsIntoTick += elapsedSeconds;
        while (Status == GameStatus.Playing && _secondsIntoTick >= TickSeconds)
        {
            _secondsIntoTick -= TickSeconds;
            RunTick();
        }
    }

    private void AnnounceEnd()
    {
        _hasAnnouncedEnd = true;
        GameEnded?.Invoke();
    }

    /// <summary>Clears away the last game. <see cref="Mode"/> is already set to the new one.</summary>
    protected abstract void Reset();

    /// <summary>Moves everyone one step.</summary>
    protected abstract void RunTick();

    protected void AddPoints(int points)
    {
        var scoreBefore = Score;
        Score += points;

        // Several points at once can jump over a bonus score, which still counts as reaching it.
        if (rules.ScoresThatClearMisses.Any(bonus => scoreBefore < bonus && bonus <= Score)) Misses = 0;
    }

    protected void AddMiss()
    {
        Misses++;
        if (Misses >= rules.MaxMisses) Status = GameStatus.GameOver;
    }

    protected void AnnounceStep() => StepTaken?.Invoke();
}
