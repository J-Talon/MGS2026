//author - Angad -> Nov 28, 2026

using UnityEngine;

//settings for SpellActionPlaceTurret.cs
public class PlaceTankTurretSettings : ISpellActionSettings
{
    public SpellAction CreateAction()
    {
        return new SpellActionPlaceTankTurret();
    }
}
