using Godot;

namespace Parachute.Game;

/// <summary>Plays the beeps. To change one, replace its .wav file in the sounds folder.</summary>
public partial class SoundEffects : Node
{
    private const int MasterBus = 0;

    [Export] public required AudioStreamPlayer Step { get; set; }
    [Export] public required AudioStreamPlayer Catch { get; set; }
    [Export] public required AudioStreamPlayer Bounce { get; set; }
    [Export] public required AudioStreamPlayer Miss { get; set; }
    [Export] public required AudioStreamPlayer GameOver { get; set; }

    public void PlayStep() => Step.Play();

    public void PlayCatch() => Catch.Play();

    /// <summary>A lower version of the catch sound, for when someone is safe but not saved yet.</summary>
    public void PlayBounce() => Bounce.Play();

    public void PlayMiss() => Miss.Play();

    public void PlayGameOver()
    {
        // The last miss is what ends the game, so its sound has only just started.
        Miss.Stop();
        GameOver.Play();
    }

    /// <summary>Affects every scene, so it works on the title screen too.</summary>
    public static void ToggleMute() => AudioServer.SetBusMute(MasterBus, !AudioServer.IsBusMute(MasterBus));
}
