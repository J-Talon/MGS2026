using System.Collections.Generic;
using Grid;
using JetBrains.Annotations;
using UnityEngine;
using Random = System.Random;


/*
 *@author Talon J
 * Helper class for the grid
 */
namespace GameMode.Core
{
    public static class GridHelper
    {
        
        private static readonly Random Rand = new Random();
        
        
        //returns an array of integers representing a slice of columns in the grid 
        public static int[] ColArray((Vector2Int min, Vector2Int max) bounds)
        {
            // Invalid bounds
            if (bounds.max.x < bounds.min.x) return System.Array.Empty<int>();

            int[] cols = new int[bounds.max.x - bounds.min.x];
            for (int x = bounds.min.x, index = 0; x < bounds.max.x; x++, index ++) {
                cols[index] = x;
            }
            return cols;
        }

        
        
        //return the friendly columns, shuffled
        public static int[] RandomFriendlyCols() {
            GridManager manager = GridManager.instance;
            int[] cols = ColArray(manager.GetFriendlyGridBounds());
            Shuffle(ref cols);
            return cols;
        }


        //return the enemy cols, shuffled
        public static int[] RandomEnemyCols()
        {
            GridManager manager = GridManager.instance;
            int[] cols = ColArray(manager.GetEnemyGridBounds());
            Shuffle(ref cols);
            return cols;
        }
        
        
        

        
        //return all cols shuffled
        public static int[] RandomCols() {
            GridManager manager = GridManager.instance;
            int[] cols = ColArray(manager.GetGridBounds());
            Shuffle(ref cols);
            return cols;
        }


        
        public static void Shuffle(ref int[] values) {
            for (int index = 0; index < values.Length; index++) {
                int temp =  values[index];
                int rand = Rand.Next(values.Length);
                values[index] = values[rand];
                values[rand] = temp;
            }
        }
        
        
        //return occupied cells in a col
        //occupied by entityUnits only
        public static List<GridCell> OccupiedColCells(int xPos)
        {
            GridManager manager = GridManager.instance;
            int rows = manager.NumRows();
            int col = manager.ColIndexOf(xPos);
            List<GridCell> cells = new List<GridCell>();
            
            for (int row = 0; row <= rows; row++) {
                GridCell cell = manager.GetTileByIndex(col, row);

                if (cell == null) continue;

                if (cell.GetIsOccupied())
                    cells.Add(cell);
            }

            return cells;
        }


        public static List<GridCell> ColCells(int xPos) {
            GridManager manager = GridManager.instance;
            int rows = manager.NumRows();
            int col = manager.ColIndexOf(xPos);
            List<GridCell> cells = new List<GridCell>();
            
            for (int row = 0; row <= rows; row++) {
                GridCell cell = manager.GetTileByIndex(col, row);

                if (cell == null) continue;
                cells.Add(cell);
            }

            return cells;
        }


        //x: x coordinate 
        //return cells free of collectables and units
        public static List<GridCell> FreeColCells(int xPos)
        {
            GridManager manager = GridManager.instance;
            int rows = manager.NumRows();
            int col = manager.ColIndexOf(xPos);
            List<GridCell> cells = new List<GridCell>();
            
            for (int row = 0; row <= rows; row++) {
                GridCell cell = manager.GetTileByIndex(col, row);

                if (cell == null) continue;

                if (cell.GetIsOccupied()) continue;
                if (cell.OccupiedCollectable != null) continue;
                
                cells.Add(cell);

            }

            return cells;
        }
        

        //Returns a list of grid cells that are not occupied on the farthest row of the enemy grid area
        //return null if there are no positions 
        [CanBeNull]
        public static List<GridCell> BackColPositions()
        {
            GridManager manager = GridManager.instance;
            (Vector2Int min, Vector2Int max) bounds = manager.GetEnemyGridBounds();
            for (int x = bounds.max.x; x > bounds.min.x; x--) {
               GridColumnDecorator columnInfo = manager.GetColumn(x);

               if (columnInfo == null)  //generally shouldn't happen
                   continue;
               
               
               if (columnInfo.GetOccupancy() >= manager.NumRows())
                   continue;
               
               return FreeColCells(x);
            }

            return null;
        }

        
        
        
        [CanBeNull]
        public static GridCell RandomBackPosition() {
            List<GridCell> cells = BackColPositions();
            if (cells == null || cells.Count == 0) return null;
            GridCell cell = cells[Rand.Next(cells.Count)];
            return cell;
        }



        //Returns a list of grid cells that are not occupied on the front row of the enemy grid area
        //return null if there are no positions 
        [CanBeNull]
        public static List<GridCell> FrontColPositions() {
            GridManager manager = GridManager.instance;
            (Vector2Int min, Vector2Int max) bounds = manager.GetEnemyGridBounds();
            for (int x = bounds.min.x; x < bounds.max.x; x++) {
                GridColumnDecorator columnInfo = manager.GetColumn(x);
                
                if (columnInfo == null)
                    continue;
                
                if (columnInfo.GetOccupancy() >= manager.NumRows())
                    continue;
                
                return FreeColCells(x);
            }
            return null;
        }
        
        
        
        //return: a random unoccupied cell on the enemy grid
        [CanBeNull]
        public static GridCell RandomEnemyPosition()
        {
            GridManager manager = GridManager.instance;
            

            foreach (int index in RandomEnemyCols()) {
                GridColumnDecorator dec = manager.GetColumn(index);

                if (dec == null) 
                    continue;
                
                if (dec.GetOccupancy() >= manager.NumRows()) 
                    continue;

                List<GridCell> cells = FreeColCells(index);
                if (cells.Count == 0) {
                    return null;
                }

                return cells[Rand.Next(cells.Count)];
            }

            return null;
        }

        
        
        //return: a random unoccupied cell on the player grid
        [CanBeNull]
        public static GridCell RandomFriendlyPosition()
        {
            GridManager manager = GridManager.instance;
            
            
            foreach (int index in RandomFriendlyCols()) {
                GridColumnDecorator dec = manager.GetColumn(index);

                if (dec == null) 
                    continue;
                
                if (dec.GetOccupancy() >= manager.NumRows()) 
                    continue;

                List<GridCell> cells = FreeColCells(index);
                if (cells.Count == 0) {
                    return null;
                }

                return cells[Rand.Next(cells.Count)];
            }

            return null;
        }
    }
}