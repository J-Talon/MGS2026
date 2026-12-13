
using System.Collections.Generic;
using Entities.Abstract;
using Entities.Collectable.Base;
using Event;
using UnityEngine;

namespace GameMode.LevelLogic.Component {
    
    
    /*
     * @author Talon J
     */

    //modifier id 
    public enum ModifierType {
        ChlorophyllSpawn,
        
        // I dunno fire tornadoes or some environmental hazard
    }



    
    
    //a modifier for a specific wave if we so choose
    //allows game design to tweak spawns, etc for chlorophyll, and / or if they decide to add
    //stuff like Oh I dunno fire tornadoes for a specific wave
    public abstract class ConcurrentModifier {
        
        public abstract ModifierType GetModifierType();
        
        public virtual void OnEnter() { }

        public virtual void OnExit() { }

        public virtual void Tick() { }
    }

    
    
    
    public class ModifierChlorophyllDrop : ConcurrentModifier {
        private readonly HashSet<int> _activeChlorophyll;
        private readonly int _limit;

        private float _spawnTimestamp;
        private readonly float _delay;
        private readonly SpawnPattern _pattern;
        
        public ModifierChlorophyllDrop(int limit, float delay, float lifespan = 5f) {
            this._limit = limit;
            this._delay = delay;
            this._activeChlorophyll = new HashSet<int>();

            this._pattern = new PatternFriendlyRandom(EntityType.Chlorophyll, true, lifespan);
            this._spawnTimestamp = 0;
        }

        public override ModifierType GetModifierType() {
            return ModifierType.ChlorophyllSpawn;
        }

        public override void OnEnter() {
            GameplayEvents.EntityEvents.CollectableDespawnEvent.AddEventListener(OnCollectableDespawn);
        }


        public override void OnExit() {
            GameplayEvents.EntityEvents.CollectableDespawnEvent.RemoveEventListener(OnCollectableDespawn);
        }


        public override void Tick() {
            if (_activeChlorophyll.Count >= _limit)
                return;

            if (Time.time - _spawnTimestamp < _delay) 
                return;

            this._spawnTimestamp = Time.time;
            Entity chlorophyll = _pattern.Spawn();
            if (chlorophyll == null) return;

            _activeChlorophyll.Add(chlorophyll.GetEntityID());
        }


        //event handler
        private void OnCollectableDespawn(CollectableEntity collectable) {
            int id = collectable.GetEntityID();
            if (_activeChlorophyll.Contains(id))
                _activeChlorophyll.Remove(id);
        }


    }
    


}