using Entities.Abstract;
using JetBrains.Annotations;

namespace GameMode.Spawn
{
    public interface ISpawner
    {
        public abstract int MaxEntities();

        public abstract int CurrentEntities();
        
        public abstract void SetSpawnPattern(ISpawnPattern spawnPattern);

        [CanBeNull]
        public abstract Entity SpawnNext();
        
    }
}