// Authors: [Jacky, Jeremy, Mark]

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Grid
{
    /// <summary>
    /// Runtime data of the grid system: bounds, territory border and the cells themselves.
    /// Shared between GridManager (reads it to render and answer queries) and GridManipulator (changes it).
    /// Holds no logic of its own.
    /// </summary>
    public class GridState
    {
        /// <summary>
        /// Runtime bounds of the grid (inclusive). Copied from the level data on startup so that
        /// adding/removing columns and rows at runtime never modifies the ScriptableObject asset.
        /// </summary>
        public int xMin, xMax, yMin, yMax;

        /// <summary>
        /// The bordering column of control (W.R.T player).
        /// Column x is friendly if x <= meridian. meridian == XMin - 1 means no friendly columns.
        /// </summary>
        public int meridian;

        //Column configuration for 
        // the ends of the player and enemy columns
        public CellData endColumnConfiguration = null;
        

        /// <summary>
        /// 
        /// </summary>
        public int PlayerCaptureLimit {
            get
            {
                if (endColumnConfiguration == null)
                    return xMax;
                
                return endColumnConfiguration.GetCellType() == CellType.Immutable
                    ? Math.Max(xMax - endColumnConfiguration.GetCols(), 0)
                    : xMax;
            }
        }


        public CellType ComputeColumnType(int x)
        {
            if (endColumnConfiguration == null) 
                return CellType.Regular;

            int lowerBound = endColumnConfiguration.GetCols() + xMin;
            int upperBound = Math.Max(xMax - endColumnConfiguration.GetCols(), 0);
            
            if (x < lowerBound || x > upperBound)
                return endColumnConfiguration.GetCellType();
            
            return CellType.Regular;
        }

        /// <summary>
        /// Every cell in the grid, keyed by its grid coordinate
        /// </summary>
        public readonly Dictionary<Vector2Int, GridCell> Cells = new Dictionary<Vector2Int, GridCell>();
   
        public readonly Dictionary<int, GridColumnDecorator> CellColumns = new Dictionary<int, GridColumnDecorator>();
    }
}
