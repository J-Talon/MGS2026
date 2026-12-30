using Effect.Abstract;
using Entities.Abstract;
using Entities.Unit;
using FX.Particle.Base;
using UnityEngine;

namespace Effect.EntityEffect
{
    public class EffectHacked: Abstract.EntityEffect
    {

        private ParticleWrapperBase _particle1;
        private ParticleWrapperBase _particle2;
        private Renderer _renderer;
        private Color _original;
        
        public EffectHacked(EntityUnit affector, double duration, bool finite = true) : base(affector, duration, finite) { }

        public override void OnStart()
        {
            
            if (affector.GetEntityType().GetEntityClassification() != EntityClassification.Turret) {
                isSpent = true;
                return;
            }

            _renderer = affector.GetRenderer();

            Vector2 pos = _renderer.transform.position;
            
            _particle1 = ParticleType.LIGHTNING1.Play(pos);
            _particle2 = ParticleType.LIGHTNING2.Play(pos);
            _particle1.SetScaledParent(_renderer.transform);
            _particle2.SetScaledParent(_renderer.transform);
            affector.TakeDamage(2);
            
            _original = _renderer.material.color;
            _renderer.material.color = new Color(0.5f, 0.5f, 0.5f, 1);
        }

        public override void OnEnd() {
            _particle1.Clear();
            _particle2.Clear();


            if (_renderer == null)
                return;

            _renderer.material.color = _original;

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