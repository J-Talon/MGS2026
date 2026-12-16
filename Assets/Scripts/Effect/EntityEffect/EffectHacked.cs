using Effect.Abstract;
using Entities.Abstract;
using Entities.Unit;
using Entities.Unit.Behaviour;
using FX.Particle.Base;
using UnityEngine;

namespace Effect.EntityEffect
{
    public class EffectHacked: Abstract.EntityEffect
    {

        private ParticleWrapperBase particle1;
        private ParticleWrapperBase particle2;
        private Renderer renderer;
        private Color original;
        
        public EffectHacked(EntityUnit affector, double duration, bool finite = true) : base(affector, duration, finite) { }

        public override void OnStart()
        {
            
            if (affector.GetEntityType().GetEntityClassification() != EntityClassification.Turret) {
                isSpent = true;
                return;
            }

            particle1 = ParticleType.LIGHTNING1.Play(affector.GetPosition());
            particle2 = ParticleType.LIGHTNING2.Play(affector.GetPosition());
            particle1.SetScaledParent(affector.transform);
            particle2.SetScaledParent(affector.transform);
            affector.TakeDamage(2);
            
            renderer = affector.GetComponent<Renderer>();
            if (renderer == null) return;

            original = renderer.material.color;
            renderer.material.color = new Color(0.5f, 0.5f, 0.5f, 1);
        }

        public override void OnEnd() {
            particle1.Clear();
            particle2.Clear();


            if (renderer == null)
                return;

            renderer.material.color = original;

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