// Nov 29: Wilson
// This manager is pretty simple for now

/*
Level creating tutorial!!

How to create a level:
1. Create the scriptable objects needed

    Waves:
    Assets -> Create -> ScriptableObjects -> Waves -> [NAME OF WAVE]
    I created a standard wave to use. (StandardWave)

        Add:
            LIST OF ENTITIES TO SPAWN:
                EntityTypeName - the type of entity you will be spawning
                TokenCost - the token cost of the entity (you can read about tokens in the GDD or in Wave.cs)
                Weight - weight is the chance the entity will be picked into the list of entities to spawn (chance is weight/TOTAL WEIGHT - the total weight is calculated from the sum of all weights added to a wave)
            int Tokens - Max tokens the wave can spend (you can read about tokens in the GDD or in Wave.cs)

    Level Data:
    Assets -> Create -> ScriptableObjects -> Level -> Level Data

        Add:
            Vector2Int playerSpawnPoint = player spawn point
            LIST OF WAVES TO PLAY:
                Wave - the wave you created before this step

2. Create the level
    ex:
        LevelData testLevelData = Resources.Load<LevelData>("Level/TestLevel/TestLevelData");
        Level testLevel = new Level(testLevelData);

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