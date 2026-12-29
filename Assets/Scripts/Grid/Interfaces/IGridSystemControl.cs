// Authors: [Jacky, Jeremy, Mark]
//edited by Jordan - Dec 24, 2025

using System;
using Grid;
using UnityEngine;
using Entities.Unit;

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

    //push unit. Added as a helper here so it can be used in the SpellActionRetreat.cs code (unless im being dumb and there was a better way)
    bool PushUnit(EntityUnit unit, Vector2Int targetPosition, Vector2Int direction);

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

/*
Changelog

///
Jordan - Dec 24, 2026

added support for the PushUnit() to be used in SpellActionRetreat.cs
*/
