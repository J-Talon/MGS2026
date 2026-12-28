using System;
using System.Data;
using Entities.Abstract;
using GameMode.WaveController.Abstract;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameMode.LevelLogic.Component {
    
    //subactions within a wave
    public abstract class WaveStage
    {

        protected Wave parent = null;

        public WaveStage(Wave parent) {
            this.parent = parent;
        }



        public virtual void OnEnter() {
            if (!parent.IsActive())
                throw new InvalidConstraintException("[WaveStage] The wave must be active for a stage to apply!");
        }

        public virtual void OnExit() { }

        public abstract bool IsDone();

        public virtual void Tick() { }
    }

    
    //define stages for the boss, delay, events, etc here
    //todo: break this up into files for spawning, control flow, modifiers 
    
    
    //spawning behaviour
    //------------------------------------------------------------------------


    //Spawns a single entity by force.
    //Ignores wave capacity, tokens
    public class StageForceSpawn : WaveStage
    {
        private readonly SpawnPattern _pattern;
        public StageForceSpawn(Wave wave, SpawnPattern pattern): base(wave) {
            this._pattern = pattern;
        }


        public override void OnEnter() {
            Entity e = _pattern.Spawn();
            parent.TryAddEntity(e);
        }

        public override bool IsDone() {
            return true;
        }
    }



    //Spawns a group of enemies up to the max occupancy and budget token allocation
    //If either:
    // the budget is depleted (tokens <= 0) or the budget cannot afford any more enemies
    // or the next enemy could not be spawned because either the wave is full or some other reason,
    // this stage will terminate immediately
    public class StageBurstSpawn : WaveStage {
        private bool _done;
        private int _tokenBudget;
        private readonly float _budgetPercent;
        public StageBurstSpawn(Wave parent, float budgetPercent = 1) : base(parent) {
            _done = false;
            this._budgetPercent = budgetPercent;
        }
        
        public override bool IsDone() {
            return _tokenBudget <= 0 || _done;
        }
        

        public override void OnEnter() {
            base.OnEnter();
            
            _tokenBudget = (int)Math.Floor(parent.GetInitialTokens() * _budgetPercent);
            while (_tokenBudget > 0 && parent.HasVacancy()) {
                
               (int cost, Entity spawned) result = parent.NextEntityByBudget(_tokenBudget);
               if (result.spawned == null) {
                   _done = true;
                   break;
               }
               
               _tokenBudget -= result.cost;
            }

            _done = true;
        }
    }


    /*
     * Stage which spawns enemies on a timer
     * The stage will wait <timer> seconds * a random deviation from [0, deviationPercent) + delay 
     * before spawning the next enemy
     *
     * this stage will complete once the budget has been depleted or the wave is
     * unable to spawn any more enemies because it has run out of tokens
     */
    public class StageTimerSpawn : WaveStage
    {

        private float _timer;
        private float _deviation;
        private float _budgetPercent;

        private int _budget;
        
        private float _lastSpawnTimestamp;
        private float _nextDeviation;

        private float _delay;
        private float _enterTimestamp;
        private bool _trigger;
        
        public StageTimerSpawn(Wave parent, float budgetPercent = 1, float timer = 0, float deviationPercent = 0, float delay = 0) : base(parent)
        {
            this._timer = timer;
            this._deviation = deviationPercent;
            this._budgetPercent = budgetPercent;
            this._lastSpawnTimestamp = 0;
            this._enterTimestamp = 0;
            this._delay = delay;
            this._trigger = false;

            this._nextDeviation = Random.Range(0, deviationPercent) * _timer;
        }


        public override void OnEnter() {
            base.OnEnter();
            this._budget = (int)Math.Floor(parent.GetInitialTokens() * _budgetPercent);
        }

        public override void Tick()
        {
            if (this.IsDone())
                return;

            if (!parent.HasVacancy())
                return;


            if (Time.time - _lastSpawnTimestamp < _nextDeviation)
                return;

            if (!_trigger) {
                _enterTimestamp = Time.time;
                _trigger = true;
                return;
            }

            if (Time.time - _enterTimestamp < _delay)
                return;

            _trigger = false;
            _lastSpawnTimestamp = Time.time;
            _nextDeviation = Random.Range(0, this._deviation) * _timer;
            
            (int cost, Entity spawned) result = parent.NextEntityByBudget(_budget);
            if (result.spawned == null)
                return;

            _budget -= result.cost;
        }

        public override bool IsDone() {
            return parent.IsSpent() || _budget <= 0 || !parent.Affordable(_budget);
        }
    }
    


    //---------------------------------------------------------------------------
    //control flow
    
    //Waits for X seconds before performing the next action
    //If you are trying to give a delay before starting the next wave,
    //put this at the start of the next wave, not as the last element of the previous wave
    public class StageWaitForSeconds : WaveStage
    {
        private float _timeStarted;
        private readonly float _timeToWait;
        public StageWaitForSeconds(Wave parent, float seconds) : base(parent) {
            this._timeToWait = seconds;
        }

        public override void OnEnter() {
            base.OnEnter();
            _timeStarted = Time.time;
        }

        public override bool IsDone() {
            return Time.time - _timeStarted >= _timeToWait;
        }
    }


    
    //waits for there to be a number of open spots in the level below the max entity count,
    //or until the level is vacant, if the max entity count has less capacity than the desired vacancy
    public class StageWaitForVacancy : WaveStage {
        private int _vacancy;
        public StageWaitForVacancy(Wave parent, int vacancy): base(parent) {
            this._vacancy = vacancy;
        }

        public override bool IsDone() {
            return parent.IsVacant() || parent.HasVacancy(this._vacancy);
        }
    }


    
    //in case you want to have multiple types of wave stages going at the same time
    //This stage only finishes IF ALL SUBSTAGES are complete
    //currently not that useful unless game design decides to add more behaviours to spawning
    public class StageCompound : WaveStage {
        private WaveStage[] _stages;
        public StageCompound(Wave parent, params WaveStage[] stages) : base(parent) {
            this._stages = stages;
        }

        public override void OnEnter() {
            base.OnEnter();
            foreach (WaveStage stage in _stages)
                stage.OnEnter();
        }

        public override void OnExit() {
            foreach (WaveStage stage in _stages)
                stage.OnExit();
        }

        public override void Tick() {
            foreach (WaveStage stage in _stages)
                stage.Tick();
        }


        public override bool IsDone() {
            bool done = true;
            foreach (WaveStage stage in _stages)
                done = done && stage.IsDone();
            return done;
        }
    }
    

    
    //modifiers
    //------------------------------------------------------------------

    public class StageAddModifier : WaveStage {
        private ConcurrentModifier _modifier;
        public StageAddModifier(Wave wave, ConcurrentModifier modifier) : base(wave) {
            this._modifier = modifier;
        }

        public override void OnEnter() {
            parent.AddModifier(_modifier);
        }

        public override bool IsDone() {
            return true;
        }
    }


}