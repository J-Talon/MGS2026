using Entities.Abstract;
using Entities.Unit.Behaviour;
using UnityEngine;

namespace Entities.Unit.Boss
{
    public abstract class BaseBossComponent: EntitySentient
    {
        
        protected EntityFormation formation;


        public override void Setup(bool friendly, EntityType type)
        {
            base.Setup(friendly, type);
            formation = null;
        }

        public override void Despawn() {
            base.Despawn();
            formation = null;
        }


        //todo:
        //transfer effects to formation & clear from current
        //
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
        
        


        //-------------------------------------------
        
    }
}