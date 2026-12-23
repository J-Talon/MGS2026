/// Author: Angad 

using Entities.Abstract;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

// base behaviour abstract class, other's inherit from this
// requires EnemyBase to be attatched

namespace Entities.Unit.Behaviour
{
    // Actions an enemy typically can perform
    public enum BehaviourAction
    {
        Move,
        Attack,
        Defend,
        None,
    }

    // Currently not used, but can be used to categorize behaviours in the future
    public enum BehaviourType
    {
        Offensive,
        Defensive,
        Neutral,
    }

    // Priority for which behaviours should take precedence
    public enum BehaviourPriority
    {
        High,
        Medium,
        Low,
    }

    [RequireComponent(typeof(EntitySentient))]
    public abstract class EntityBehaviour : MonoBehaviour
    {
        protected EntitySentient unit;

        // Define these in your subclasses. Otherwise default to below. See movement behaviours as examples.
        [Header("Classifications")]
        public virtual BehaviourAction BehaviourAction { get; } = BehaviourAction.None;
        public virtual BehaviourType BehaviourType { get; } = BehaviourType.Neutral;
        public virtual BehaviourPriority BehaviourPriority { get; } = BehaviourPriority.Medium;
        [Range(0f, 1f)] public float Proficiency = 1f; // High proficiency dicates a higher chance of the behaviour to take place

        private void Awake()
        {
            unit = GetComponent<EntitySentient>();
            this.Initialize();
        }

        protected virtual void Initialize() { }

        // tick function all behaviours will need
        public abstract bool Tick();

        // roll to determine if the behaviour should be executed based on proficiency
        public bool RollProficiency()
        {
            float roll = Random.Range(0f, 1f);
            // Debug.Log($"Rolling for proficiency: {Proficiency}, rolled: {roll}");
            if (roll <= Proficiency) return true;
            return false;
        }

        // calculate if the target is within the entity's range
        public bool InAttackRange(EntityUnit currTarget, int horizontalAttackRange, int verticalAttackRange)
        {
            if (currTarget == null) return false;

            float horizontalDistance = math.abs(unit.GetPosition().x - currTarget.GetPosition().x);
            float verticalDistance = math.abs(unit.GetPosition().y - currTarget.GetPosition().y);

            if (horizontalDistance > horizontalAttackRange || verticalDistance > verticalAttackRange) return false;
            return true;
        }
    }
}