//author - Jordan -> Nov 13, 2026
//edited - Jordan -> Dec 24, 2026

using Entities.Abstract;
using Entities.Projectile.ProjectileTypes;
using UnityEngine;

//for a spell that doesnt end. Most likely will only be used for the ShootingStar spells
public class SpellActionEndless : SpellAction
{
    private float timeBetweenMeteors; //delay between meteor drops
    private float meteorTimer; //helps with the above
    public float speed; //speed it travels
    public float travelTime; //how long it travels

    //angle it crashes down at.
    //the reference angle is based upon the horizontal ground, rising upward, with the pivot being the targeted grid. 0 deg is horizontal, 90 is vertical.
    //angle looks like this from the player perspective crashing onto an enemy grid (diagonal being the ShootingStar path of travel)
    //45 degree ish -> _\
    //90 degree ish -> _|
    public float angle; 

    private SpellExplosion explosion; //kaboom

    //set the stuff from the settings. See MeteorSettings.cs
    public SpellActionEndless(MeteorSettings meteorSettings)
    {
        timeBetweenMeteors = meteorSettings.timeBetweenMeteors;
        speed = meteorSettings.speed;
        travelTime = meteorSettings.travelTime;
        angle = meteorSettings.angle;
        explosion = meteorSettings.explosion;
    }

    //make the spell cancelable on player controlling the character (not counting moving reticle). See SpellAction.cs
    public override bool IsCancelledOnAction()
    {
        return true;
    }

    //set stuff
    public override void OnPerformAction()
    {
        MakeShootingStar();
        meteorTimer = timeBetweenMeteors;
        //meteorTimer = timeBetweenMeteors + travelTime; //this is if you only want 1 active meteor at a time
    }

    //override OnTick() from SpellAction.cs. Timer stuff from travelTime before exploding
    public override void OnTick()
    {
        meteorTimer = meteorTimer - Time.deltaTime;

        //timer done
        if (meteorTimer < 0f)
        {
            MakeShootingStar();
            meteorTimer = timeBetweenMeteors; //reset timer to con tinue infinitely
            //meteorTimer = timeBetweenMeteors + travelTime; //this is if you only want 1 active meteor at a time
        }
    }

    //make ShootingStar
    private void MakeShootingStar()
    {
        SetTargetGrid(); //aim
        Vector2Int impactGrid = castingData.targetGrid; //grid it will hit

        //a bunch of math stuff. Calculate travelDistance with speed and travel time
        //the reference angle is based upon the horizontal ground, rising upward. 0 deg is horizontal, 90 is vertical
        //SOH CAH TOA to find the displacement horizontally and vertically to know where to spawn the ShootingStar
        //then gives the ShootingStar data to carry, so if we cancel the spell when its already spawned, it still does what it needs to instead of doing nothing
        //See ShootingStar.cs for info about stuff about this stuff
        float travelDistance = speed * travelTime;
        float angleRads = angle * Mathf.Deg2Rad;
        float xDisplacement = Mathf.Cos(angleRads) * travelDistance * -castingData.direction.x;
        float yDisplacement = Mathf.Sin(angleRads) * travelDistance;

        Entity entity = EntityManager.GetInstance().GetEntity(
            EntityType.ProjectileShootingStar,
            new Vector3(castingData.targetGrid.x + xDisplacement, castingData.targetGrid.y + yDisplacement, -1),
            castingData.spellCaster.GetIsFriendly() // Jeremy - BUG - I believe this is improperly getting allegiance
        );

        //do explode thing
        void Explode()
        {
            explosion.StartExplosion(impactGrid, castingData);
        }

        ShootingStar shootingStar = entity.GetComponent<ShootingStar>();
        shootingStar.RandomSprite(); //random sprite cause its fun

        //start the shooting star (wow, really? i couldnt tell)
        shootingStar.StartShootingStar(new Vector2(castingData.targetGrid.x + xDisplacement, castingData.targetGrid.y + yDisplacement), impactGrid, travelTime, Explode);
    }
}

/*
CHANGELOG
///
Jordan - Dec 17, 2026

Added the actual projectile. All the stuff is to support the ShootingStar and make it actual math and actually work (like with MakeShootingStar())
See ShootingStar.cs for more details about stuff here

///
Jordan - Dec 24, 2026

Added the ability to randomize the sprite because its fun
*/
