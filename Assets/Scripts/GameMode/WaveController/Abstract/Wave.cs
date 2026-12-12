// Author - Wilson -> Nov 14 2026
// A scriptable object that takes in a list of weighted entities to spawn.
// A token system means that the wave is given a budget of X credits. 
// Each enemy type that the wave could spawn is given a cost of Y credits. 
// The wave will then use an algorithm to buy enemies to spawn into the game.
// When the wave runs out of credits to buy enemies with, and all enemies of the wave have been killed, then the wave is then finished. 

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
        StandardWave myWave = new StandardWave(WeightedRandomEntity weightedEntities, int maxTokens);
        - weightedEntities is the randomizer we created in the last step
        - maxTokens is the maximum amount of tokens the wave can "spend" (you can read about tokens in the GDD or in Wave.cs)
*/

using System;
using System.Collections.Generic;
using Entities.Abstract;
using GameMode.LevelLogic;
using GameMode.LevelLogic.framework;
using Gameplay.Core;
using UnityEngine;

namespace GameMode.WaveController.Abstract
{
    public abstract class Wave
    {
        // This list will be filled with entities to be spawned
        // Why is this not a queue??? Because game design may change how spawning works.

        
        protected List<EntityType> spawnList;
        protected WeightedRandomEntity weightedEntities;
        protected int tokens;

        protected SpawnPattern chlorophyllSpawn;
    
        //maybe pass in the level data????
        public Wave(WeightedRandomEntity weightedEntities, int tokens)
        {
            this.tokens = tokens;
            this.weightedEntities = weightedEntities;
            chlorophyllSpawn = new PatternFriendlyRandom(EntityType.Chlorophyll, true, 10);
        }


        public virtual void Start() { }

        public virtual void End() { }
        
        public virtual void Tick() { }



        public void GenerateWave()
        {
            // set up!
            if (tokens < 0) {tokens = 0;}

            spawnList = new();

            // Build the wave (build the spawn list)

            // Get the smallest possible token cost (we want to not waste tokens)
            int? smallestCost = null;
            foreach (var entity in weightedEntities.GetItems())
            {
                TokenedEntity tokenedEntity = entity;
                int cost = tokenedEntity.GetToken();
                if (cost < smallestCost || smallestCost == null)
                {
                    smallestCost = cost;
                }
            }

            // Make sure we dont screw this up.
            if (smallestCost == null || smallestCost <= 0)
            {
                throw new System.Exception($"Failed to build wave");
            }
            
            // Stop when the remaining tokens cannot pull another entity
            int remainingTokens = tokens;
            while (remainingTokens >= smallestCost)
            {
                // roll a random entity
                TokenedEntity entityRolled = weightedEntities.GetNext();
                
                // if somehow it returns null we gotta stop
                if (entityRolled == null)
                    break;

                var entityData = entityRolled.Unwrap();
                // entity data consists of entity (the entity type) and token (the token cost)

                if (entityData.token <= remainingTokens)
                {
                    // Add to the spawn list and remove the token cost from the remaining tokens
                    spawnList.Add(entityData.entity);
                    remainingTokens -= entityData.token;
                }
            }
            // We can shuffle the spawnList if we wanted to.
        }

        // Gets the next entity to be spawned and its location
        public abstract (EntityType type, Vector2Int pos) GetNextSpawn();

        
        public bool IsEmpty()
        {
            return spawnList.Count == 0;
        }

        
    }

    // WRAPPER FOR WEIGHTED ITEM
    // it would be quite annoying to write out a bunch of weighted items and add the token cost on top
    // wow this looks ugly, but it works
    public class TokenedEntity : WeightedItem<EntityType>
    {
        protected int tokenCost;

        public int GetToken() {return tokenCost;}
        public (EntityType entity, int token) Unwrap() {return (GetItem(), GetToken());}

        public TokenedEntity(EntityType entity, int tokenCost, double weight) : base(entity, weight)
        {
            if (tokenCost <= 0)
            {
                throw new Exception("[TokenedEntity] Attempted to create a TokenedEntity with tokenCost <= 0 (Please rethink the token cost if you need it to be 0)");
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
