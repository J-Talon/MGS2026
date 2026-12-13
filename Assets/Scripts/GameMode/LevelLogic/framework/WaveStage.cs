using System;
using Entities.Abstract;
using GameMode.WaveController.Abstract;

namespace GameMode.LevelLogic.framework {
    
    //subactions within a wave
    public abstract class WaveStage {

        protected readonly Wave parent;

        public WaveStage(Wave parent) {
            this.parent = parent;
        }

        public virtual void OnEnter() { }

        public virtual void OnExit() { }

        public abstract bool IsDone();

        public virtual void Tick() { }
    }


    public class StageBurstSpawn : WaveStage
    {
        private bool done;
        private int tokenBudget;
        public StageBurstSpawn(Wave parent, float budgetPercent) : base(parent) {
            done = false;
            tokenBudget = (int)Math.Floor(parent.GetInitialTokens() * budgetPercent);
        }
        
        public override bool IsDone() {
            return tokenBudget <= 0 || done;
        }


        public override void OnEnter() {
            while (tokenBudget > 0 && parent.HasVacancy()) {
               (int cost, Entity spawned) result = parent.NextEntityByBudget(tokenBudget);
               if (result.spawned == null) {
                   done = true;
                   break;
               }
               
               tokenBudget -= result.cost;
            }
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
    
    //define stages for the boss here
    





}