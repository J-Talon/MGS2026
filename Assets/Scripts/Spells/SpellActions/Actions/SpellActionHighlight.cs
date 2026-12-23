using UnityEngine;

/// <summary>
/// Instantiates a pattern of explosion highlight VFX that fires immediately.
/// </summary>
/// <remarks>Author: Daniel (devlenko)</remarks>
public class SpellActionHighlight : SpellAction
{
    private readonly ExplosionHighlight _explosionHighlight;
    private readonly bool _isStartAtPlayer;

    public SpellActionHighlight(HighlightSettings highlightSettings)
    {
        _explosionHighlight = highlightSettings.ExplosionHighlight;
        _isStartAtPlayer = highlightSettings.IsStartAtPlayer;
    }

    public override void OnPerformAction()
    {
        castingData.targetGrid = _isStartAtPlayer ? castingData.casterGrid : castingData.target();
        _explosionHighlight.SpawnHighlights(castingData);
        EndAction();
    }
}
