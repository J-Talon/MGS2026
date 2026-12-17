// Authors: [Jacky, Jeremy, Mark]

using Entities.Abstract;
using Entities.Projectile.Interfaces;
using Entities.Unit;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Projectile
{
    /// <summary>
    /// Base projectile class. Will make use of composition for specific behaviours
    /// </summary>
    public abstract class EntityProjectile : Entity, IProjectileMoveGrid, IProjectileMoveSmooth
    {
        
        
        //the original damage of the projectile
        [FormerlySerializedAs("damage")] [field: SerializeField] protected readonly float baseDamage = 10f;
        
        
        protected float functionalDamage;  //damage that is modifiable for use with effects, etc
        //this should be the ACTUAL damage that is applied. Don't use baseDamage
        
        [CanBeNull] protected Entity shooter = null;
        

        
        
        
        /// <summary>
        /// Implementation of continuous movement
        /// </summary>
        /// <param name="deltaMovement"></param>
        public void MoveProjectileSmooth(Vector2 deltaMovement)
        {
            gameObject.transform.position = gameObject.transform.position + (Vector3)deltaMovement;
        }

        /// <summary>
        /// Implementation of grid based movement (int)
        /// </summary>
        /// <param name="deltaMovement"></param>
        public void MoveProjectileGridSnap(Vector2Int deltaMovement)
        {
            gameObject.transform.position = gameObject.transform.position + (Vector3Int)deltaMovement;
            //call validation method here or smth
        }

        public void SetShooter(Entity shootingEntity) {
            this.shooter = shootingEntity;
        }

        
        [CanBeNull]
        public Entity GetShooter() {
            return shooter;
        }


        public override void Setup(bool friendly, EntityType type) {
            base.Setup(friendly, type);
            this.functionalDamage = baseDamage;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public override void OnStart() { }


        public abstract void OnEntityHit(EntityUnit hit);


        public void SetDamage(float damage) {
            this.functionalDamage = damage;
        }



        public override void Tick() {
            if (maxLifeSpan > 0f && Time.time - spawnTime >= maxLifeSpan) {
                Despawn();
            }
        }


        public override void Despawn() {
            this.ResetToOriginal();
            base.Despawn();
        }


        public override void ResetToOriginal() {
            base.ResetToOriginal();
            this.functionalDamage = baseDamage;
        }
    }
}   
