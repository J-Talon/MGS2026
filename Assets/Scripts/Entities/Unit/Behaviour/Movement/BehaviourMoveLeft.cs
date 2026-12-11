// Author: Jeremy

using UnityEngine;
using Grid;

namespace Entities.Unit.Behaviour.Movement
{
    /// <summary>
    /// Specifically used for corruptor enemy. Unit will try to move as left as possible until it reaches the border
    /// </summary>
    public class BehaviourMoveLeft : EntityBehaviour
    {
        public override BehaviourAction BehaviourAction { get; } = BehaviourAction.Move;
        public override BehaviourType BehaviourType { get; } = BehaviourType.Offensive;
        public override BehaviourPriority BehaviourPriority { get; } = BehaviourPriority.High;
        private readonly IGridSystemView gridManager = GridManager.instance;

        public override bool Tick()
        {
            if (!RollProficiency()) return false;
            return MoveLeft();
        }

        private bool MoveLeft()
        {
            // current entities' position (rounded)
            Vector2Int currentPosition = Vector2Int.RoundToInt(unit.GetPosition());

            // bounds of where enemies can move
            (Vector2Int bottomLeft, Vector2Int topRight) = gridManager.GetEnemyGridBounds();
            int borderX = bottomLeft.x; // first enemy column

            if (currentPosition.x <= borderX) return false; // already at the border

            // Attempt to move left
            bool moved = false;
            moved = unit.MoveLeft();

            // Attempt to move up or down
            if (!moved)
            {
                bool moveUpFirst = Random.value < 0.5f;
                moved = moveUpFirst ? (unit.MoveUp() || unit.MoveDown()) : (unit.MoveDown() || unit.MoveUp());
            }

            return moved;
        }
    }
}