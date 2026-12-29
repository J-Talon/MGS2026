using Effect.Abstract;
using Entities.Abstract;
using UnityEngine;

namespace Entities.Unit.Boss
{
    public class BossComplexPart: BaseBossComponent
    {
        

        public override void Tick() {
            
            //if it is in formation, let the formation control movement
            if (formation == null) {
                base.Tick();
                return;
            }
            
            //when it is in formation, effects, damage, etc should be passed
            //to the core instead
            
        }
        
        
        
        
        public override bool BlocksTerraform() {
            return true;
        }

        public override void TerminalTerraformReaction() {
            float damage = maxHealth / 10f;
            TakeDamage(damage);
        }
        

        public override bool AddEffect(EntityEffect effect) {
            if (formation == null)
                return base.AddEffect(effect);

            return formation.GetCore().AddEffect(effect);
        }

        public override bool TakeDamage(float attackDamage, Entity source)
        {
            if (formation == null)
                return base.TakeDamage(attackDamage, source);

            return formation.GetCore().TakeDamage(attackDamage, source);
        }

        public override bool Heal(float amount)
        {
            if (formation == null)
                return base.Heal(amount);

            return formation.GetCore().Heal(amount);
        }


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


        public override Renderer GetRenderer() {
            if (formation != null)
                return formation.GetCore().GetRenderer();
            return base.GetRenderer();

        }
    }
}