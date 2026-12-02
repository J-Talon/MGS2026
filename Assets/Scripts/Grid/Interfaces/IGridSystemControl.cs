// Authors: [Jacky, Jeremy, Mark]

using System;
using Grid;
using UnityEngine;

/// <summary>
/// Which horizontal edge of the grid a column operation applies to.
/// Left is the friendly home side, right is the enemy home side.
/// </summary>
public enum GridSide
{
    Left,
    Right,
}

/// <summary>
/// Which vertical edge of the grid a row operation applies to.
/// </summary>
public enum GridRowSide
{
    Top,
    Bottom
}


public interface IGridSystemControl
{
    
    
    bool AdvanceTerritory(bool friendly, int columns);

    
    //advances territory by 1 column respecting chaining grid types
    bool RespectfulAdvanceTerritory(bool friendly);

    /// <summary>
    /// Add a new column to the grid.
    /// </summary>
    void AddGridColumn(GridSide side, int terraformCost, CellType cellType);

    /// <summary>
    /// Remove a column from the grid.
    /// </summary>
    /// <param name="side">The side of the grid to remove the column from.</param>
    bool RemoveGridColumn(GridSide side);

    /// <summary>
    /// Add a new row to the grid.
    /// </summary>
    /// <param name="side">The side of the grid to add the row to.</param>
    void AddGridRow(GridRowSide side);

    /// <summary>
    /// Remove a row from the grid.
    /// </summary>
    /// <param name="side">The side of the grid to remove the row from.</param>
    bool RemoveGridRow(GridRowSide side);
}
