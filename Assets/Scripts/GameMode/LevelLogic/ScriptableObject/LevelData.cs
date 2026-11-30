// Nov 29: Wilson
// Pretty self explanatory I hope

using System.Collections.Generic;
using Gameplay.Wave;
using UnityEngine;

// So it shows up in the Unity asset menu (wow)
[CreateAssetMenu(fileName = "NewLevelData", menuName = "ScriptableObjects/Level/LevelData")]
public class LevelData : ScriptableObject
{
    public Vector2Int playerSpawnPoint;
    [SerializeReference] public List<Wave> waves = new List<Wave>();
}
