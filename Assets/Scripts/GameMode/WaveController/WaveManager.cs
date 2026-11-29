// Author - Wilson -> Nov 15 2026
// I am the wave manager. I manage the waves.
/*
    The Wave Manager:
    Singleton
    keeps waves nicely in a queue.
    handles the spawning of entities from the wave.

    WaveManager(Queue<Wave> waves, int maxEntities, double spawnDelay);
    - waves: The initial wave queue. Initially null, if you'd want you can set it to something though not needed. 
    - maxEntities is the maximum entities that can be on the grid at once (default is 4)
    - spawnDelay is the time it takes for a new entity to spawn after an entity is despawned (default is 0.5)
*/

/*
Wave creating tutorial!!

How to create a wave:
1. Create your tokened entities!
    ex:
    TokenedEntity myTokenedEntity = new TokenedEntity(EntityType type, int tokenCost, double weight);
    - type is the type of entity you will be spawning
    - tokenCost is the token cost of the entity (you can read about tokens in the GDD or in Wave.cs)
    - weight is the chance the entity will be picked into the list of entities to spawn (chance is weight/TOTAL WEIGHT - the total weight is calculated from the sum of all weights added to a wave)
2. Add all the tokened entities to a randomizer!
    ex:
    WeightedRandomEntity weightedEntities = new WeightedRandomEntity();
    weightedEntities.Add(myTokenedEntity1);
    weightedEntities.Add(myTokenedEntity2);
    weightedEntities.Add(myTokenedEntity3);

    add as many tokened entities as you'd like
3. Create your wave!
    I created a simple wave for you guys to use, you can change it or create your own
    ex:
        WaveQueue myWave = new WaveQueue(WeightedRandomEntity weightedEntities, int maxTokens);
        - weightedEntities is the randomizer we created in the last step
        - maxTokens is the maximum amount of tokens the wave can "spend" (you can read about tokens in the GDD or in Wave.cs)
4. Play the wave!
    play from the wave manager
    ex:
    WaveManager waveManager = WaveManager.GetInstance()
    waveManager.Add(myWave);
    waveManager.PlayNextWave(); - simple!

    waveManager.Update() must be called every tick, handle it in a monobehaviour.

    you can get an event that tells you when the wave has ended using:
    GameplayEvents.Level.waveEnded.AddEventListener(MY_FUNCTION);
*/

using UnityEngine;
using Gameplay.Core;
using Entities.Abstract;
using System.Collections.Generic;
using System;
using Event;

namespace Gameplay.Wave
{
    public class WaveManager
    {
        private Wave activeWave;
        protected Queue<Wave> waves;

        protected List<Entity> activeEntities = new();
        protected List<double> enemiesToSpawn = new();
        protected int maxEntities;
        protected double spawnDelay;
        private bool isPlaying = false; 

        private EntityManager entityManager;

        public WaveManager(Queue<Wave> waves = null, int maxEntities = 4, double spawnDelay = 0.5)
        {
            if (maxEntities < 1) {maxEntities = 1;}
            if (spawnDelay < 0) {spawnDelay = 0;}

            if (instance != null)
            {
                instance.waves = waves ?? new();
                instance.maxEntities = maxEntities;
                instance.spawnDelay = spawnDelay;
                return;
            }

            entityManager = EntityManager.GetInstance();

            this.maxEntities = maxEntities;
            this.spawnDelay = spawnDelay;
            this.waves = waves ?? new();
        }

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
        public void AddWave(Wave wave)
        {
            waves.Enqueue(wave);
        }

        // Play the next wave in the queue
        public void PlayNextWave()
        {
            PlayWave(GetNextWave());
        }

        // Get the next wave in the queue and dequeue it
        public Wave GetNextWave()
        {
            return waves.Dequeue();
        }

        // Play a wave
        public void PlayWave(Wave wave)
        {
            activeWave = wave;

            // initial spawns
            for (int i = 0; i < maxEntities; i++)
            {
                var next = activeWave.GetNextSpawn();
                if (next.type != null && next.pos != null)
                {
                    activeEntities.Add(SpawnEntityAt(next.pos, next.type));
                }
            }
            isPlaying = true;
        }

        // End the active wave
        private void EndWave()
        {
            activeWave = null;
            activeEntities.Clear();

            if (isPlaying)
            {
                isPlaying = false;
                // Call the wave ended event
                GameplayEvents.Level.waveEnded.CallEvent(ValueTuple.Create());
            }
        }

        // Clear all waves from the queue
        public void ClearWaves()
        {
            EndWave();
            waves.Clear();
        }

        // Spawn an entity. Could be put into Entity Manager instead.
        private Entity SpawnEntityAt(Vector2Int postion, EntityType entity)
        {
            // TODO: Add modifiers to the entity here
            // ...GetEntity().AddModifier(); <- probably not going to look like this
            Vector3 spawnPos = new Vector3(postion.x, postion.y, -1);
            return entityManager.GetEntity(entity, spawnPos);
        }

        private void Tick()
        {
            if (isPlaying){
                // Will change if I find a better way of knowing if an entity has perished or not.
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
                if (enemiesToSpawn.Count > 0)
                {
                    for (int i = enemiesToSpawn.Count - 1; i >= 0; i--)
                    {
                        if (enemiesToSpawn[i] <= 0f)
                        {
                            var next = activeWave.GetNextSpawn();
                            if (next.type != null && next.pos != null)
                            {
                                activeEntities.Add(SpawnEntityAt(next.pos, next.type));
                            }
                            enemiesToSpawn.RemoveAt(i);
                        }
                        else
                        {
                            enemiesToSpawn[i] -= Time.deltaTime;
                        }
                    }
                }
                
                // end if there are no entities left to spawn and no active entities
                if (activeEntities.Count == 0 && activeWave.IsEmpty())
                {
                    EndWave();
                }
                
            }
        }

        // Call this every tick
        public void Update()
        {
            Tick();
        }
    }

    // WRAPPER
    // it would be quite annoying to write out a bunch of weighted items and add the token cost on top
    // wow this looks ugly, but it works
    public class TokenedEntity : WeightedItem<EntityType>
    {
        private int tokenCost;

        public EntityType GetEntity() {return GetItem();}
        public int GetToken() {return tokenCost;}
        public (EntityType entity, int token) Unwrap() {return (GetEntity(), GetToken());}

        public TokenedEntity(EntityType entity, int tokenCost, double weight) : base(entity, weight)
        {
            if (tokenCost <= 0)
            {
                throw new Exception("Attempted to create a TokenedEntity with tokenCost <= 0 (Please rethink the token cost if you need it to be 0)");
            }
            this.tokenCost = tokenCost;
        }
    }
    // This one makes sure you dont mix and match types. thats a big no no
    public class WeightedRandomEntity : WeightedRandom<EntityType, TokenedEntity>
    {
        public WeightedRandomEntity(List<TokenedEntity> items = null) : base(items) {}
    }
}