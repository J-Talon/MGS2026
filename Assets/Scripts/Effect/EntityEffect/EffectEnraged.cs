using Effect.Abstract;
using Entities.Abstract;
using Entities.Unit;
using FX.Particle.Base;
using UnityEngine;

namespace Effect.EntityEffect
{
    public class EffectEnraged: Abstract.EntityEffect
    {
        private ParticleWrapperBase _particle;
        public EffectEnraged(EntityUnit affector, double duration, bool finite = true) : base(affector, duration, finite) { }

        public override void OnStart()
        {
            Renderer renderer = affector.GetRenderer();
            Vector3 pos = renderer.transform.position;
            
            _particle = ParticleType.ENRAGED.Play(pos.x, pos.y);
            _particle.SetScaledParent(renderer.transform);
        }


        public override void OnEnd()
        {
            _particle.GetParticleSystem().Stop();
        }

        public override EffectType GetEffectType() {
            return EffectType.ENTITY_ENRAGED;
        }


        public override void PreImposeDamage(EntityUnit victim, ref float damage, ref bool isCancelled) {
            damage *= 1.5f;
        }


        public override void PreReceiveDamage(Entity damager, ref float damage, ref bool isCancelled) {
            damage *= 2f;
        }
    }
}