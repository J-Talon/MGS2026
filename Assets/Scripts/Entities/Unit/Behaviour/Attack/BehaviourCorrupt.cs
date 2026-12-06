// Author: Jeremy

using Grid;
using UnityEngine;

namespace Entities.Unit.Behaviour.Attack
{
    /// <summary>
    /// If entity is on the left enemy border then charge a corruption on friendly right most column.
    /// If not stopped then column will be converted.
    /// Friendly turrets and collectibles will be destroyed.
    /// Players will be pushed back.
    /// </summary>
    public class BehaviourCorrupt : EntityBehaviour
    {
        public override BehaviourAction BehaviourAction { get; } = BehaviourAction.Attack;
        public override BehaviourType BehaviourType { get; } = BehaviourType.Offensive;
        public override BehaviourPriority BehaviourPriority { get; } = BehaviourPriority.High;
        private readonly IGridSystemView gridManager = GridManager.instance;

        // Charge up time for executing attack
        public float chargeDuration = 5f;
        private float chargeTimer;

        void Start()
        {
            chargeTimer = chargeDuration;
        }

        public override bool Tick()
        {
            return false;
        }

        private bool Corrupt()
        {
            return false;
        }

        /// <summary>
        /// Clear player turrets and collectibles. Push players back.
        /// </summary>
        private void Cleanup()
        {
        }
    }
}