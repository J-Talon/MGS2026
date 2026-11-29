/*
 * @author Talon J
 */


namespace Grid
{
    //cell types
    //immutable = non terraformable under any circumstances
    //chaining -> use to satisfy game design's "terraforming x columns at once"
    //regular -> no special effec
    public enum CellType {
        Regular = 10,
        Chaining = 50,
        Immutable = -1
    }
    
    /*
     * Used to store the cell configuration in the level data scriptable object
     */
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