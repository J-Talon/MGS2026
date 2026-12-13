// Nov 29: Wilson
// Pretty self explanatory I hope

using JetBrains.Annotations;

namespace GameMode.LevelLogic
{
    public interface ILevelConfiguration {
        
        public abstract int LevelId();
        
        
        [CanBeNull]
        public abstract Level Build();

        public abstract string LevelDisplayName();

    }
}
