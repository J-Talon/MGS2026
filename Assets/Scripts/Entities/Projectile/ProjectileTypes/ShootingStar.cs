//author Jordan - Dec 17, 2026
//edited by Jordan - Dec 24, 2026

using Entities.Unit;
using System;
using UnityEngine;

namespace Entities.Projectile.ProjectileTypes
{
    public class ShootingStar : EntityProjectile
    {
        private Vector2 velocity; //speed
        private float travelTimer; //timer for how long the ShootingStar travels for
        private Action onImpact; //the action the ShootingStar does when it lands
        public Sprite[] sprites; //holds the sprites we want to randomize because its fun

        //commences the shooting of the star, aka it sets some stuff and maths some stuff. For its uses, see SpellActionEndless.cs 
        public void StartShootingStar(Vector2 meteorStart, Vector2 meteorTarget, float meteorTravelTime, Action landingAction)
        {
            travelTimer = meteorTravelTime;
            velocity = (meteorTarget - meteorStart) / meteorTravelTime;
            onImpact = landingAction;
        }

        public override void Tick()
        {
            base.Tick();

            travelTimer = travelTimer - Time.deltaTime; //countdown

            if (travelTimer <= 0)
            {
                //done travel, so despawn, do the action its supposed to do when it lands (the landing is just a well timed despawn, doesnt actually "impact")
                //basically, the ShootingStar conveniently timer finishes when it reaches the grid its supposed to "impact" on. Lovely jank
                Despawn(); 
                onImpact();
                return;
            }

            MoveProjectileSmooth(velocity * Time.deltaTime); //move the ShootingStar
        }

        //forced to have this, idk what to put in there right now
        public override void OnEntityHit(EntityUnit hit)
        {
            //
        }

        //randomize the sprite because its fun
        public void RandomSprite()
        {
            SpriteRenderer spriteRend = gameObject.GetComponent<SpriteRenderer>();

            spriteRend.sprite = sprites[UnityEngine.Random.Range(0, sprites.Length)];
        }
    }
}

/*
CHANGELOG
///
Jordan - Dec 24, 2026

Added the ability to randomize the sprite because its fun
*/
