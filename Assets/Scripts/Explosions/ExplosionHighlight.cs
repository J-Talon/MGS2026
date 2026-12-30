using System;
using System.Collections.Generic;
using System.Threading;
using Explosions;
using FX.VFX.Base;
using Grid;
using UnityEngine;

/// <summary>
/// Creates a pattern of explosion highlight VFX on the grid.
/// </summary>
/// <remarks>Author: Daniel (devlenko)</remarks>
public class ExplosionHighlight
{
    private static readonly bool _debugLogVisibleHighlights = true;

    private float durationSeconds;
    private SpellShape areaShape;
    private int areaSize;

    public ExplosionHighlight(float durationSeconds, SpellShape areaShape, int areaSize)
    {
        this.durationSeconds = durationSeconds;
        this.areaShape = areaShape;
        this.areaSize = areaSize;
    }

    public async void SpawnHighlights(SpellCastingData castingData, CancellationTokenSource cts)
    {
        List<VisualEffect> highlights = new();
        List<VisualEffect> hiddenHighlights = new();
        ExplosionPattern pattern = areaShape(castingData.direction, areaSize);

        foreach (GridCell cell in pattern.GetGridCells(castingData.targetGrid))
        {
            // If a highlight already occupies the current position, hide it
            List<VisualEffect> overlapped = GetAllExplosionHighlights().FindAll(h => h.GetPosition() == cell.GetCellPosition());
            overlapped.ForEach(h => {
                if (h != null) h.GetComponent<Renderer>().enabled = false; });
            hiddenHighlights.AddRange(overlapped);

            highlights.Add(VFXType.ExplosionHighlight.Create(cell.GetCellPosition()));
        }

        if (_debugLogVisibleHighlights)
        {
            int visible = GetAllExplosionHighlights().FindAll(h => h.GetComponent<Renderer>().enabled).Count;
            Debug.Log($"Visible Highlights: {visible}");
        }

        try { await Awaitable.WaitForSecondsAsync(durationSeconds, cts.Token); }
        catch (OperationCanceledException) {}
        
        highlights.ForEach(h => h.Stop());

        // If a hidden highlight still exists, show it again
        hiddenHighlights.FindAll(h => GetAllExplosionHighlights().Contains(h))
                        .ForEach(h => h.GetComponent<Renderer>().enabled = true);
    }

    private List<VisualEffect> GetAllExplosionHighlights()
    {
        return VisualEffectsManager.GetInstance().GetAllByPath(VFXType.ExplosionHighlight.GetAssetPath());
    }
}