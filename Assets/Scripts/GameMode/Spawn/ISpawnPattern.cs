using System.Collections.Generic;
using Entities.Abstract;
using Grid;
using JetBrains.Annotations;

namespace GameMode.Spawn
{
    //todo put into same folder as level stuff
    public interface ISpawnPattern
    {
        [CanBeNull]
        public abstract GridCell NextPosition();

        public abstract EntityType GetEntityType();
        
        
        //Returns a list of grid cells that are not occupied on the farthest row of the enemy grid area
        //return null if there are no positions 
        [CanBeNull]
        public List<GridCell> BackColPositions(GridState state)
        {
            return null;
        }
        
        [CanBeNull]
        public List<GridCell> FrontColPositions(GridState state)
        {
            return null;
        }

        
        [CanBeNull]
        public GridCell RandomEnemyPosition(GridState state)
        {
            return null;
        }

        [CanBeNull]
        public GridCell RandomFriendlyPosition(GridState state)
        {
            return null;
        }



    }
    
    
    
}