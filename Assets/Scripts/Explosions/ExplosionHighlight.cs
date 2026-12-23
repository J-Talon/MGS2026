using System.Collections.Generic;
using System.Threading.Tasks;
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
    private float durationSeconds;
    private SpellShape areaShape;
    private int areaSize;
    private List<VisualEffect> highlights;

    public ExplosionHighlight(float durationSeconds, SpellShape areaShape, int areaSize)
    {
        this.durationSeconds = durationSeconds;
        this.areaShape = areaShape;
        this.areaSize = areaSize;
        highlights = new();
    }

    public async void SpawnHighlights(SpellCastingData castingData)
    {
        ExplosionPattern pattern = areaShape(castingData.direction, areaSize);

        // TODO: remove highlights that already occupy the pattern's cells
        foreach (GridCell cell in pattern.GetGridCells(castingData.targetGrid))
            highlights.Add(VFXType.ExplosionHighlight.Create(cell.GetCellPosition()));

        await Task.Delay((int)(durationSeconds * 1000));
        
        // TODO: update to handle already removed vfx
        foreach (VisualEffect highlight in highlights)
            highlight.Stop();
        highlights.Clear();
    }
}