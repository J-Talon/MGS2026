using Effect.Abstract;
using Entities.Unit;
using FX.Particle.Base;
using Grid;
using UnityEngine;

namespace Effect.EntityEffect
{
    public class EffectThorns: Abstract.EntityEffect
    {
        
        public EffectThorns(EntityUnit affector, double duration, bool finite = true) : base(affector, duration, finite) { }

        public override void OnStart()
        {

        }

        public override void OnEnd()
        {

        }


        public override EffectType GetEffectType()
        {
            return EffectType.ENTITY_THORNS;
        }


        public override void PreOnGridMove(GridCell oldCell, GridCell newCell, Vector2Int moveDir, ref bool isCancelled) {
            Vector2 pos = affector.GetPosition();
            ParticleType.CHEVRON.Play(pos);
            affector.TakeDamage(1);
        }
    }
}