using Entities.Unit.Behaviour;
using UnityEngine;

namespace Entities.Unit.Boss
{
    public class EntitySmear: EntitySentient
    {
        
        
        
        
        
        
        public override bool MoveUnitSnappy(Vector2Int deltaMovement)
        {
            return true;
        }
    }
}