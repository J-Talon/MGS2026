// Authors: [Jacky, Jeremy, Mark]
//edited by Jordan - Dec 24, 2026

using System;
using System.Collections.Generic;
using System.Data;
using Entities.Abstract;
using Entities.Collectable.Base;
using Entities.Unit;
using Event;
using GameMode.Core;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Grid
{
    /// <summary>
    /// Handles every change to the grid after it is created: territory control and adding/removing columns and rows.
    /// Instantiated as a base C# class by the grid manager on startup.
    ///
    /// Knows nothing about rendering; raises Changed after every operation so the grid manager can redraw.
    /// </summary>
    public class GridManipulator : IGridSystemControl
    {
        readonly GridState _state;
        readonly GridCell _cellPrefab;
        readonly Transform _cellContainer;

        //use the event system API we have
        // public event Action Changed;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="state">grid data this manipulator changes</param>
        /// <param name="cellPrefab">prefab cloned for every new cell</param>
        /// <param name="cellContainer">parent of every cell in the hierarchy</param>
        public GridManipulator(GridState state, GridCell cellPrefab, Transform cellContainer)
        {
            this._state = state;
            this._cellPrefab = cellPrefab;
            this._cellContainer = cellContainer;
        }

        /// <summary>
        /// Set the starting bounds and territory from the level data and create every cell
        /// </summary>
        /// <param name="levelData">grid specific level data</param>
        public void Build(GridManagerLevelData levelData)
        {
            _state.xMin = levelData.xBoundingBoxMin;
            _state.xMax = _state.xMin + levelData.gridSize.x - 1; //-1 cause of 0 indexing
            _state.yMin = levelData.yBoundingBoxMin;
            _state.yMax = _state.yMin + levelData.gridSize.y - 1;
            _state.endColumnConfiguration = levelData.endingColumns;

            _state.meridian = ClampBorder(_state.xMin + levelData.startingFriendlyColumns - 1); //-1 cause of 0 indexing

            for (int x = _state.xMin; x <= _state.xMax; x++)
            {
                CellType cellType = _state.ComputeColumnType(x);
                CreateColumn(x, (int)cellType, cellType);
            }

            this.Redraw();
        }


        /**
         * @Author Marky
         *  Modified by Talon
         * Changes control of a number of columns up to limits specified by level data
         * Calls events after changing columns
         *
         */
        public bool AdvanceTerritory(bool friendly, int columns)
        {
            int index = 0;
            while (index < columns)
            {
                index++;
                int? result = this.AdvanceTerritory(friendly);
                if (!result.HasValue) break;
            }

            Redraw();
            return index >= columns;
        }


        /**
         * @Author Talon J
         * Advance territory by 1 column
         * Returns the column that was terraformed, or null if none
         */
        public int? AdvanceTerritory(bool friendly)
        {
            if (_state.meridian < _state.xMin && !friendly)
                return null;

            if (_state.meridian >= _state.xMax && friendly)
                return null;


            int nextX = friendly ? _state.meridian + 1 : _state.meridian;


            GridColumnDecorator nextColumn = _state.CellColumns.GetValueOrDefault(nextX, null);
            if (nextColumn == null)
                throw new InvalidConstraintException("[GridManipulator] Tried to advance territory but column " +
                                                     nextX + " does not exist!");

            if (nextColumn.GetCellType() == CellType.Immutable)
                return null;

            if (friendly)
            {
                _state.meridian++;
                SetColumnOwnership(nextX, true);
                GameplayEvents.Grid.GridTerraformEvent.CallEvent((_state.meridian, _state.meridian, true));
                return _state.meridian;
            }

            int currentMeridian = _state.meridian;
            SetColumnOwnership(nextX, false);
            _state.meridian--;
            GameplayEvents.Grid.GridTerraformEvent.CallEvent((currentMeridian, _state.meridian, false));
            return nextX;
        }


        
        
        /*
         *
         * direction: direction of terraform (left (-1) or right (1))
         * 
         * performs pre-terraform actions
         * return: whether the terraform should be cancelled 
         */
        private bool PreTerraformActions(int direction, GridColumnDecorator nextColumn)
        {
           List<GridCell> cells = GridHelper.OccupiedColCells(nextColumn.GetXIndex());
           bool cancel = false;

           List<EntityUnit> affected = new List<EntityUnit>();
           foreach (GridCell cell in cells) {
               EntityUnit unit = cell.OccupiedUnit;
               if (unit == null) continue; //technically shouldn't happen

               cancel = cancel || unit.BlocksTerraform();
               affected.Add(unit);
           }

           if (cancel)
               return true;
           
           
           foreach (EntityUnit unit in affected) {
               unit.PushReaction(new Vector2Int(direction, 0));
           }

           return false;
        }


        /**
         * @author Talon J
         * Advances territory by 1 column, respecting chaining rules for cell types
         * calls events for every column terraformed
         * return: whether at least 1 column was terraformed
         */
        public bool RespectfulAdvanceTerritory(bool friendly)
        {
            GridColumnDecorator decorator = null;
            int? terraformedColumn = null;
            int iters = 0;
            int dir = friendly ? 1 : -1;
            
            do
            {
                
                
                int next = friendly ? _state.meridian + 1 : _state.meridian;
                GridColumnDecorator nextColumn = _state.CellColumns.GetValueOrDefault(next, null);
                if (nextColumn == null) break;
                
                if (iters > 0 && nextColumn.GetCellType() != CellType.Chaining) break;

                bool cancel = PreTerraformActions(dir, nextColumn);
                if (cancel) {
                    break;
                }

                terraformedColumn = AdvanceTerritory(friendly);
                if (terraformedColumn == null) break;

                ClearTerraformedColumn(terraformedColumn.Value, friendly);

                decorator = _state.CellColumns.GetValueOrDefault(terraformedColumn.Value, null);

                if (decorator == null) break;

                if (decorator.GetCellType() != CellType.Chaining) break;
                iters++;
            } while (true);

            Redraw();
            return iters > 0;
        }

        /// <summary>
        /// Clears column x after it is terraformed to newOwnerFriendly:
        /// collectables and the losing side's non-player units are despawned.
        /// </summary>
        private void ClearTerraformedColumn(int x, bool newOwnerFriendly)
        {
            // Iterate each cell in column
            for (int y = _state.yMin; y <= _state.yMax; y++)
            {
                // Get cell
                Vector2Int position = new Vector2Int(x, y);
                GridCell cell = _state.Cells[position];

                // Despawn any collectibles
                CollectableEntity collectable = cell.OccupiedCollectable;
                if (collectable) collectable.Despawn(); // also clears cell.OccupiedCollectable

                // If on the same team, continue
                EntityUnit unit = cell.OccupiedUnit;
                if (!unit || unit.GetIsFriendly() == newOwnerFriendly) continue;

                
                
                /*
                 * This is sorta overriden by the push reaction of entities, but the finish retreat function from the dash spell is required for full
                 * functionality
                 *
                 * - Talon J
                 *
                 * 
                 */
                
                
             //   If you want the enemies to get killed on terraform, then uncomment this and comment out all the code below

                // If player then push left
                
                if (EntityType.Player.Equals(unit.GetEntityType()))
                {
                    if (!PushUnit(unit, position + Vector2Int.left, Vector2Int.left))
                        Debug.LogWarning("[GridManipulator] No room to push unit off terraformed column " + x);
                
                    continue;
                }
                
                // Handle all other units. EntityUnit.Despawn frees the cell
                
                unit.Despawn();

                //-------------------------------------------------------------------------------
                
                
                //if player then push left
                //if bad guy, push right
                // Vector2Int pushDirection;
                //
                // if (newOwnerFriendly == true)
                // {
                //     pushDirection = Vector2Int.right;
                // }
                //
                // else
                // {
                //     pushDirection = Vector2Int.left;
                // }
                //
                // if (unit.GetEntityType().GetEntityClassification() == EntityClassification.Unit)
                // {
                //     if (!PushUnit(unit, position + pushDirection, pushDirection))
                //         Debug.LogWarning("[GridManipulator] No room to push unit off terraformed column " + x);
                //
                //     continue;
                // }
                //
                // // Handle all other units. EntityUnit.Despawn frees the cell
                //
                // unit.Despawn();
            }
        }

        
        //todo clean PushUnit, MakeRoom, FindPushTarget into more organized logic
        /*
         * Currently there's 2 things:
         *  - spell action retreat
         *  - EntityUnit.PushReaction()
         *
         *  which are modifying the push actions
         *  PushReaction is called before a column is terraformed
         *
         *  whereas SpellActionRetreat runs logic potentially AFTER the column is terraformed
         *
         *  It is the case currently that both are needed, but maybe we can fix this in the future.
         * 
         *  PushReaction is needed for the boss logic.
         *  SpellActionRetreat is needed to make the dash work properly.
         *
         *
         * This doesn't sit easy with me - TJ
         */
        
        /// <summary>
        /// Moves a player off a terraformed column into the column to its left.
        /// Tries the player's own row first, then rows above/below in order of distance.
        /// Returns false only if every row is full of players all the way to the grid edge.
        ///<br></br>Same for bad guys, but opposite direction
        /// </summary>
        /// 
        public bool PushUnit(EntityUnit unit, Vector2Int targetPosition, Vector2Int direction) {
            Vector2Int unitPosition = Vector2Int.RoundToInt(unit.GetPosition());
            foreach (int y in RowsByDistance(targetPosition.y))
            {
                
             //shouldn't be eeded because in dash spell, pushreaction is called   - Talon
             // Also I think my N key needs a ew switch 0.o
             //   if (!MakeRoom(targetPosition.x, y, direction)) continue;
             
             
                unit.ForceMoveUnitSnappy(new Vector2Int(targetPosition.x, y) - unitPosition);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Frees cell (x, y): players from x leftward are shifted left one cell,
        /// and the first non-player unit in the way is despawned.
        /// Returns false if the row is players all the way to the grid edge.
        ///<br></br>Same for bad guys, but opposite direction
        /// </summary>
        public bool MakeRoom(int targetColumn, int row, Vector2Int direction)
        
        {
            int? freeColumn = FindPushTarget(targetColumn, row, direction.x);
            if (freeColumn == null) return false;

            EntityUnit blocker = _state.Cells[new Vector2Int(freeColumn.Value, row)].OccupiedUnit;
            if (blocker != null) blocker.Despawn();

            //shift the chain of units, starting with the one next to the freed cell
            for (int column = freeColumn.Value - direction.x; column != targetColumn - direction.x; column = column - direction.x)
            {
                EntityUnit occupiedUnit = _state.Cells[new Vector2Int(column, row)].OccupiedUnit;
                if (occupiedUnit != null)
                    occupiedUnit.ForceMoveUnitSnappy(direction);
            }

            return true;
        }

        /// <summary>
        /// Scans row leftward from startColumn for the first cell that is empty or holds a non-player unit.
        /// Returns that column, or null if the row is players all the way to the grid edge.
        ///<br></br>Same for bad guys, but opposite direction 
        /// </summary>
        private int? FindPushTarget(int startColumn, int row, int direction)
        {
            for (int column = startColumn; column >= _state.xMin && column <= _state.xMax; column = column + direction)
            {
                EntityUnit occupant = _state.Cells[new Vector2Int(column, row)].OccupiedUnit;
                if (occupant == null || IsPushable(occupant) == false) return column;
            }

            return null;
        }
        
        
        //this should be moved into the entity classes - TJ
        //checks if the unit is pushable. If pushable, push
        private bool IsPushable(EntityUnit unit)
        {
            if (unit.GetEntityType().GetEntityClassification() == EntityClassification.Unit)
            {
                return true;
            }

            else
            {
                return false;
            }
        }

        /// <summary>
        /// Rows ordered by distance from originRow, nearest first, staying within grid bounds.
        /// At each distance, whether the row above or below comes first is random.
        /// </summary>
        
        
        //I suggest moving this into GridHelper.cs 
        // it's in a weird place curretly: Gamemode/Core/GridHelper.cs
        public IEnumerable<int> RowsByDistance(int originRow)
        {
            yield return originRow;
            int maxDistance = _state.yMax - _state.yMin;
            for (int distance = 1; distance <= maxDistance; distance++)
            {
                int rowAbove = originRow + distance;
                int rowBelow = originRow - distance;

                // Randomize order of top or bottom row
                bool aboveFirst = Random.value < 0.5f;
                int firstRow = aboveFirst ? rowAbove : rowBelow;
                int secondRow = aboveFirst ? rowBelow : rowAbove;

                // Check if row is within bounds
                if (firstRow >= _state.yMin && firstRow <= _state.yMax) yield return firstRow;
                if (secondRow >= _state.yMin && secondRow <= _state.yMax) yield return secondRow;
            }
        }

        /// <summary>
        /// Extend the grid by one column on the given side.
        /// A column added on the right is always enemy (it becomes part of the uncapturable columns).
        /// A column added on the left is friendly if the player owns the current leftmost column,
        /// so friendly territory always stays one contiguous block on the left.
        ///
        /// does NOT update column types to match endpoints - @author Talon
        /// </summary>
        public void AddGridColumn(GridSide side, int terraformCost, CellType cellType)
        {
            if (side == GridSide.Right)
            {
                _state.xMax += 1;
            }
            else
            {
                bool isFriendly = _state.meridian >= _state.xMin; // player owns the current leftmost column
                _state.xMin -= 1;
                if (!isFriendly)
                    _state.meridian = _state.xMin - 1;
            }

            CreateColumn(side == GridSide.Right ? _state.xMax : _state.xMin, terraformCost, cellType);
            GameplayEvents.Grid.GridColumnDimensionUpdateEvent.CallEvent((side, _state));
        }

        /// <summary>
        /// Shrink the grid by one column on the given side. The grid always keeps at least one column.
        /// does NOT update column types to match endpoints - @author Talon
        /// </summary>
        /// <param name="side">Edge of the grid to remove the column from</param>
        public bool RemoveGridColumn(GridSide side)
        {
            if (_state.xMin == _state.xMax)
                return false;


            if (side == GridSide.Right)
            {
                DestroyColumn(_state.xMax);
                _state.xMax -= 1;
            }
            else
            {
                DestroyColumn(_state.xMin);
                _state.xMin += 1;
            }
            // Removing on the right shifts the uncapturable columns left, removing on the left can empty
            // the player's territory; either way the border may need pulling back into range

            EnforceBorderLimits();
            GameplayEvents.Grid.GridColumnDimensionUpdateEvent.CallEvent((side, _state));
            return true;
        }


        /**
         * Updates column types to match rules dictated by the column data
         * @author Talon
         */
        private void UpdateColumnTypes()
        {
            for (int x = _state.xMin; x <= _state.xMax; x++)
            {
                GridColumnDecorator decorator = _state.CellColumns.GetValueOrDefault(x, null);
                if (decorator == null) continue;

                CellType type = _state.ComputeColumnType(x);
                decorator.SetCellType(type);
            }
        }

        /// <summary>
        /// Extend the grid by one row on the given side. Ownership of the new cells follows the current border.
        /// </summary>
        /// <param name="side">Edge of the grid to add the row to</param>
        public void AddGridRow(GridRowSide side)
        {
            if (side == GridRowSide.Top)
            {
                _state.yMax += 1;
                CreateRow(_state.yMax);
            }
            else
            {
                _state.yMin -= 1;
                CreateRow(_state.yMin);
            }

            GameplayEvents.Grid.GridRowDimensionUpdateEvent.CallEvent((side, _state));
        }

        /// <summary>
        /// Shrink the grid by one row on the given side. The grid always keeps at least one row.
        /// </summary>
        /// <param name="side">Edge of the grid to remove the row from</param>
        public bool RemoveGridRow(GridRowSide side)
        {
            if (_state.yMin == _state.yMax)
                return false;

            if (side == GridRowSide.Top)
            {
                DestroyRow(_state.yMax);
                _state.yMax -= 1;
            }
            else
            {
                DestroyRow(_state.yMin);
                _state.yMin += 1;
            }

            GameplayEvents.Grid.GridRowDimensionUpdateEvent.CallEvent((side, _state));
            return true;
        }

        // Instantiate a single grid cell at the given coordinate. Ownership follows the border.
        void CreateCell(int x, int y, GridColumnDecorator decorator)
        {
            // Instantiate a new grid cell at the specified position
            GridCell newCell =
                Object.Instantiate(_cellPrefab, new Vector3(x, y, 0), Quaternion.identity, _cellContainer);
            // Name the cell for easier identification in the hierarchy
            newCell.name = $"GridCell_{x}_{y}";
            Vector2Int position = new Vector2Int(x, y);
            newCell.SetCellPosition(position);
            newCell.SetColumnInfo(decorator);
            newCell.isFriendly = x <= _state.meridian;
            // Store the cell in the grid cells dictionary for easy access later

            // in interest of not rethreading the current architecture
            // columns will act more like markers rather than collections


            _state.Cells[position] = newCell;
        }

        // Destroy a single grid cell at the given coordinate, if it exists
        void DestroyCell(int x, int y)
        {
            Vector2Int coordinate = new Vector2Int(x, y);
            if (_state.Cells.TryGetValue(coordinate, out var cell))
            {
                Object.Destroy(cell.gameObject);
                _state.Cells.Remove(coordinate);
            }
        }


        // Instantiate a full column of grid cells at the given x coordinate
        // DOES NOT SHIFT column data to align with endpoints
        // use AddGridColumn() instead 
        void CreateColumn(int x, int terraformCost, CellType cellType)
        {
            GridColumnDecorator decorator = _state.CellColumns.GetValueOrDefault(x, null);
            if (decorator != null)
                throw new DuplicateNameException("[GridManipulator] Tried to create duplicate column on x coordinate " +
                                                 x);

            decorator = new GridColumnDecorator(x, cellType, terraformCost);
            _state.CellColumns[x] = decorator;

            for (int y = _state.yMin; y <= _state.yMax; y++)
                CreateCell(x, y, decorator);
        }

        // Destroy a full column of grid cells at the given x coordinate
        void DestroyColumn(int x)
        {
            _state.CellColumns.Remove(x);
            for (int y = _state.yMin; y <= _state.yMax; y++)
                DestroyCell(x, y);
        }

        // Instantiate a full row of grid cells at the given y coordinate
        void CreateRow(int y)
        {
            for (int x = _state.xMin; x <= _state.xMax; x++)
                CreateCell(x, y, _state.CellColumns[x]);
        }

        // Destroy a full row of grid cells at the given y coordinate
        void DestroyRow(int y)
        {
            for (int x = _state.xMin; x <= _state.xMax; x++)
                DestroyCell(x, y);
        }

        // Set the ownership of every cell in a column
        /// use AdvanceTerritory() for more advanced behaviour
        void SetColumnOwnership(int x, bool isFriendly)
        {
            for (int y = _state.yMin; y <= _state.yMax; y++)
                _state.Cells[new Vector2Int(x, y)].isFriendly = isFriendly;
        }

        // Keep a border value between "no friendly columns" and the capture limit
        int ClampBorder(int value)
        {
            return Mathf.Max(_state.xMin - 1, Mathf.Min(value, _state.PlayerCaptureLimit));
        }

        // Pull the border back inside the allowed range after the grid changes shape,
        // giving any columns that fall outside it back to the enemy
        void EnforceBorderLimits()
        {
            int clamped = ClampBorder(_state.meridian);
            for (int x = clamped + 1; x <= _state.meridian; x++)
                SetColumnOwnership(x, false);
            _state.meridian = clamped;
        }


        public void Redraw()
        {
            // Iterate through grid cells
            for (int x = _state.xMin; x <= _state.xMax; x++)
            {
                for (int y = _state.yMin; y <= _state.yMax; y++)
                {
                    GridCell cell = _state.Cells[new Vector2Int(x, y)];
                    // Update the texture based on whether the cell is friendly or enemy and if it's offset
                    bool isOffset =
                        ((x + y) & 1) ==
                        1; // Simple checkerboard pattern for offset (& instead of % so negative coordinates work)
                    cell.UpdateTexture(isOffset);
                }
            }
        }
    }
}

/*
Changelog

///
Jordan - Dec 24, 2026

made the push code work for bad guys too (i hope). This means they also dont get killed on player terraform. If you want this back, i left it in, but commented out
also was very lazy with updating the comments, so for now, vice versa for bad guys
*/
