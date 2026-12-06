// Nov 29: Wilson
// Pretty self explanatory I hope

using System.Collections.Generic;
using Gameplay.Wave;
using UnityEngine;


//can we change this a tad? I have an idea with SOs. -Talon
public class LevelData
{
    public Vector2Int playerSpawnPoint;
    public List<Wave> waves = new List<Wave>();
    public int chlorophyll;

    public LevelData(Vector2Int playerSpawnPoint, int concurrentChlorophyll, List<Wave> waves)
    {
        this.chlorophyll = concurrentChlorophyll;
        this.playerSpawnPoint = playerSpawnPoint;
        this.waves = waves;
    }
}
