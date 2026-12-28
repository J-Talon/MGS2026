// Author - Wilson -> Nov 14 2026
// A scriptable object that takes in a list of weighted entities to spawn.
// A token system means that the wave is given a budget of X credits. 
// Each enemy type that the wave could spawn is given a cost of Y credits. 
// The wave will then use an algorithm to buy enemies to spawn into the game.
// When the wave runs out of credits to buy enemies with, and all enemies of the wave have been killed, then the wave is then finished. 

/*
Wave creating tutorial!!

How to create a wave:
1. Create your tokened entities!
    ex:
    TokenedEntity myTokenedEntity = new TokenedEntity(EntityType type, int tokenCost, double weight);
    - type is the type of entity you will be spawning
    - tokenCost is the token cost of the entity (you can read about tokens in the GDD or in Wave.cs)
    - weight is the chance the entity will be picked into the list of entities to spawn (chance is weight/TOTAL WEIGHT - the total weight is calculated from the sum of all weights added to a wave)
2. Add all the tokened entities to a randomizer!
    ex:
    WeightedRandomEntity weightedEntities = new WeightedRandomEntity();
    weightedEntities.Add(myTokenedEntity1);
    weightedEntities.Add(myTokenedEntity2);
    weightedEntities.Add(myTokenedEntity3);

    add as many tokened entities as you'd like
3. Create your wave!
    I created a simple wave for you guys to use, you can change it or create your own
    ex:
        StandardWave myWave = new StandardWave(WeightedRandomEntity weightedEntities, int maxTokens);
        - weightedEntities is the randomizer we created in the last step
        - maxTokens is the maximum amount of tokens the wave can "spend" (you can read about tokens in the GDD or in Wave.cs)
*/

using System;
using System.Collections.Generic;
using Entities.Abstract;
using Entities.Unit.Behaviour;
using Event;
using GameMode.Core;
using GameMode.LevelLogic.Component;
using JetBrains.Annotations;


namespace GameMode.WaveController.Abstract
{
    
    
    //@author Wilson, Talon J
    public class Wave {
        private WeightedRandomEntity _catalog;
        
        private readonly List<WaveStage> _stages;
        
        private readonly List<ConcurrentModifier> _modifiers; //sorta like the effect system
        private readonly HashSet<ModifierType> _currentModifiers;  //decided to keep this separate since we don't want people mixing up effects
        
        protected int tokens;

        private bool _complete;
        private bool _active;
        private WaveStage _currentStage;
        private readonly int _initialTokens;
        
        private readonly Dictionary<int, EntitySentient> _activeEntities;
        private readonly int _maxEntities;
        
        
        public Wave(int tokens, int maxEntities) {
            this._complete = false;
            this.tokens = tokens;
            this._catalog = new WeightedRandomEntity();
            
            _stages = new  List<WaveStage>();
            _modifiers = new List<ConcurrentModifier>();
            _currentModifiers = new HashSet<ModifierType>();
            
            _currentStage = null;
            _active = false;
            this._initialTokens = tokens;
            this._activeEntities = new Dictionary<int, EntitySentient>();
            this._maxEntities = maxEntities;
        }


        //recommended to NOT build a level while the level is running
        public Wave Build(WaveStage stage) {
            if (_active)
                throw new InvalidOperationException("[Wave] Do not build a wave while it is active!");
            _stages.Add(stage);
            return this;
        }

        
        //Will change this in the future to allow safe dynamic editing
        public Wave InitialEntity(TokenedEntity spawn) {
            if (_active)
                throw new InvalidOperationException("[Wave] Do not build a wave while it is active!");
                
            _catalog.Add(spawn);
            return this;
        }

        public Wave InitialEntity(SpawnPattern pattern, int tokenCost, float weight) {
           return this.InitialEntity(new TokenedEntity(pattern, tokenCost,weight));
        }


        //@author Wilson, Talon J
        protected virtual void ShiftNextStage() {
            if (_currentStage != null) 
                _currentStage.OnExit();

            _currentStage = null;

            if (_stages.Count <= 0) 
                return;
            
            _currentStage = _stages[0];
            _stages.RemoveAt(0);
            _currentStage.OnEnter();
        }
        
        
        //@author Wilson, Talon J
        public virtual void Start() {
            if (_active)
                throw new InvalidOperationException("[Wave] Do not re-use a wave!");

            if (this._complete)
                throw new InvalidOperationException("[Wave] Wave was already completed!");
            
            GameplayEvents.EntityEvents.EntityDeathEvent.AddEventListener(OnEntityDeath);
            
            _active = true;
            this.ShiftNextStage();
        }


