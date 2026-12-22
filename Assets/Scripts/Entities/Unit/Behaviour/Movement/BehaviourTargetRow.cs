/// Author: Angad -> Nov. 28, 2026

using System;
using System.Collections.Generic;
using Entities.Abstract;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

// Random enemy movement, attatch to 
namespace Entities.Unit.Behaviour.Movement
{
    public class BehaviourTargetRow : EntityBehaviour
    {
        public override BehaviourAction BehaviourAction { get; } = BehaviourAction.Move;
        public override BehaviourType BehaviourType { get; } = BehaviourType.Offensive;
        public override BehaviourPriority BehaviourPriority { get; } = BehaviourPriority.Medium;

        private EntityUnit currTarget;

        // overrided tick function
        public override bool Tick()
        {
            if (!RollProficiency()) return false;
            currTarget = unit.mainTarget;
            if (currTarget == null) return false;
            return TargetRow(unit);
        }

        // Close in on the row that the target is on
        private bool TargetRow(EntityUnit unit)
        {
            if (currTarget.GetPosition().y > unit.GetPosition().y) return unit.MoveUp();
            else if (currTarget.GetPosition().y < unit.GetPosition().y) return unit.MoveDown();
            return false;
        }

        
    }
}

/*
CHANGELOG
///
Jordan - November 27, 2026

checks for EnemySpellCaster now to see if they can cast a spell or not because they are inactionable or not
*/