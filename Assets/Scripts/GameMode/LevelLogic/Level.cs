// Nov 29: Wilson

using System;
using System.Collections.Generic;
using Effect.EntityEffect;
using Entities.Abstract;
using Entities.Unit;
using Event;
using FX.Particle.Base;
using GameMode.LevelLogic.Component;
using GameMode.WaveController.Abstract;
using UnityEngine;

namespace GameMode.LevelLogic
{
    
    //my frickin god the folders need
    //a re-organization some time
    
    
    public class Level
    {

        private readonly List<Wave> _stages; //sequence of waves
        
        private bool _active; //whether the level is started
        private Wave _currentWave;



        
        protected EntityManager entityManager;
        protected EntityUnit player;
        // protected EntityUnit player2;
        // protected EntityUnit player3;
        // protected EntityUnit player4;
        // protected EntityUnit player5;
        
        
        protected Vector3 _spawnPoint;
        
        

        public Level(Vector3 spawnPoint)
        {
            this._active = false;
            this._currentWave = null;
            this._stages = new List<Wave>();
            
            this._spawnPoint = spawnPoint;
            
            
          
            //todo standardize singletons
            entityManager = EntityManager.GetInstance();
        }



        public Level Build(Wave wave) {
            if (this._active)
                throw new InvalidOperationException("[Level] cannot build while level is active!");
            this._stages.Add(wave);
            return this;
        }



        public void Start() {
            if (this._active)
                throw new InvalidOperationException("[Level] Level is already active!");
            
            player = (EntityUnit)entityManager.GetEntity(EntityType.Player, _spawnPoint, true);
          //  ((EntityUnit)player).Effects.AddEffect(new EffectThorns(player,30));
            
            this._active = true;
            // player2 = entityManager.GetEntity(EntityType.Player, new Vector3(_spawnPoint.x + 1, _spawnPoint.y+1, -1), true);
            // player3 = entityManager.GetEntity(EntityType.Player, new Vector3(_spawnPoint.x + 2, _spawnPoint.y+1, -1), true);
            // player4 = entityManager.GetEntity(EntityType.Player, new Vector3(_spawnPoint.x + 3, _spawnPoint.y+1, -1), true);
            // player5 = entityManager.GetEntity(EntityType.Player, new Vector3(_spawnPoint.x + 4, _spawnPoint.y+1, -1), true);
            
            
            GameplayEvents.Level.WaveCompleteEvent.AddEventListener(OnWaveEnded);
            NextWave();
        }
        
        
        //return: true -> level complete
        //false: -> level not complete, there are still waves remaining
        private bool NextWave() {
            if (_currentWave != null)
                _currentWave.End();

            if (_stages.Count <= 0) {
                this.End();
                GameplayEvents.Level.levelCompleteEvent.CallEvent(this);
                return true;
            }
            
            _currentWave = _stages[0];
            _stages.RemoveAt(0);
            _currentWave.Start();
            return false;
        }
        

        public void Tick() {
            if (_currentWave != null)
                _currentWave.Tick();
        }


        // Ends the level
        public void End() {
            Debug.Log("level complete");
            // Despawn the player
            player.Despawn();
            _currentWave = null;
            GameplayEvents.Level.WaveCompleteEvent.RemoveEventListener(OnWaveEnded);
        }
        
        
        //--------------------------------------------

        //event handler
        //this could also be done by having a reference in the wave class
        //I'm opting for this method to avoid circular dependency
        public void OnWaveEnded(ValueTuple _) {
            Debug.Log("Wave ended");
           NextWave();
        }

        

        //--------------------------------------------
        
        
        
        
        // //event listener
        // private void OnPickupDespawn(CollectableEntity collectable) {
        //     if (collectable.GetEntityType() == EntityType.Chlorophyll)
        //         currentChlorophyllDrops--;
        // }


        //--------------------------------------------------------
        //
        // // Start the level
        // public void Start()
        // {
        //     // Spawn player
        //     player = entityManager.GetEntity(EntityType.Player, new Vector3(data.playerSpawnPoint.x, data.playerSpawnPoint.y, -1), true);
        //     //player2 = entityManager.GetEntity(EntityType.Player, new Vector3(data.playerSpawnPoint.x + 1, data.playerSpawnPoint.y, -1), true);
        //     //player3 = entityManager.GetEntity(EntityType.Player, new Vector3(data.playerSpawnPoint.x + 2, data.playerSpawnPoint.y, -1), true);
        //
        //     // Clear the previous waves
        //     waveManager.ClearWaves();
        //
        //     // Add all level waves
        //     foreach (Wave wave in data.waves)
        //     {
        //         Debug.Log("added wave");
        //         waveManager.AddWave(wave);
        //     }
        //
        //     // Start the first wave
        //     waveManager.PlayNextWave();
        // }
    
        //
        // // temp
        // IEnumerator PlayNextAfter(float duration)
        // {
        //     yield return new WaitForSeconds(duration);
        //     if (!waveManager.PlayNextWave())
        //     {
        //         End();
        //     }
        // }
    }
}