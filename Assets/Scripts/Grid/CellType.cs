/*
 * @author Talon J
 */

using UnityEngine;

namespace Grid
{
    public enum CellType {
        Regular = 10,
        Chaining = 50,
        Immutable = -1
    }


    public class CellData
    {
        private int _cols;
        private CellType _cellType;

        public CellData(int cols, CellType type)
        {
            _cols = cols;
            _cellType = type;
        }

        public int GetCols()
        {
            return _cols;
        }

        public CellType GetCellType() {
            return _cellType;
        }
    }
    
}