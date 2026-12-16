using Effect.Abstract;
using Entities.Unit;

namespace Effect.EntityEffect
{
    public class EffectHacked: Abstract.EntityEffect {
        
        public EffectHacked(EntityUnit affector, double duration, bool finite = true) : base(affector, duration, finite) { }

        public override void OnStart() {
            
            
            affector.TakeDamage(2);
        }

        public override void OnEnd()
        {

        }

        public override EffectType GetEffectType()
        {
            return EffectType.ENTITY_TURRET_HACKED;
        }


        public override void PreUseSpell(ref SpellCastingData data, ref SpellTarget target, ref bool isCancelled) {
            isCancelled = true;
        }
    }
}