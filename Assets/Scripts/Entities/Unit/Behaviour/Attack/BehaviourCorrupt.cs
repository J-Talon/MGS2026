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

        private enum State
        {
            Moving,
            Charging,
            Cooldown
        }

        public float chargeDuration = 5f;
        public float cooldownDuration = 3f;
        private State state;
        private float timer;

        // For pooled entities that become re-enabled. This resets the state.
        private void OnEnable() => EnterState(State.Moving);

        public override bool Tick()
        {
            switch (state)
            {
                // Don't do anything until movement behaviours puts unit at border. Only then will state change.
                case State.Moving:
                    if (AtBorder()) EnterState(State.Charging);
                    return false;

                // Currently channelling terraforming action
                case State.Charging:
                    // No longer at border edge
                    if (!AtBorder())
                    {
                        EnterState(State.Moving);
                        return false;
                    }

                    timer -= Time.deltaTime;
                    if (timer > 0f) return false;
                    bool corrupted = Corrupt();
                    EnterState(State.Cooldown);
                    return corrupted;

                // Cooldown state before any other action can be done
                case State.Cooldown:
                    timer -= Time.deltaTime;
                    if (timer <= 0f) EnterState(State.Moving);
                    return false;
            }

            return false;
        }

        private bool AtBorder()
        {
            (Vector2Int min, _) = gridManager.GetEnemyGridBounds();
            return Vector2Int.RoundToInt(unit.GetPosition()).x == min.x;
        }

        private bool Corrupt()
        {
            return GridManager.instance.GetManipulator().RespectfulAdvanceTerritory(false);
        }

        private void EnterState(State next)
        {
            state = next;
            switch (state)
            {
                case State.Charging:
                    timer = chargeDuration;
                    break;
                case State.Cooldown:
                    timer = cooldownDuration;
                    break;
            }
        }
    }
}