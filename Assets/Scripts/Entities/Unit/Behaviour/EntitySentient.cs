/// Author: Angad
// Modified: Talon J for refactoring, add entity death event
using UnityEngine;
using System.Collections.Generic;
using System;
using Entities.Abstract;
using Event;
using Random = UnityEngine.Random;
using Unity.Mathematics;

namespace Entities.Unit.Behaviour
{
    /// <summary>
    /// Base enemy class, attatch to enemy game objects
    /// </summary>
    public class EntitySentient : EntityUnit
    {
        // holds enemy behaviours such as random movement, attacking, etc.
        private readonly Dictionary<BehaviourPriority, List<EntityBehaviour>> movementBehaviours = new Dictionary<BehaviourPriority, List<EntityBehaviour>>();
        private readonly Dictionary<BehaviourPriority, List<EntityBehaviour>> attackBehaviours = new Dictionary<BehaviourPriority, List<EntityBehaviour>>();
        private readonly Dictionary<BehaviourPriority, List<EntityBehaviour>> defendBehaviours = new Dictionary<BehaviourPriority, List<EntityBehaviour>>();

        public EntityUnit mainTarget;

        private List<EntityDrop> _drops = new  List<EntityDrop>();

        // the % chance for the entity to move, default is 0.5f, meaning 50% chance to move when it can
        [SerializeField] [Range(0f, 1f)] private float chanceToMove = 0.5f;

        public void AddDrop(EntityDrop drop) {
            _drops.Add(drop);
        }

        public List<EntityDrop> GetDrops() {
            return _drops;
        }


        public override void Despawn() {
            GameplayEvents.EntityEvents.EntityDeathEvent.CallEvent(this);
            base.Despawn();
        }

        private void OnEnable()
        {
            PlayerController.playerMoved += GetTarget;
        }

         private void OnDisable()
        {
            PlayerController.playerMoved -= GetTarget;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Awake()
        {
            base.Awake();
            
            GetTarget();

            // initialize dictionaries with empty arrays for each priority level
            foreach (BehaviourPriority priority in System.Enum.GetValues(typeof(BehaviourPriority)))
            {
                movementBehaviours[priority] = new List<EntityBehaviour>();
                attackBehaviours[priority] = new List<EntityBehaviour>();
                defendBehaviours[priority] = new List<EntityBehaviour>();
            }

            // add attached behaviours to the appropriate dictionary based on their action and priority
            EntityBehaviour[] behaviours = GetComponents<EntityBehaviour>();
            foreach (EntityBehaviour ebehaviour in behaviours)
            {
                switch (ebehaviour.BehaviourAction)
                {
                    case BehaviourAction.Move:
                        movementBehaviours[ebehaviour.BehaviourPriority].Add(ebehaviour);
                        break;
                    case BehaviourAction.Attack:
                        attackBehaviours[ebehaviour.BehaviourPriority].Add(ebehaviour);
                        break;
                    case BehaviourAction.Defend:
                        defendBehaviours[ebehaviour.BehaviourPriority].Add(ebehaviour);
                        break;
                    default:
                        Debug.LogWarning($"Unknown behaviour action: {ebehaviour.BehaviourAction} for entity: {gameObject.name}");
                        break;  //throw an exception here instead please
                }
            }
        }

        public override void Tick()
        {
            base.Tick();

            if (!isAlive)
                return;

            // checks the movementCooldownTimer. If the countdown is greater than 0, continue counting down
            if (GetMovementCooldownTimer() > 0f) SetMovementCooldownTimer(GetMovementCooldownTimer() - Time.deltaTime);
            else
            {
                ResetMovementCooldownTimer();

                // only move if both the cooldowntimer is 0 or less, and is lucky enough to move based on set chanceToMove value
                float roll = Random.Range(0f, 1f);
                if (roll <= chanceToMove)
                {
                    // Execute movement behaviours based on their priority and proficiency
                    ExecuteBehaviours(BehaviourAction.Move, movementBehaviours);   
                }
            }

            // Tick defend behaviours based on their priority and proficiency
            ExecuteBehaviours(BehaviourAction.Defend, defendBehaviours);

            // Tick attack behaviours based on their priority and proficiency
            ExecuteBehaviours(BehaviourAction.Attack, attackBehaviours);
        }

        // Get the target, for now the best target is the closest one,
        public void GetTarget()
        {
            EntityUnit target = null;

            // Collections of all turrets and players
            IReadOnlyCollection<Entity> turrets = EntityManager.GetInstance().GetTurrets();
            IReadOnlyCollection<Entity> players = EntityManager.GetInstance().GetPlayers();
            IReadOnlyCollection<Entity> enemies = EntityManager.GetInstance().GetEnemyUnits();
            
            float minDistance = 1000f; // high number so first instance of turret or player is the first potential target

            if (!isFriendly)
            {
                // Go through each turret and player and find the closest one to the enemy
                foreach (EntityUnit turret in turrets)
                {
                    Vector3 turretPos = turret.GetPosition();
                    if ((turretPos - this.GetPosition()).magnitude < minDistance)
                    {
                        minDistance = (turretPos - this.GetPosition()).magnitude;
                        target = turret;
                    }
                }
                
                foreach (EntityUnit player in players)
                {
                    Vector3 playerPos = player.GetPosition();
                    if ((playerPos - GetPosition()).magnitude < minDistance)
                    {
                        minDistance = (playerPos - GetPosition()).magnitude;
                        target = player;
                    }
                }
            }
            else // for turrets
            {
                foreach (EntityUnit enemy in enemies)
                {
                    Vector3 enemyPos = enemy.GetPosition();
                    if ((enemyPos - GetPosition()).magnitude < minDistance)
                    {
                        minDistance = (enemyPos - GetPosition()).magnitude;
                        target = enemy;
                    }
                }
            }

            // closest to the enemy is now the target
            mainTarget = target;
            // Debug.Log("Target: " + mainTarget);
        }

        private void ExecuteBehaviours(BehaviourAction action, Dictionary<BehaviourPriority, List<EntityBehaviour>> behavioursDict)
        {
            bool hasExecuted = false;
            foreach (BehaviourPriority priority in System.Enum.GetValues(typeof(BehaviourPriority)))
            {
                List<Func<bool>> behaviours = new List<Func<bool>>();
                foreach (EntityBehaviour behaviour in behavioursDict[priority])
                {
                    // Add to list if component is enabled
                    if (behaviour.enabled) behaviours.Add(behaviour.Tick);
                }

                while (behaviours.Count > 0)
                {
                    // choose random number from possible number of valid behaviours
                    int index = Random.Range(0, behaviours.Count);
                    Func<bool> behaviour = behaviours[index];
                    behaviours.RemoveAt(index);

                    // Execute the behaviour
                    hasExecuted = behaviour();
                  //   Debug.Log($"Executed behaviour: {behaviour.Method.DeclaringType.Name}");
                    if (hasExecuted && action == BehaviourAction.Move) break; // if a movement successfully executed, don't tick the rest
                }
                if (hasExecuted && action == BehaviourAction.Move) break; // if a movement successfully executed, don't tick the rest
            }
        }
    }
}
