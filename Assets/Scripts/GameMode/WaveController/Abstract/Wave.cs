// Author - Wilson -> Nov 14 2026
// Takes in a list of weighted entities to spawn, the tokens, and optionally change the maxEntities (default is 4 as described in the GDD)
// A token system means that the wave is given a budget of X credits. 
// Each enemy type that the wave could spawn is given a cost of Y credits. 
// The wave will then use an algorithm to buy enemies to spawn into the game.
// When the wave runs out of credits to buy enemies with, and all enemies of the wave have been killed, then the wave is then finished. 

using UnityEngine;
using System.Collections.Generic;
using Entities.Abstract;

namespace Gameplay.Wave
{
    public abstract class Wave
    {
        // This list will be filled with entities to be spawned
        // Why is this not a queue??? Because game design may change how spawning works.
        protected List<EntityType> spawnList;
    
        public Wave(WeightedRandomEntity weightedEntities, int tokens)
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
}
