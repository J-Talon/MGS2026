// Author: Jeremy
// MutatorDamageRange added by Daniel

/*
HOW TO CREATE A NEW EXPLOSION MUTATOR
1) Create a class implementing IExplosionMutator, e.g. MutatorXXX
2) In Mutate, modify the explosion's Cells, Units or Damage
    - Cells: GridCells that receive VFX
    - Units: EntityUnits that receive damage
3) Pass it to an explosion:
    new Explosion(pattern, center, vfx, new MutatorXXX(...), damage, source).Detonate();

Mutate runs after cells and units are allocated, and before damage and VFX are applied.
Cells and Units are not kept in sync, so if you remove a cell, also remove its unit if it should not be damaged.

See Explosion.cs
*/

using Effect.EntityEffect;
using Entities.Abstract;
using Entities.Unit;
using TMPro;
using UnityEngine;

namespace Explosions
{
    /// <summary>
    /// Modifies an explosion after its cells and units are allocated and before damage is applied
    /// </summary>
    public abstract class ExplosionMutator
    {
        // Enable to view damage in debug mode
        private static readonly bool DebugViewDamage = true;
        

        public abstract void Mutate(Explosion source);
        
        
        protected void ApplyDamage(Explosion source)
        {
            
            foreach (EntityUnit target in source.Units)
            {
                // Calculate range-based damage
                Vector2Int unitPos = target.GetCurrentCell().GetCellPosition();
                float baseDmg = source.Damage + source.DamageStep * (Mathf.Abs(source.Center.x - unitPos.x) + Mathf.Abs(source.Center.y - unitPos.y));
                float clampedDmg = Mathf.Clamp(baseDmg, source.DamageMin, source.DamageMax);


                Entity eSource = source.Source;
                if (eSource != null && eSource is EntityUnit uSource) {
                    bool isCancelled = false;
                    Debug.Log("here");
                    
                    //uSource.Effects.EffectCallback((effect) => effect.PreImposeDamage(target, ref clampedDmg, ref isCancelled ));
                    
                    if (isCancelled)
                        return;
                }


                target.TakeDamage(clampedDmg);

                //todo: replace with VFX from VFX manager
                // DEBUG: View damage applied to each unit
                if (DebugViewDamage)
                {
                    GameObject debugDamage = new GameObject($"{clampedDmg}");
                    debugDamage.transform.SetParent(target.transform, false);

                    TextMeshPro debugDamageText = debugDamage.AddComponent<TextMeshPro>();
                    debugDamageText.text = $"{clampedDmg}";
                    debugDamageText.GetComponent<RectTransform>().sizeDelta = new Vector2(1f, 1f);
                    debugDamageText.fontSize = 8f;
                    debugDamageText.color = Color.black;
                    debugDamageText.sortingOrder = 99;

                    Object.Destroy(debugDamage, 2f);
                }
            }
        }
    }



    public class MutatorDefault : ExplosionMutator {

        public override void Mutate(Explosion source) {
            this.ApplyDamage(source);
        }
    }

    /// <summary>
    /// Multiplies the explosion damage by a fixed amount
    /// </summary>
    public class MutatorDamageScale : ExplosionMutator
    {
        private readonly float _multiplier;

        public MutatorDamageScale(float multiplier) {
            _multiplier = multiplier;
        }

        public override void Mutate(Explosion source) {
            source.Damage *= _multiplier;
            this.ApplyDamage(source);
        }
    }

    /// <summary>
    /// Adds <c>step</c> additional damage to each affected cell based on how far away the cell is from the center,
    /// while constraining the damage to <c>min</c> and <c>max</c>
    /// </summary>

//Author: Daniel
    public class MutatorDamageRange : ExplosionMutator
    {
        private readonly float? _min, _max;
        private readonly float _step;

        public MutatorDamageRange(float? min, float? max, float step)
        {
            _min = min;
            _max = max;
            _step = step;
        }

        public override void Mutate(Explosion source)
        {
            if (_min != null) source.DamageMin = (float)_min;
            if (_max != null) source.DamageMax = (float)_max;
            source.DamageStep = _step;
            this.ApplyDamage(source);
        }
    }

    /// <summary>
    /// Applies a three-second ensnare to all units selected by the explosion.
    /// </summary>

//Author: Sayeed
    public class MutatorEnsnare : ExplosionMutator
    {
        
        public override void Mutate(Explosion source)
        {
            foreach (var unit in source.Units) {
                unit.AddEffect(new EffectEnsnared(unit, 3));
            }
        }
    }
}