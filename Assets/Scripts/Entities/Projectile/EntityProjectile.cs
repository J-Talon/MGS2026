// Authors: [Jacky, Jeremy, Mark]

using Entities.Abstract;
using Entities.Projectile.Interfaces;
using UnityEngine;

namespace Entities.Projectile
{
    /// <summary>
    /// Base projectile class. Will make use of composition for specific behaviours
    /// </summary>
    public class EntityProjectile : Entity, IProjectileMoveGrid, IProjectileMoveSmooth
    {
        
        
        [field: SerializeField] protected float damage = 10f;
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



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public override void OnStart() { }


        public override void Tick()
        {
            if (maxLifeSpan > 0f && Time.time - spawnTime >= maxLifeSpan)
            {
                Despawn();
            }
        }
    }
}   
