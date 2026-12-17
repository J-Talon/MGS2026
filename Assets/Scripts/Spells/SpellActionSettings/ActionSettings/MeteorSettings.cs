//author - Jordan -> Nov 13, 2026
//edited - Jordan -> Dec 17, 2026
using UnityEngine;

//settings for SpellActionEndless.cs
//maybe i should make the names more consistent, but thats for later, im lazy
public class MeteorSettings : ISpellActionSettings
{
    public float timeBetweenMeteors; //delay between next meteor drop
    public float speed; //speed it travels
    public float travelTime; //time for ShootingStar to travel
    public float angle; //angle it crashes down at. The reference angle is based upon the horizontal ground, rising upward, with the pivot being the targeted grid. 0 deg is horizontal, 90 is vertical
    public SpellExplosion explosion; //kaboom
    
    //set stuff
    public MeteorSettings(float meteorDelay, float meteorSpeed, float meteorTravelTime, float meteorAngle, SpellExplosion spellExplosion)
    {
        timeBetweenMeteors = meteorDelay;
        speed = meteorSpeed;
        travelTime = meteorTravelTime;
        angle = meteorAngle;
        explosion = spellExplosion;
    }

    public SpellAction CreateAction()
    {
        return new SpellActionEndless(this);
    }
}

/*
CHANGELOG
///
Jordan - Dec 17, 2026

Added the actual projectile, so more settings to make the ShootingStar a Star Shooter
See ShootingStar.cs and SpellActionEndless.cs
*/
