using System;
using Entities.Abstract;
using Event;
using Grid;
using UnityEngine;

// A collectable entity.
/*
 * Collectables are generally rather simple.
 * I don't see a reason that we need to define behaviours, etc.
 * Just inline it into the class. Save some work.
 *
 * Using something everywhere doesn't necessarily means it fits everywhere
 */

namespace Entities.Collectable.Base
{
    public abstract class CollectableEntity : Entity
    {
        private IGridSystemView gridManager;
        protected GridCell cell;

        public override void OnStart() { }

        
        
        public override void Setup(bool friendly, EntityType type) {
            isInvulnerable = true;
            
            gridManager = GridManager.instance;
            cell = gridManager.GetTileAtPosition(Vector2Int.RoundToInt(gameObject.transform.position));
            
            if (cell == null) {
                Despawn();
                throw new InvalidOperationException("[Collectable] Collectable entities require grid cells!");
            }
            
            if (cell.OccupiedCollectable == null) {
                cell.CollectableOccupy(this);
            }
            else {
                Despawn();
                throw new InvalidOperationException("[Collectable] Cannot spawn collectable on an already occupied cell!");
            }
            
            base.Setup(true, type);
        }
        


        //called when entity enters collectable's grid
        public abstract void OnGridEnter(Entity entity);

        // Update is called once per frame
        public override void Tick() {
            if (maxLifeSpan <= 0) return;
            
            float now = Time.time;
            if (now - spawnTime >= maxLifeSpan)
                Despawn();
        }


        public override void Despawn() {
            cell.CollectableDespawn();
            GameplayEvents.EntityEvents.CollectableDespawnEvent.CallEvent(this);
            base.Despawn();
        }
    }
}