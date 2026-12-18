// Author - Wilson -> Nov 15 2026
// Simple spawning.
// Entities are taken out the list one by one like a queue.
// Spawns the entity at a random location that is not currently occupied.

using System;
using Entities.Abstract;
using Entities.Collectable.Base;
using Event;
using GameMode.Core;
using GameMode.WaveController.Abstract;
using Grid;
using UnityEngine;

namespace GameMode.WaveController.WaveTypes {
    
    
    [Obsolete("Define wave stages instead of defining wave subclasses")]
    public class StandardWave /* : GameMode.WaveController.Abstract.Wave*/
    {
        protected IGridSystemView gridManager;

        private int currentDrops = 0;
        // private float lastDropTime = 0;

        // public StandardWave(WeightedRandomEntity catalog, int tokens) : base(catalog, tokens) {
        //     GameplayEvents.EntityEvents.CollectableDespawnEvent.AddEventListener(OnPickupDespawn);
        // }

        // public override (EntityType type, Vector2Int pos) NextEntity()
        // {
        //     // if (spawnList.Count > 0)
        //     // {
        //     //     EntityType lastItem = spawnList[^1];
        //     //     spawnList.RemoveAt(spawnList.Count - 1);
        //     //
        //     //     return (lastItem, GetUnoccupiedEnemyCell().GetCellPosition());
        //     // }
        //     //
        //     return (null, default);
        //     
        // }
        //
        
        //-------------------------------------------------
        //-------------------------------------------------
        
        
        // //I'm just gonna hardcode the chlorophyll generation for now and then come back to it in a near refactor
        // //-Talon
        // //cause I'm borderline shotgun shelling right now with the amount of stuff I've modified for this task
        // //I gotta commit this in before continuing otherwise I'm gonna potentially make some nasty merges
        // public override void Tick() {
        //     const int maxConcurrentDrops = 2;
        //     const float seconds = 8;
        //     
        //     float now = Time.time;
        //
        //     if (now - lastDropTime <= seconds)
        //         return;
        //
        //     if (currentDrops >= maxConcurrentDrops)
        //         return;
        //     
        //     lastDropTime = now;
        //     Entity spawned = chlorophyllSpawn.Spawn();
        //     if (spawned == null)
        //         return;
        //     
        //     currentDrops++;
        // }


        //event handler
        public void OnPickupDespawn(CollectableEntity entity) {
            
            if (entity.GetEntityType() == EntityType.Chlorophyll)
             currentDrops--;
        }

        ~StandardWave() {
            GameplayEvents.EntityEvents.CollectableDespawnEvent.RemoveEventListener(OnPickupDespawn);
        }
        
        
        //-------------------------------------------------
        //-------------------------------------------------


        // This could be moved to the Grid Manager, however only this class needs it as of now so maybe not.
        private GridCell GetUnoccupiedEnemyCell()
        {
            //here let me help you a bit
            return GridHelper.RandomEnemyPosition();
            //Also see: SpawnPattern.cs

            // gridManager = GridManager.instance;
            // var enemyBounds = gridManager.GetEnemyGridBounds();
            // Vector2Int min = enemyBounds.min;
            // Vector2Int max = enemyBounds.max;
            //
            // bool hasSpace = false;
            // for (int y = min.y; y <= max.y; y++)
            // {
            //     for (int x = min.x; x <= max.x; x++)
            //     {
            //         if (gridManager.GetTileAtPosition(new Vector2Int(x, y)).GetIsOccupied() == false) {
            //             hasSpace = true;
            //             break;
            //         }
            //     }
            // }
            //
            // if (!hasSpace)
            // {
            //     return null;
            // }
            //
            // GridCell cell = null;
            //
            // do
            // {
            //     int randomX = Random.Range(min.x, max.x);
            //     int randomY = Random.Range(min.y, max.y);
            //     cell = gridManager.GetTileAtPosition(new Vector2Int(randomX, randomY));
            // } while (cell.GetIsOccupied() == true);
            //
            // return cell;
        }
    }
}
