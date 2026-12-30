using Effect.Abstract;
using Entities.Unit;
using FX.Particle.Base;
using UnityEngine;

namespace Effect.EntityEffect
{
    
    //game design calls this effect vitalizing
    public class EffectLifesteal: Abstract.EntityEffect
    {

        private ParticleWrapperBase particle;
        public EffectLifesteal(EntityUnit affector, double duration, bool finite = true) : base(affector, duration, finite) { }


        public override void OnStart()
        {
            Renderer renderer = affector.GetRenderer();
            Vector2 pos = renderer.transform.position;
            
            particle = ParticleType.CHEVRON_INFINITE.Play(pos.x, pos.y);
            particle.SetScaledParent(renderer.transform);
        }


        public override void OnEnd()
        {
            //let it terminate gracefully so that particles don't immediately disappear
            particle.GetParticleSystem().Stop();
        }

        public override EffectType GetEffectType()
        {
            return EffectType.ENTITY_LIFESTEAL;
        }


        public override void PreImposeDamage(EntityUnit victim, ref float damage, ref bool isCancelled)
        {
            if (victim == affector) return;
            
            Vector2 pos = affector.transform.position;
            ParticleType.HEAL.Play(pos);
            affector.Heal(1);
        }
    }
}