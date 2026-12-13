// Nov 29: Wilson
// This manager is pretty simple for now

/*
Level creating tutorial!!

How to create a level:
1. Create a list of waves
    List<wave> waves = new();
    waves.Add(wave1);
    waves.Add(wave2);

2. Create the level
    LevelData testLevelData = new LevelData(VECTOR2INT player_postion ,waves);
    Level testLevel = new Level(testLevelData);

    player_postion is where the player spawns.

3. Start the level!
    play from the level manager
    ex:
        levelManager = LevelManager.GetInstance();
        levelManager.LoadAndStart(testLevel);
*/

using System.Collections.Generic;

namespace GameMode.LevelLogic
{
    public class LevelManager
    {
        private Dictionary<string, Level> _levels;

        // Singleton instance
        private static LevelManager _instance = null;

        public static LevelManager GetInstance()
        {
            if (_instance == null)
                _instance = new LevelManager();

            return _instance;
        }

        private LevelManager() {
            this._levels = new Dictionary<string, Level>();
        }
        
        
        

        //the whole point of a singleton is to have a private constructor
        // public LevelManager()
        // {
        //     loadedLevel = null;
        // }
        



    }
}