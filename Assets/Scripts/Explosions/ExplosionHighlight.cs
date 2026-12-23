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
    private static readonly bool _debugLogAllHighlights = true;

    private float durationSeconds;
    private SpellShape areaShape;
    private int areaSize;

    public ExplosionHighlight(float durationSeconds, SpellShape areaShape, int areaSize)
    {
        this.durationSeconds = durationSeconds;
        this.areaShape = areaShape;
        this.areaSize = areaSize;
    }

    public async void SpawnHighlights(SpellCastingData castingData)
    {
        List<VisualEffect> highlights = new();
        ExplosionPattern pattern = areaShape(castingData.direction, areaSize);

        foreach (GridCell cell in pattern.GetGridCells(castingData.targetGrid))
        {
            // If a highlight already occupies the current position, remove it
            GetAllExplosionHighlights().Find(h => h.GetPosition() == cell.GetCellPosition())?.Stop();

            highlights.Add(VFXType.ExplosionHighlight.Create(cell.GetCellPosition()));
        }

        if (_debugLogAllHighlights) Debug.Log($"Explosion Highlights: {GetAllExplosionHighlights().Count}");

        await Task.Delay((int)(durationSeconds * 1000));
        
        // Highlights may have been destroyed before they could finish, so check to prevent a NullReferenceException
        highlights.FindAll(h => GetAllExplosionHighlights().Contains(h))
                  .ForEach(h => h.Stop());
    }

    private List<VisualEffect> GetAllExplosionHighlights()
    {
        return VisualEffectsManager.GetInstance().GetAllByPath(VFXType.ExplosionHighlight.GetAssetPath());
    }
}