using UnityEngine;

/// <summary>
/// A group of settings for <c>SpellActionHighlight.cs</c>.
/// </summary>
/// <remarks>Author: Daniel (devlenko)</remarks>
public class HighlightSettings : ISpellActionSettings
{
    public ExplosionHighlight ExplosionHighlight { get; }
    public bool IsStartAtPlayer { get; }    // Determines if the highlights start from the player; uses the crosshair otherwise

    public HighlightSettings(ExplosionHighlight explosionHighlight, bool isStartAtPlayer = false)
    {
        ExplosionHighlight = explosionHighlight;
        IsStartAtPlayer = isStartAtPlayer;
    }

    public SpellAction CreateAction()
    {
        return new SpellActionHighlight(this);
    }
}