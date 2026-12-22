// Author: Angad -> Nov. 29, 2026
using System;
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
            currTarget = unit.mainTarget;
            attackCooldownTimer = attackCooldown;
        }

        public override bool Tick()
        {
            if (spellCaster == null) throw new ArgumentNullException("No spellcaster found");
            if (!RollProficiency()) return false;
            currTarget = unit.mainTarget;
            if (currTarget == null) return false;
            // checks attackCooldownTimer. If the countdown is greater than 0, continue counting down
            if (attackCooldownTimer > 0f) attackCooldownTimer -= Time.deltaTime;

            // if in range, try to attack
            else if (InAttackRange(currTarget, horizontalAttackRange, verticalAttackRange))
            {
                attackCooldownTimer = attackCooldown;
                return spellCaster.CastDeckSpell(2);
            }
            return false;
        }
    }
}