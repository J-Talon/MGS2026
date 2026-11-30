// Author - Wilson -> Nov 14 2026
// A scriptable object that takes in a list of weighted entities to spawn.
// A token system means that the wave is given a budget of X credits. 
// Each enemy type that the wave could spawn is given a cost of Y credits. 
// The wave will then use an algorithm to buy enemies to spawn into the game.
// When the wave runs out of credits to buy enemies with, and all enemies of the wave have been killed, then the wave is then finished. 

// NEW WAVES CREATED WILL NEED TO HAVE [CreateAssetMenu(fileName = "New{WaveName}", menuName = "ScriptableObjects/Waves/{Wave Name}")]

using UnityEngine;
using System.Collections.Generic;
using Entities.Abstract;
using Gameplay.Core;
using System;
using System.Reflection;

namespace Gameplay.Wave
{
    [System.Serializable]
    public abstract class Wave : ScriptableObject
    {
        // This list will be filled with entities to be spawned
        // Why is this not a queue??? Because game design may change how spawning works.
        [System.NonSerialized] protected List<EntityType> spawnList;
        public List<TokenedEntity> possibleEntities = new List<TokenedEntity>();
        public int tokens;
    
        public void GenerateWave()
        {
            // Entity warning
            foreach (var entity in possibleEntities)
            {
                if (!string.IsNullOrEmpty(entity.EntityTypeName) && !entity.IsValid())
                {
                    Debug.LogWarning($"[{name}] Invalid EntityType name: '{entity.EntityTypeName}'", this);
                }
            }

            // set up!
            if (tokens < 0) {tokens = 0;}
            WeightedRandomEntity weightedEntities = new WeightedRandomEntity(possibleEntities);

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
    [System.Serializable]
    public class TokenedEntity : WeightedItem<EntityType>
    {
        [SerializeField] public string EntityTypeName; // I know there is a way to make it so its a dropdown menu of every entity type but i dont know how to do that.
        [SerializeField] [Min(1)] public int tokenCost;
        [SerializeField] [Min(1)] protected new double weight;

        public EntityType GetEntity() {
        if (item == null && !string.IsNullOrWhiteSpace(EntityTypeName))
        {
            item = FindField()?.GetValue(null) as EntityType;
        }
        return GetItem();
        }

        public int GetToken() {return tokenCost;}
        public (EntityType entity, int token) Unwrap() {return (GetEntity(), GetToken());}

        private FieldInfo FindField(){
            return string.IsNullOrWhiteSpace(EntityTypeName) ? null : typeof(EntityType).GetField(EntityTypeName.Trim(), BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        }

        public TokenedEntity(EntityType entity, int tokenCost, double weight) : base(entity, weight)
        {
            if (tokenCost <= 0)
            {
                throw new Exception("Attempted to create a TokenedEntity with tokenCost <= 0 (Please rethink the token cost if you need it to be 0)");
            }
            this.tokenCost = tokenCost;
        }

        public bool IsValid()
        {
            var field = FindField();
            return field != null && field.FieldType == typeof(EntityType);
        }
    }
    // This one makes sure you dont mix and match types. thats a big no no
    public class WeightedRandomEntity : WeightedRandom<EntityType, TokenedEntity>
    {
        public WeightedRandomEntity(List<TokenedEntity> items = null) : base(items) {}
    }
}
