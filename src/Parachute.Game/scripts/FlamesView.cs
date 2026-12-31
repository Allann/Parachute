using Godot;

namespace Parachute.Game;

/// <summary>Makes every child flicker up and down, each at its own pace.</summary>
public partial class FlamesView : Node3D
{
    private const float FlickerSpeed = 7;
    private const float FlickerSize = 0.22f;

    private double _secondsBurning;

    public override void _Process(double delta)
    {
        _secondsBurning += delta;
        var flames = GetChildren().OfType<Node3D>().ToList();
        for (var i = 0; i < flames.Count; i++)
        {
            var flicker = Mathf.Sin((float)_secondsBurning * (FlickerSpeed + i % 3) + i * 2.4f);
            flames[i].Scale = flames[i].Scale with { Y = 1 + FlickerSize * flicker };
        }
    }
}
