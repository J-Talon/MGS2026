using Effect.Abstract;
using Entities.Abstract;
using Entities.Unit;

namespace Effect.EntityEffect
{
    public class EffectEnraged: Abstract.EntityEffect
    {
        public EffectEnraged(EntityUnit affector, double duration, bool finite = true) : base(affector, duration, finite) { }

        public override void OnStart()
        {
            
        }


        public override void OnEnd()
        {
            
        }

        public override EffectType GetEffectType() {
            return EffectType.ENTITY_ENRAGED;
        }


        public override void PreImposeDamage(Entity victim, ref float damage, ref bool isCancelled) {
            damage *= 1.5f;
        }


        public override void PreReceiveDamage(Entity damager, ref float damage, ref bool isCancelled) {
            damage *= 2f;
        }
    }
}