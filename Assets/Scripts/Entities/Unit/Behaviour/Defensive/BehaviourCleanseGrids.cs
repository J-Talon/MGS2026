//  Auther: Angad

using Grid;
using UnityEngine;

namespace Entities.Unit.Behaviour.Defend
{
    public class BehaviourCleanseGrids : EntityBehaviour
    {
        public override BehaviourAction BehaviourAction { get; } = BehaviourAction.Defend;
        public override BehaviourType BehaviourType { get; } = BehaviourType.Defensive;
        public override BehaviourPriority BehaviourPriority { get; } = BehaviourPriority.High;
        private readonly IGridSystemView gridManager = GridManager.instance;

        public float cooldown = 1f;
        private float timer;

        protected override void Initialize()
        {
            timer = cooldown;
        }

        public override bool Tick()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return false;
            CheckGridArea(Vector2Int.RoundToInt(unit.GetPosition()));
            return true;
        }

        // Cleanses a single given valid grid
        private bool CleanseGrid(Vector2Int pos)
        {
            GridCell cell = gridManager.GetTileAtPosition(pos);
            if (!cell) return false;
            cell.RemoveEffects();
            return true;
        }

        // Check 3x3 area around the given pos
        private void CheckGridArea(Vector2Int pos)
        {
            for (int x = pos.x - 1; x <= pos.x + 1; x++)
            {
                for (int y = pos.y - 1; y <= pos.y + 1; y++)
                {
                    CleanseGrid(new Vector2Int(x,y));
                }
            }
        }
    }
}
