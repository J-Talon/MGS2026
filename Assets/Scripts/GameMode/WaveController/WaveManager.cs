// Author - Wilson -> Nov 15 2026
// I am the wave manager. I manage the waves.
/*
    The Wave Manager:
    Singleton
    keeps waves nicely in a queue.
    handles the spawning of entities from the wave.

    - maxEntities is the maximum entities that can be on the grid at once (default is 4)
    - spawnDelay is the time it takes for a new entity to spawn after an entity is despawned (default is 0.5)
    ^ change these as you see fit
*/

using UnityEngine;
using Entities.Abstract;
using System.Collections.Generic;
using System;
using Event;
using FX.Particle.Base;

namespace Gameplay.Wave
{
    
    [Obsolete("Levels should manage their own waves")]
    public class WaveManager
    {
        private GameMode.WaveController.Abstract.Wave activeWave;
        protected Queue<GameMode.WaveController.Abstract.Wave> waves= new();

        protected List<Entity> activeEntities = new();
        protected List<double> enemiesToSpawn = new();
        protected int maxEntities = 4;   //this should be moved into the wave object
        protected double spawnDelay = 0.5;
        private bool isPlaying = false; 

        //this... doesn't need to be a singleton
        private EntityManager entityManager = EntityManager.GetInstance();

        // Singleton instance
        private static WaveManager instance = null;

        // Returns the singleton instance.
        public static WaveManager GetInstance()
        {
            if (instance == null)
                instance = new WaveManager();

            return instance;
        }

        // Getters and Setters
        public int GetMaxEntities() {return maxEntities;}
        public double GetSpawnDelay() {return spawnDelay;}
        public void SetMaxEntities(int maxEntities) {this.maxEntities = maxEntities;}
        public void SetSpawnDelay(double spawnDelay) {this.spawnDelay = spawnDelay;}

        // Add a wave to the queue
        public void AddWave(GameMode.WaveController.Abstract.Wave wave)
        {
          //  wave.GenerateWave();
            waves.Enqueue(wave);
        }

        // Play the next wave in the queue. Returns false if there is no wave to be played.
        public bool PlayNextWave()
        {
            return PlayWave(GetNextWave());
        }

        // Get the next wave in the queue and dequeue it
        public GameMode.WaveController.Abstract.Wave GetNextWave()
        {
            if (waves.Count == 0) {return null;}
            return waves.Dequeue();
        }

        // Plays a wave, returns if the wave was played or not (if the wave was null)
        public bool PlayWave(GameMode.WaveController.Abstract.Wave wave)
        {
            if (wave == null) {return false;}

            activeWave = wave;

            // initial spawns
            // for (int i = 0; i < maxEntities; i++)
            // {
            //     var next = activeWave.NextEntity();
            //     if (next.type != null && next.pos != null)
            //     {
            //         activeEntities.Add(SpawnEntityAt(next.pos, next.type));
            //     }
            // }
            isPlaying = true;

            return true;
        }

        // End the active wave
        private void EndWave()
        {
            activeWave = null;
            activeEntities.Clear();
            enemiesToSpawn.Clear();

            if (isPlaying)
            {
                isPlaying = false;
                // Call the wave ended event
                GameplayEvents.Level.WaveCompleteEvent.CallEvent(ValueTuple.Create());
            }
        }

        // Clear all waves from the queue
        public void ClearWaves()
        {
            EndWave();
            waves.Clear();
        }
        
        
        //todo move into the wave itself
        
        // Spawn an entity. Could be put into Entity Manager instead.
        private Entity SpawnEntityAt(Vector2Int postion, EntityType entity)
        {
            // TODO: Add modifiers to the entity here
            // ...GetEntity().AddModifier(); <- probably not going to look like this
            Vector3 spawnPos = new Vector3(postion.x, postion.y, -1);
            //ParticleType.POOF.Play(spawnPos);
            
            return entityManager.GetEntity(entity, spawnPos);
        }

        public void Tick()
        {
            
            if (!isPlaying) {
                return;
            }
            
            //I'm just going to hardcode the chlorophyll for now and then come back to it in a very near refactor
            activeWave.Tick();
            
            // Will change if I find a better way of knowing if an entity has perished or not.
                //todo please replace with EntityDeathEvent - Talon
                
            for (int i = activeEntities.Count - 1; i >= 0; i--)
            {
                Entity entity = activeEntities[i];

                if (!entity.isActiveAndEnabled)
                {
                    activeEntities.Remove(entity);

                    enemiesToSpawn.Add(spawnDelay);
                }
            }

            // bit of a crude way to implement spawn delays
            // if (enemiesToSpawn.Count > 0)
            // {
            //     //
            //     for (int i = enemiesToSpawn.Count - 1; i >= 0; i--)
            //     {
            //         if (enemiesToSpawn[i] <= 0f)
            //         {
            //             var next = activeWave.NextEntity();
            //             if (next.type != null && next.pos != null)
            //             {
            //                 activeEntities.Add(SpawnEntityAt(next.pos, next.type));
            //             }
            //             enemiesToSpawn.RemoveAt(i);
            //         }
            //         else
            //         {
            //             enemiesToSpawn[i] -= Time.deltaTime;
            //         }
            //     }
            // }
            
            // // end if there are no entities left to spawn and no active entities
            // if (activeEntities.Count == 0 && activeWave.IsEmpty())
            // {
            //     EndWave();
            // }
            //
            
        }

    }
}