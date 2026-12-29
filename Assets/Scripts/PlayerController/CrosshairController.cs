
using FX.VFX.Base;
using System;
using Grid;
using UnityEngine;

/*
Helps control the player crosshair.

@author Wilson (1oopy)

Edited - Talon

edited by Jordan - Dec 24, 2026

"Siggis - Simple is better"

"Marisa Kirisame - Move and I'll shoot! I messed up. I mean, shoot and I'll move. Right away."
*/
public class CrosshairController
{
    // References
    protected IGridSystemView gridManager;
    protected VisualEffect crosshair;
    protected Transform crosshairTransform;

    public Vector2Int GetPosition() {
        return new Vector2Int((int)crosshairTransform.position.x, (int)crosshairTransform.position.y);
    }

    
    
    // constructor, sets up the crosshair
    public CrosshairController(Vector2 initPosition)
    {
        crosshair = VFXType.PlayerCrosshair.Create(initPosition);

        // Setup crosshair
        crosshairTransform = crosshair.gameObject.transform;
      //  crosshair.Setup(VFXType.GridPersistent, initPosition); // If we spawn the crosshair from the VFX manager we don't need this

        // Set up the gridview
        // We need this so we can only move the crosshair to enemy cells and loop back around.
        gridManager = GridManager.instance;
    }

    
    
    // Moves crosshair left and right
    // If we reach a friendly or null cell, loop back around.
    public void Move(Vector2Int moveDir, Vector2Int playerPos)
    {

        if (moveDir.y != 0) {
            crosshair.SetPosition(crosshairTransform.position.x, playerPos.y);
            return;
        }
        
        Vector2 crosshairPos = new(crosshairTransform.position.x, crosshairTransform.position.y);
        Vector2 newPos = crosshairPos += moveDir;

        GridCell gridCell = gridManager.GetTileAtPosition(Vector2Int.RoundToInt(newPos));

        // If we have reached the end of the enemy grid
        if (gridCell == null || gridCell.isFriendly)
        {
            var enemyBounds = gridManager.GetEnemyGridBounds();

            if (moveDir.x >= 1)
                newPos = new Vector2(enemyBounds.min.x ,newPos.y);
            
            if (moveDir.x <= -1)
                newPos = new Vector2(enemyBounds.max.x ,newPos.y);
        }
        
        crosshair.SetPosition(newPos);
    }

    /// <summary>
    /// Set crosshair vertically to any row. Intended for players that are moved either through input or gameplay events.
    /// </summary>
    public void SetRow(int row)
    {
        crosshair.SetPosition(crosshairTransform.position.x, row);
    }

    /// <summary>
    /// Set crosshair horizontally to any column. Intended for when the reticle is on a column that got player terraformed. Pushes it off player territory and onto enemy terriroty.
    /// </summary>
    public void SetColumn(int column)
    {
        crosshair.SetPosition(column, crosshairTransform.position.y);
    }
}

/*
CHANGELOG
///
Jordan - December 24, 2026
added SetColumn(). Mostly for when player terraforms, but their crosshair was on that terraformed column

*/
