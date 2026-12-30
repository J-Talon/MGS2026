using System;
using System.Collections.Generic;

namespace Grid
{
    
    /*
     *Since the handling of grid cells is already deeply engrained into the system
     * It would be very difficult to create a column system which allows the current functionality to continue working as is
     * therefore I am instead using a decorator pattern to handle column info
     * - Talon
     * 
     */
    
    public class GridColumnDecorator
    {
        private int _xIndex;
        private CellType _cellType;
        private int _captureCost;
        private int _occupancy;

        public GridColumnDecorator(int xIndex, CellType cellType, int captureCost) {
            this._xIndex = xIndex;
            this._cellType = cellType;
            this._captureCost = captureCost;
            this._occupancy = 0;
        }


        public int GetXIndex() {
            return _xIndex;
        }

        public CellType GetCellType() {
            return _cellType;
        }

        public int GetCaptureCost() {
            return _captureCost;
        }

        public void SetCaptureCost(int cost) {
            this._captureCost = cost;
        }
        
        public void SetCellType(CellType cellType) {
            this._cellType = cellType;
        }
        
        public int GetOccupancy() {
            return _occupancy;
        }

        public int IncreaseOccupancy() {
            return ++_occupancy;
        }

        public int DecreaseOccupancy() {
            return _occupancy = Math.Max(_occupancy - 1, 0);
            
        }

        public void SetOccupancy(int occupancy) {
            this._occupancy = occupancy;
        }
        

    }
}