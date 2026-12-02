// Authors: [Jacky, Jeremy, Mark]

using Grid;
using UnityEngine;

/// <summary>
/// This scriptable object holds the configuration data for the grid manager, including grid size, starting friendly columns, and bounding box limits.
/// </summary>
[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Grid/GridManagerLevelData", order = 1)]
public class GridManagerLevelData : ScriptableObject
{
    // Cell configuration and state
    public Vector2Int gridSize;

    /// <summary>
    /// initial ratio of column territory per player
    /// </summary>
    public int startingFriendlyColumns = 4;

    /// <summary>
    /// number of rightmost columns that always belong to the enemy and can never be captured
    /// </summary>
    public int uncapturableColumns = 2;
    
    //configuration for ending columns of terraforming
    //Immutable currently doesn't apply on player columns because of legacy code
    //will fix in the future if needed - Talon
    public CellData endingColumns = new CellData(2,CellType.Chaining);
    

    // Bounding box for grid cells to explicitly define the grid area.
    // This is useful for future considerations, such as extending the grid on the negative x-axis.
    public int xBoundingBoxMin = 0;
    public int xBoundingBoxMax;
    public int yBoundingBoxMin = 0;
    public int yBoundingBoxMax;
    
    
    
    private void OnValidate()
    {
        // Ensure that the bounding box values are consistent with the grid size.
        xBoundingBoxMax = gridSize.x - 1;
        yBoundingBoxMax = gridSize.y - 1;
    }
}