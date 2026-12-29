//who the fuck authored this file?
//edited by Jordan - November 20, 2026
//eduted by Angad - November 28, 2026
//edited by Daniel (devlenko) - December 29, 2026

using System.Collections.Generic;
using Effect.EntityEffect;
using Entities.Unit;
using Grid;
using JetBrains.Annotations;
using UnityEngine;

namespace Entities.Abstract
{
    /// <summary>
    /// Pool system is adapted from Unity's built in framework for pooling (uses stack to use older ones first (not sure reasoning))
    /// We note several things from pool system:
    /// - don't destroy on load is used when placed into reserve pool (reason being if scene changed then pooled objects will persist)
    /// - only a reserve pool is tracked, not active (reason being that i can't think of a reason to track active entities for now) (maybe just have a "active list" of entities instead)
    ///
    /// IMPORTANT THING TO DO OPTIONALLY: using entity classification enum in EntityType, disallow pooling for certain entities
    /// (i.e as talon said, maybe not the best idea to pool units)
    /// 
    /// Also to note, maybe replace queue for pool storage? if we need a specific object in the queue, we literally can't get it
    ///  </summary>
    public class EntityManager
    {
        /// <summary>
        /// Track entities that are no longer actively used
        /// Key of entity type to check specific lists for those specific entities
        /// </summary>
        private readonly Dictionary<EntityType, Queue<Entity>> _reservePool;

        private readonly Dictionary<int, Entity> _activeEntities;
        private readonly Dictionary<int, Entity> players;
        private readonly Dictionary<int, Entity> enemyUnits;
        private readonly Dictionary<int, Entity> turrets;
        
        // Getters
        public IReadOnlyCollection<Entity> GetPlayers()
        {
            return players.Values;
        }

        public IReadOnlyCollection<Entity> GetEnemyUnits()
        {
            return enemyUnits.Values;
        }

        public IReadOnlyCollection<Entity> GetTurrets()
        {
            return turrets.Values;
        }

        private EntityManager()
        {
            _reservePool = new Dictionary<EntityType, Queue<Entity>>();
            _activeEntities = new Dictionary<int, Entity>();
            players = new Dictionary<int, Entity>();
            enemyUnits = new Dictionary<int, Entity>();
            turrets = new Dictionary<int, Entity>();
        }

        /// <summary>
        /// Singleton instance
        /// </summary>
        private static EntityManager _instance = null;

        /// <summary>
        /// Returns the singleton instance.
        /// </summary>
        /// <returns></returns>
        public static EntityManager GetInstance()
        {
            if (_instance == null)
                _instance = new EntityManager();

            return _instance;
        }

        #region stats

        public int GetTotalPooledEntitiesCount()
        {
            int totalPooled = 0;
            foreach (var entityType in
                     _reservePool) //lowkey using foreach cause idk how else to iterate through dict in a clean way
            {
                totalPooled += entityType.Value.Count;
            }

            return totalPooled;
        }

        public int GetActiveEntitiesCount()
        {
            return _activeEntities.Count;
        }

        public int GetAllEntitiesCount()
        {
            return GetTotalPooledEntitiesCount() + GetActiveEntitiesCount();
        }

        #endregion

        #region Pooling Handling




        public Entity GetEntity(EntityType type, GridCell cell, bool isFriendly = false, float maxLifeSpan = 0f)
        {
            Vector2Int vec = cell.GetCellPosition();
            Vector3 pos = new Vector3(vec.x, vec.y, 0);
            return this.GetEntity(type, pos, isFriendly, maxLifeSpan);
        }

