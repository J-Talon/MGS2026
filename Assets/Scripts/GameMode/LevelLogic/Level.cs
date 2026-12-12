// Nov 29: Wilson

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Entities.Abstract;
using Entities.Collectable.Base;
using Event;
using GameMode.LevelLogic.framework;
using GameMode.WaveController.Abstract;
using Gameplay.Wave;
using Grid;
using UnityEngine;

namespace GameMode.LevelLogic
{
    
    //my frickin god the folders need
    //a re-organization some time
    
    
    public class Level
    {

        private readonly List<Wave> _stages; //sequence of waves
        private List<ConcurrentAction> _actions; //concurrent modifiers
        
        private bool _active; //whether the level is started
        private Wave _currentWave;




        protected GameManager gameManager;
    //    protected WaveManager waveManager;
        protected IGridSystemView gridManager;
        protected EntityManager entityManager;
        protected Entity player;
        
        
        protected Vector3 _spawnPoint;
        
        
        

        public Level(List<Wave> waves, List<ConcurrentAction> actions, Vector3 spawnPoint)
        {
            this._active = false;
            this._currentWave = null;

            this._stages = waves;
            this._actions = actions;
            this._spawnPoint = spawnPoint;
            
            
          
            //todo standardize singletons
            entityManager = EntityManager.GetInstance();
            gridManager  = GridManager.instance;
            gameManager = GameManager.instance;
            
            
            GameplayEvents.Level.waveEnded.AddEventListener(OnWaveEnded);
        }
        
        

        public void Start() {
            if (this._active)
                throw new InvalidConstraintException("[Level] Level is already active!");
            
            player = entityManager.GetEntity(EntityType.Player, _spawnPoint, true);
            this._active = true;
            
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
        

        //event listener
        protected void OnWaveEnded(ValueTuple _) {
            
            //shops, etc
            //then next wave
            this.NextWave();
        }

        

        // Ends the level
        public void End()
        {
            // Despawn the player
            player.Despawn();
            GameplayEvents.Level.waveEnded.RemoveEventListener(OnWaveEnded);
        }
        
        
        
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