namespace Parachute.Core;

/// <summary>Which window of the burning building someone jumps from.</summary>
public enum Floor
{
    Top,

    /// <summary>Only used in Game B. The first landing comes sooner, so there is less warning.</summary>
    Lower,
}
