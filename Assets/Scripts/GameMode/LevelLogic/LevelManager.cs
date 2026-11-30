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

public class LevelManager
{
    private Level loadedLevel;

    // Singleton instance
    private static LevelManager instance = null;

    public static LevelManager GetInstance()
    {
        if (instance == null)
            instance = new LevelManager();

        return instance;
    }

    public LevelManager()
    {
        loadedLevel = null;
    }

    public void LoadAndStart(Level level)
    {
        if (loadedLevel != null)
        {
            loadedLevel.End();
        }
        loadedLevel = level;
        loadedLevel.Start();
    }
}