// Nov 29: Wilson
// Pretty self explanatory I hope

using System.Collections.Generic;
using Gameplay.Wave;
using UnityEngine;

public class LevelData
{
    public Vector2Int playerSpawnPoint;
    public List<Wave> waves = new List<Wave>();

    public LevelData(Vector2Int playerSpawnPoint, List<Wave> waves)
    {
        this.playerSpawnPoint = playerSpawnPoint;
        this.waves = waves;
    }
}
