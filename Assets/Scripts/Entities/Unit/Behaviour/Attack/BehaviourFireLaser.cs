// Author: Angad -> Nov. 29, 2026
using Entities.Abstract;
using Entities.Projectile.ProjectileTypes;
using Unity.Mathematics;
using UnityEngine;

namespace Entities.Unit.Behaviour.Attack
{
    [RequireComponent(typeof(EnemySpellCaster))]
    public class BehaviourFireLaser : EntityBehaviour
    {
        public override BehaviourAction BehaviourAction { get; } = BehaviourAction.Attack;
        public override BehaviourType BehaviourType { get; } = BehaviourType.Offensive;
        public override BehaviourPriority BehaviourPriority { get; } = BehaviourPriority.Medium;

        // range in where the enemy can launch an attack
        [Range(0, 10)] public int horizontalAttackRange = 10;
        [Range(0, 10)] public int verticalAttackRange = 10;
        [field: SerializeField] private float attackCooldown = 10f;

        private float attackCooldownTimer;

        private EnemySpellCaster spellCaster;

        private EntityUnit currTarget;

        void Start()
        {
            spellCaster = GetComponent<EnemySpellCaster>();
            currTarget = unit.target;
            attackCooldownTimer = attackCooldown;
        }

        public override bool Tick()
        {
            if (spellCaster == null) spellCaster = GetComponent<EnemySpellCaster>();
            if (!RollProficiency()) return false;
            currTarget = unit.target;
            if (currTarget == null) return false;
            // checks attackCooldownTimer. If the countdown is greater than 0, continue counting down
            if (attackCooldownTimer > 0f) attackCooldownTimer -= Time.deltaTime;

            // if in range, try to attack
            else if (InAttackRange())
            {
                attackCooldownTimer = attackCooldown;
                return spellCaster.CastDeckSpell(2);
            }
            return false;
        }

        // calculate if the target is within the entity's range
        private bool InAttackRange()
        {
            if (currTarget == null) return false;

            float horizontalDistance = math.abs(unit.GetPosition().x - currTarget.GetPosition().x);
            float verticalDistance = math.abs(unit.GetPosition().y - currTarget.GetPosition().y);

            if (horizontalDistance > horizontalAttackRange || verticalDistance > verticalAttackRange) return false;
            return true;
        }
    }
}