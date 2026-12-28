using Effect.Abstract;
using Effect.EntityEffect;
using Entities.Unit;
using FX.Particle.Base;
using Grid;
using UnityEngine;

namespace Effect.GridEffect
{
    /*
     *@author Talon J
     * 
     */
    public class EffectBurning: Abstract.GridEffect
    {

        private ParticleWrapperBase particle;
        
        public EffectBurning(GridCell affector, double duration, bool finite) : base(affector, duration, finite) { }

        public override void OnStart()
        {

            Renderer renderer = affector.GetEffectRenderer();

            Vector3 position = renderer.transform.position;
            particle = ParticleType.FIRE.Play(position.x, position.y);
            particle.SetScaledParent(renderer.transform);
        }

        public override void OnEnd() {
            particle.GetParticleSystem().Stop();
        }


        public override void OnEntityEnter(EntityUnit unit) {
            unit.AddEffect(new EffectOnFire(unit, duration));
        }


        public override EffectType GetEffectType() {
            return EffectType.GRID_BURNING;
        }
    }
}