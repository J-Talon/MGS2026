//who the fuck authored this file?
//edited by - Jordan Nov 08, 2026
//edited by - Jordan Nov 20, 2026

using System;
using Entities.Unit;
using FX.Particle.Base;
using Grid;
using UnityEngine;

namespace Entities.Projectile.ProjectileTypes
{
    class Bomb : EntityProjectile {
        public Vector2Int target;
        public Vector2Int start;
        public float height;
        private float nextHeight;
        

        public override void OnStart() {
            base.OnStart();
            var h = UnityEngine.Random.Range(height, height/2);
            nextHeight = h;
        }
       
        Vector2 CalculateTrajectory(Vector2Int start, Vector2Int end, float height, float time) {
            var startVec = new Vector2(start.x, start.y);
            var endVec = new Vector2(end.x, start.y);
            var delta = endVec - startVec;

            float deltaY = (new Vector2(0, end.y) - new Vector2(0, start.y)).y;

            // the total y distance scaled by the height
            var normalizedEndY = deltaY / height;

            // get a value perpendicular to direct path from start to end in order to create the illusion of fligh
            var tangent = (delta.x >= 0) ? Vector2.Perpendicular(delta.normalized) : -Vector2.Perpendicular(delta.normalized);

            //default arc that basically just has a vertex at y = 1
            float arc = 4.0f * time * (1.0f - time);

            //line that goes from start point to endpoint
            float riseY = normalizedEndY * time;

            // basically prevents a super high porabala when below
            var timeCurved = arc * (1.0f - normalizedEndY) + riseY;

            return tangent * (float)timeCurved * height + delta * time + startVec;
        }

        //do not call Despawn here, it will cause a stack over flow
        void DamageTile(IGridSystemView gridView, Vector2Int pos) {
            EntityUnit entity = gridView.GetEntityAtTilePosition(pos);
            if (entity == null) return; 
            this.OnEntityHit(entity);
        }

        
        
        
        //do not call Despawn here, it will cause a stack over flow
        public override void OnEntityHit(EntityUnit hit)
        {
            if (!IsHostile(hit)) {
                return;
            }
            
            bool isCancelled = false;
            if (shooter != null && shooter is EntityUnit unit) {
                unit.Effects.EffectCallback((effect) => effect.PreImposeDamage(hit, ref functionalDamage, ref isCancelled));
            }
            
            if (isCancelled) {
                return;
            }
            
            hit.TakeDamage(functionalDamage);

        }


        
        
        public override void Despawn() {
            ParticleType.SPARK.Play(target.x, target.y, -1);

            IGridSystemView gridView = GridManager.instance;
            DamageTile(gridView, target);
            DamageTile(gridView, target + new Vector2Int(0, 1));
            DamageTile(gridView, target + new Vector2Int(0, -1));
            DamageTile(gridView, target + new Vector2Int(1, 0));
            DamageTile(gridView, target + new Vector2Int(-1, 0));
            base.Despawn();
        }

        public override void Tick() { 
        
            base.Tick();
            var lifeSpan = Time.time - spawnTime;

            Debug.Assert(maxLifeSpan != 0);

            var deathPercent = lifeSpan / maxLifeSpan;

            // update position based on trajectory
            var traj = CalculateTrajectory(start, target, nextHeight, deathPercent);
            transform.position = new Vector3(traj.x, traj.y, -1);
        }
    }
}
/*
CHANGELOG
///
Jordan Nov 08, 2026
added a SetDamage() function so the bomb spells can have different direct lob hit damage

///
Jordan - Nov 20, 2026
fixed the damageTile stuff to properly damange hostile entities, instead of any entity at all
*/
