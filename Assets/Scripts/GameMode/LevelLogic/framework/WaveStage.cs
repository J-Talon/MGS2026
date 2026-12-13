using System;
using Entities.Abstract;
using GameMode.WaveController.Abstract;
using UnityEngine;

namespace GameMode.LevelLogic.framework {
    
    //subactions within a wave
    public abstract class WaveStage
    {

        protected Wave parent = null;

        public WaveStage() { }

        public void SetParent(Wave wave) {
            if (parent != null)
                throw new InvalidOperationException("[WaveStage] Cannot reassign ownership to different wave!");
            this.parent = wave;
        }


        public virtual void OnEnter() { }

        public virtual void OnExit() { }

        public abstract bool IsDone();

        public virtual void Tick() { }
    }


    public class StageBurstSpawn : WaveStage {
        private bool _done;
        private int _tokenBudget;
        private readonly float _budgetPercent;
        public StageBurstSpawn(float budgetPercent) : base() {
            _done = false;
            this._budgetPercent = budgetPercent;
        }
        
        public override bool IsDone() {
            return _tokenBudget <= 0 || _done;
        }


        public override void OnEnter() {
            _tokenBudget = (int)Math.Floor(parent.GetInitialTokens() * _budgetPercent);
            while (_tokenBudget > 0 && parent.HasVacancy()) {
                
               (int cost, Entity spawned) result = parent.NextEntityByBudget(_tokenBudget);
               if (result.spawned == null) {
                   _done = true;
                   break;
               }
               
               _tokenBudget -= result.cost;
               
            }
        }
    }


    public class StageWaitForSeconds : WaveStage
    {
        private float _timeStarted;
        private readonly float _timeToWait;
        public StageWaitForSeconds(float seconds) {
            this._timeToWait = seconds;
        }

        public override void OnEnter() {
            _timeStarted = Time.time;
        }

        public override bool IsDone() {
            return Time.time - _timeStarted >= _timeToWait;
        }
    }




    // public class StageRollingSpawn : WaveStage {
    //     
    //     public StageRollingSpawn(Wave parent, float budgetPercent) : base(parent) {
    //         
    //         
    //     }
    //     
    //     public override bool IsDone() {
    //         
    //     }
    //     
    // }
    //
    
    //define stages for the boss, delay, events, etc here
    





}