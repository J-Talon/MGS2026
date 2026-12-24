using Entities.Abstract;
using Entities.Unit.Behaviour;
using UnityEngine;

namespace Entities.Unit.Boss
{
    public class BossComponent: EntitySentient
    {
        
        protected EntityFormation formation;


        public override void Setup(bool friendly, EntityType type)
        {
            base.Setup(friendly, type);
            formation = null;
        }

        public void EnterFormation(EntityFormation form) {
            this.formation = form;
            formation.AddPart(this);
        }


        public void LeaveFormation() {
            if (formation == null)
                return;
            formation.RemovePart(this);
            formation = null;
        }


        public override void Tick() {
            
            //if it is in formation, let the formation control movement
            if (formation == null) {
                base.Tick();
                return;
            }
            
            //when it is in formation, effects, damage, etc should be passed
            //to the core instead
            
        }
        


        //-------------------------------------------

        public override bool MoveUp()
        {
            if (formation != null)
                return false;

            return base.MoveUp();
        }

        public override bool MoveDown()
        {
            if (formation != null)
                return false;

            return base.MoveDown();
        }

        public override bool MoveLeft()
        {
            if (formation != null)
                return false;

            return base.MoveLeft();
        }

        public override bool MoveRight()
        {
            if (formation != null)
                return false;

            return base.MoveRight();
        }

        public override bool TryMoving(Vector2Int dir)
        {
            if (formation != null)
                return false;
            
            return base.TryMoving(dir);
        }
    }
}