        //@author Wilson, Talon J
        public virtual void End() {
            if (this._complete)
                return;

            _currentStage = null;
            ModifierCallback((action) => action.OnExit());
            
            this._complete = true;
            GameplayEvents.EntityEvents.EntityDeathEvent.RemoveEventListener(OnEntityDeath);
            GameplayEvents.Level.WaveCompleteEvent.CallEvent(new ValueTuple());
        }

        
        //@author Wilson
        //@author Talon J
        public virtual void Tick() {
            
            if (_complete)
                return;
            
            if (!_active)
                throw new InvalidOperationException("[Wave] Wave was not started! Call Start() first!");
            
            if (_stages.Count <= 0 && _activeEntities.Count <= 0 && _currentStage == null) {
                this.End();
                return;
            }
            
            if (_currentStage == null)
                return;
            
            if (_currentStage.IsDone()) {
                this.ShiftNextStage();
                return;
            }
            
            _currentStage.Tick();
            ModifierCallback((action) => action.Tick());
        }




        public virtual void TryAddEntity(Entity spawned) {
            if (spawned is EntitySentient sentient)
                _activeEntities[sentient.GetEntityID()] = sentient;
        }

        //@author Talon J
        // Spawns the next entity in the wave
        // returns: the entity spawned, or null if failed to spawn
        //[!] this method does not respect the token budget [!]
        //it may return null even if there are enough tokens to spawn an entity
        public virtual (int, Entity) NextEntity() {
            if (!HasVacancy())
                return (0, null);
            
            TokenedEntity next = _catalog.NextByBudget(tokens);
            if (next == null) return (0, null);
            
            (SpawnPattern pat, int cost) = next.Unwrap();
            tokens -= cost;
            Entity spawned = pat.Spawn();

            if (spawned == null)
                return (0, null);
            
            TryAddEntity(spawned);
            
            return (next.GetCost(), spawned);
        }
        
        //@author Talon J
        // Spawns the next entity in the wave
        // returns: the entity spawned, or null if failed to spawn
        // respects the token budget; it will choose from a subset of entities to spawn based on available budget
        public virtual (int, Entity) NextEntityByBudget(int tokenBudget)
        {
            if (!HasVacancy())
                return (0, null);
            
            TokenedEntity next = _catalog.NextByBudget(Math.Min(tokenBudget, tokens));

            if (next == null) {
                return (0, null);
            }

            (SpawnPattern pat, int cost) = next.Unwrap();
            tokens -= cost;
            Entity spawned = pat.Spawn();

            if (spawned == null) {
                return (0, null);
            }

            if (spawned is EntitySentient sentient)
                _activeEntities[sentient.GetEntityID()] = sentient;
            

            return (next.GetCost(), spawned);
        }




