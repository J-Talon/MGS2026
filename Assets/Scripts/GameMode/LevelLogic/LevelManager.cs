// Nov 29: Wilson
// This manager is pretty simple for now

//Dec 12
//Talon: Refactors

/*
Level creating tutorial!!

How to create a level:
1. Create either a scriptable object, or a file containing wave level data
If creating a scriptable object, have it inherit from ILevelConfiguration and skip step 2.
(See the Level1 scriptable object in  LevelLogic/Config/Level1.cs)

2. Load the data into an ILevelConfiguration object
If loading from file, this is where you need to parse the data from Json etc, and map it into C#


3. Pass the configuration object into the level manager and start the level
The level manager will attempt to build the configuration object.
If it is unable to, it will return false when trying to start the level
*/


namespace GameMode.LevelLogic
{
    public class LevelManager
    {

        // Singleton instance
        private static LevelManager _instance = null;


        private Level _loadedLevel = null;

        public static LevelManager GetInstance()
        {
            if (_instance == null)
                _instance = new LevelManager();

            return _instance;
        }

        private LevelManager() { }


        //@author Wilson
        //Modified by Talon
        public bool LoadAndStart(ILevelConfiguration configuration) {
            if (_loadedLevel != null) {
                _loadedLevel.End();
            }

            _loadedLevel = configuration.Build();
            
            if (_loadedLevel == null)
                return false;
            
            _loadedLevel.Start();
            return true;
        }


        
        
        public void Tick() {
            if (_loadedLevel != null)
                _loadedLevel.Tick();
        }
    }
}