        /// <summary>
        /// get from pool
        /// 
        /// If entity with matching type exists in pool, reset it to new state, and return it
        /// Else, simply create a new entity and return it
        /// </summary>
        /// <param name="type"></param>
        /// <param name="position"></param>
        /// <param name="isFriendly"></param>
        /// <param name="maxLifeSpan"></param>
        /// <returns></returns>
        public Entity GetEntity(EntityType type, Vector3 position, bool isFriendly = false, float maxLifeSpan = 0f)
        {
        
            Entity entity = null;
            if (_reservePool.ContainsKey(type) != true) //pool list for this specific entity doesn't even exist
            {
                _reservePool.Add(type, new Queue<Entity>());
            }

            if (_reservePool[type].Count == 0) //no entities was pooled, must make a new one
            {
                entity = EntityFactory.SpawnEntity(type, position);
                Object.DontDestroyOnLoad(
                    entity); //ensure entity that is part of pool system cannot be destroyed via scene change
            }
            else
            {
                //can remove from pool, reset to original state and return it
                entity = _reservePool[type].Dequeue();
                entity.ResetToOriginal();
                entity.gameObject.SetActive(true);
                entity.SetAlive(true);
                //resets entity in new position
                entity.transform.position = position;
            }

            //the reason why we need this is that the start method that unity uses isn't called immediately.
            //Defining cell occupancy can create a race condition
            entity.Setup(isFriendly, type);
            entity.SetMaxLifeSpan(maxLifeSpan);


            //Debug.Log("adding " + entity.GetEntityType());
            _activeEntities.Add(entity.GetEntityID(), entity); //add to active dictionary for tracking

            if (type == EntityType.Player)
            {
                players.Add(entity.GetEntityID(), entity); // for tracking references to players
                return entity;
            }

            if (type.GetEntityClassification() == EntityClassification.Unit && !entity.GetIsFriendly())
            {
                enemyUnits.Add(entity.GetEntityID(), entity);
                return entity;
            }

            if (type.GetEntityClassification() == EntityClassification.Turret && entity.GetIsFriendly())
            {
                turrets.Add(entity.GetEntityID(), entity);
              //  ((EntityUnit)entity).AddEffect(new EffectHacked((EntityUnit)entity, 5));
            }

            return entity;
            
        }
        


        [CanBeNull]
        public Entity GetEntityById(int id)
        {
            _activeEntities.TryGetValue(id, out Entity entity);
            return entity;
        }

        /// <summary>
        /// Return entity to pool based off of its entity type
        /// </summary>
        /// <param name="entity"></param>
        public void ReturnEntity(Entity entity)
        {
        
            int id = entity.GetEntityID();
            bool result;
            result = _activeEntities.Remove(id); //remove from active dictionary
            result = players.Remove(id) || result; // remove from players dictionary if it is a player entity
            result = enemyUnits.Remove(id) || result;
            result = turrets.Remove(id) || result;

            if (!result)
            {
                Debug.LogWarning("[EntityManager] Entity " + entity.GetEntityType().GetAssetPath() + " with id " +
                                 id + " was not found in the active entity pool." +
                                 " You might have a stray entity that is being acted upon even though it's not active.");
            }

            //disable and ensure it won't be removed on scene change, etc...
            entity.gameObject.GetComponent<SpellCaster>()?.StopSpellVFX();
            entity.gameObject.SetActive(false);
            entity.SetAlive(false);

            if (!_reservePool.ContainsKey(entity
                    .GetEntityType())) //will have to instantiate the new dictionary element since it didn't exist in pool before 
            {
                _reservePool.Add(entity.GetEntityType(), new Queue<Entity>());
            }

            _reservePool[entity.GetEntityType()].Enqueue(entity); //add to pool
        
        }

        /// <summary>
        /// To be called manually to unregister a entity (in the event it should be destroyed rather than be pooled)
        /// </summary>
        public void Unregister(Entity entity) {
     
            _activeEntities.Remove(entity.GetEntityID());
            players.Remove(entity.GetEntityID()); // remove from players dictionary if it is a player entity
            enemyUnits.Remove(entity.GetEntityID());
            turrets.Remove(entity.GetEntityID());
            
        }

        #endregion Pooling
    }
}

/*
Changelog

///
Jordan - Nov 20, 2026
when reusing pooled entities, allegiance wasnt touched, now it is changed to what it should be with a SetIsFriendly

*/
