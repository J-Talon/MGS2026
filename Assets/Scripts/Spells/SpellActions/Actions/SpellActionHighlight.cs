using System.Threading;
using UnityEngine;

/// <summary>
/// Instantiates a pattern of explosion highlight VFX that fires immediately.
/// </summary>
/// <remarks>Author: Daniel (devlenko)</remarks>
public class SpellActionHighlight : SpellAction
{
    private readonly ExplosionHighlight _explosionHighlight;
    private readonly bool _isStartAtPlayer;
    private CancellationTokenSource cts = new();

    public SpellActionHighlight(HighlightSettings highlightSettings)
    {
        _explosionHighlight = highlightSettings.ExplosionHighlight;
        _isStartAtPlayer = highlightSettings.IsStartAtPlayer;
    }

    public override void OnPerformAction()
    {
        castingData.targetGrid = _isStartAtPlayer ? castingData.casterGrid : castingData.target();
        _explosionHighlight.SpawnHighlights(castingData, cts);
        EndAction();
    }

    public void StopHighlights()
    {
        cts.Cancel();
        cts.Dispose();
        cts = new();
    }
}
