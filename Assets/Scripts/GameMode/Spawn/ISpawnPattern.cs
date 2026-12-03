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
        
    }
}