        public bool RemoveModifier(ModifierType type)
        {
            if (!_currentModifiers.Contains(type)) return true;

            _currentModifiers.Remove(type);
            for (int i = _modifiers.Count - 1; i >= 0; i--) {
                if (_modifiers[i].GetModifierType() == type) {
                    ConcurrentModifier modifier = _modifiers[i];
                    modifier.OnExit();
                    _modifiers.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }


        public bool AddModifier(ConcurrentModifier modifier) {
            ModifierType type = modifier.GetModifierType();
            if (!_currentModifiers.Add(type)) return false;

            _modifiers.Add(modifier);
            modifier.OnEnter();
            return true;
        }

        
        
        
        private void ModifierCallback(Action<ConcurrentModifier> action) {
            for (int i = _modifiers.Count - 1; i >= 0; i--) {
                ConcurrentModifier modifier = _modifiers[i];
                action(modifier);
            }
        }
        
        
        
        
        

        //event handlers
        //--------------------------------------------------------------------


        //Event Handler
        private void OnEntityDeath(EntitySentient sentient) {
            _activeEntities.Remove(sentient.GetEntityID());
        }

        
        //------------------------------------------------------------------------------------------

        public Dictionary<int, EntitySentient> GetActiveEntities() {
            return _activeEntities;
        }

        public bool IsActive() {
            return _active;
        }

        public int GetInitialTokens() {
            return _initialTokens;
        }

        public bool IsSpent() {
            return !_catalog.Affordable(tokens);
        }

        public bool Affordable(int tok) {
            return _catalog.Affordable(tok);
        }

        public bool HasVacancy() {
            return _activeEntities.Count < _maxEntities;
        }

        public bool HasVacancy(int spots) {
            return _maxEntities - _activeEntities.Count >= spots;
        }

        public bool IsVacant() {
            return _activeEntities.Count <= 0;
        }

        
        
    }
    
    
    
    
    //------------------------------------------------------------------------------------------------------

    // WRAPPER FOR WEIGHTED ITEM
    // it would be quite annoying to write out a bunch of weighted items and add the token cost on top
    // wow this looks ugly, but it works
    public class TokenedEntity : WeightedItem<SpawnPattern> {
      
        private int _tokenCost;

        public int GetCost() {
            return _tokenCost;
        }
        
        public (SpawnPattern entity, int token) Unwrap() {
            return (GetItem(), GetCost());
        }

        public TokenedEntity(SpawnPattern pattern, int tokenCost, double weight) : base(pattern, weight)
        {
            if (tokenCost <= 0)
                throw new Exception("[TokenedEntity] Attempted to create a TokenedEntity with tokenCost <= 0 (Please rethink the token cost if you need it to be 0)");
            
            this._tokenCost = tokenCost;
        }
        


    }
    
    
    //@author Wilson
    //edited by Talon
    public class WeightedRandomEntity : WeightedRandom<SpawnPattern, TokenedEntity>
    {
        public WeightedRandomEntity(List<TokenedEntity> items = null) : base(items) { }

        public override void Add(TokenedEntity item) {
            base.Add(item);
            
            items.Sort((token1, token2) => {
                return token1.GetCost() > token2.GetCost() ? 1 : -1;
            });
        }


        //@author Talon
        [CanBeNull]
        public TokenedEntity NextByBudget(int tokens) {
            int maxIndex = ConstrainByBudget(tokens);
            if (maxIndex < 0) return null;
            return Limit(0, maxIndex);
        }


        public bool Affordable(int tokens) {
            return ConstrainByBudget(tokens) >= 0;
        }

        /*
         @author Talon J
         Binary search for index of tokened entity that is within budget for the wave stage
         returns the max index in the list for the tokened entity in the random that is within budget for spawning
         return -1 if none are within budget
         */
        private int ConstrainByBudget(int tokens) {
            if (tokens <= 0) return -1;

            if (items.Count == 1) {
                if (items[0].GetCost() <= tokens)
                    return 0;
                
                return -1;
            }
            

            if (items.Count <= 0)
                return -1;


            int maxIndex = items.Count - 1;
            int minIndex = 0;
            int candidate = maxIndex / 2;


            while (maxIndex > minIndex) {

                TokenedEntity item = items[candidate];
                if (item.GetCost() > tokens) {
                    maxIndex = candidate - 1;
                    candidate = (maxIndex - minIndex) / 2 + 1;
                    continue;
                }

                if (item.GetCost() < tokens) {

                    if (items[Math.Min(candidate + 1, items.Count)].GetCost() > tokens) {
                        return candidate;
                    }

                    minIndex = candidate + 1;
                    candidate = (maxIndex - minIndex) / 2 + (minIndex);
                    continue;
                }

                return candidate;
            }

            if (maxIndex == minIndex)
                return maxIndex;

            return candidate;
        }
        
        
    }
    
    
    
    
            // public void GenerateWave()
        // {
        //     // set up!
        //     if (tokens < 0) {tokens = 0;}
        //
        //     spawnList = new();
        //
        //     // Build the wave (build the spawn list)
        //
        //     // Get the smallest possible token cost (we want to not waste tokens)
        //     int? smallestCost = null;
        //     foreach (var entity in weightedEntities.GetItems())
        //     {
        //         TokenedEntity tokenedEntity = entity;
        //         int cost = tokenedEntity.GetToken();
        //         if (cost < smallestCost || smallestCost == null)
        //         {
        //             smallestCost = cost;
        //         }
        //     }
        //
        //     // Make sure we dont screw this up.
        //     if (smallestCost == null || smallestCost <= 0)
        //     {
        //         throw new System.Exception($"Failed to build wave");
        //     }
        //     
        //     // Stop when the remaining tokens cannot pull another entity
        //     int remainingTokens = tokens;
        //     while (remainingTokens >= smallestCost)
        //     {
        //         // roll a random entity
        //         TokenedEntity entityRolled = weightedEntities.GetNext();
        //         
        //         // if somehow it returns null we gotta stop
        //         if (entityRolled == null)
        //             break;
        //
        //         var entityData = entityRolled.Unwrap();
        //         // entity data consists of entity (the entity type) and token (the token cost)
        //
        //         if (entityData.token <= remainingTokens)
        //         {
        //             // Add to the spawn list and remove the token cost from the remaining tokens
        //             spawnList.Add(entityData.entity);
        //             remainingTokens -= entityData.token;
        //         }
        //     }
        //     // We can shuffle the spawnList if we wanted to.
        // }

    
    
}
