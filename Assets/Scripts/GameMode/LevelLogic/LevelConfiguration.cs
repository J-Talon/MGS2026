// Nov 29: Wilson
// Pretty self explanatory I hope

namespace GameMode.LevelLogic
{
    public interface ILevelConfiguration {
        
        public abstract int LevelId();
        
        public abstract Level Build();

        public abstract string LevelDisplayName();

    }
}
