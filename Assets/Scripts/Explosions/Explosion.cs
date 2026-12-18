// Author: Jeremy

using System;
using System.Collections.Generic;
using Grid;
using Entities.Abstract;
using Entities.Unit;
using FX.Particle.Base;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using FX.VFX.Base;
using System.Threading.Tasks;
using Object = UnityEngine.Object;

// Range-based damage and debug visualization added by Daniel

namespace Explosions
{
    /// <summary>
    /// Grid based explosion resolved in layers:                                        <br></br>
    /// 1) Cell allocator - pattern offsets to existing GridCells                       <br></br>
    /// 2) Unit allocator - units on those cells (hostile only if there is a source)    <br></br>
    /// 3) Mutate         - mutator modifies cells/units/damage                         <br></br>
    /// 4) Damage         - damage each allocated unit                                  <br></br>
    /// 5) VFX            - play particle on each allocated cell                        <br></br>
    ///                                                                                 <br></br>
    /// Usage:                                                                          <br></br>
    /// new Explosion(pattern, center, ParticleType.SPARK, mutator, damage, source).Detonate();
    /// </summary>
    public class Explosion
    {
        private const float VfxDepth = -1f; // For particle system. -1 ensures it renders above the grid

        private readonly ExplosionPattern _pattern;
        private readonly ParticleType _vfx;
        private ExplosionMutator _mutator;

        private static readonly bool DebugCountHighlights = true;   // Enable to log all visible highlights
        private static readonly bool DebugViewCountdown = true;     // Enable to view countdown in debug mode

        public Vector2Int Center { get; }
        [CanBeNull] public Entity Source { get; }

        // Exposed so mutators can modify them before damage is applied
        public List<GridCell> Cells { get; } = new();
        public List<EntityUnit> Units { get; } = new();
        public float Damage { get; set; }
        public float DamageStep { get; set; } = 0f;
        public float DamageMin { get; set; } = float.MinValue;
        public float DamageMax { get; set; } = float.MaxValue;
        

        public Explosion(ExplosionPattern pattern, Vector2Int center, ParticleType vfx, float damage) : this(pattern, center, vfx, null, damage) { }
        
        public Explosion(ExplosionPattern pattern, Vector2Int center, ParticleType vfx, float damage, Entity source) : this(pattern, center, vfx, null, damage, source) { }

        public Explosion(ExplosionPattern pattern, Vector2Int center, ParticleType vfx, [CanBeNull] ExplosionMutator mutator, float damage, [CanBeNull] Entity source = null)
        {
            _pattern = pattern;
            _vfx = vfx;

            if (mutator == null)
                _mutator = new MutatorDefault();
            else
                _mutator = mutator;
            
            Center = center;
            Damage = damage;
            Source = source;
        }
        
        
        
        
        

        /// <summary>
        /// Run every layer of the explosion
        /// </summary>
        /// <returns>Final list of affected GridCells</returns>
        public List<GridCell> Detonate()
        {
            AllocateCells();
            AllocateUnits();
            _mutator.Mutate(this);
            PlayVfx();
            return Cells;
        }

        /// <summary>
        /// Calculate explosion data, then play visuals and apply damage after a telegraphed delay.
        /// </summary>
        /// <param name="seconds">The time in seconds to wait before exploding.</param>
        /// <param name="cells"The final list of affected GridCells.</param>
        /// <remarks>Modified from Jeremy's Detonate() by Daniel</remarks>
        public async void Detonate(float seconds, List<GridCell> cells = null)
        {
            if (seconds < 0) throw new ArgumentOutOfRangeException("seconds should be >= 0");

            int wholeSeconds = (int)seconds;
            int millisLeft = (int)(seconds % 1) * 1000;

            VisualEffectsManager mgr = VisualEffectsManager.GetInstance();
            List<VisualEffect> currentHighlights = new(mgr.GetByAssetPath(VFXType.ExplosionHighlight.GetAssetPath()).Values);
            List<VisualEffect> newHighlights = new();

            AllocateCells();
            if (cells != null) cells = Cells;
            foreach (GridCell cell in Cells)
            {
                // Find and remove a highlight if it occupies the same cell
                if (currentHighlights.Count > 0)
                {
                    // VFX and cells use different coordinate systems so need to compare transform positions
                    VisualEffect duplicate = currentHighlights.Find(h => h.GetPosition() == (Vector2)cell.transform.position);
                    if (duplicate != null)
                    {
                        currentHighlights.Remove(duplicate);
                        duplicate.Stop();
                    }
                }

                VisualEffect highlight = VFXType.ExplosionHighlight.Create(cell.GetCellPosition());
                newHighlights.Add(highlight);
                if (DebugViewCountdown)
                {
                    GameObject debugCount = new("countdown");
                    debugCount.transform.SetParent(highlight.gameObject.transform, false);

                    TextMeshPro countdownText = debugCount.AddComponent<TextMeshPro>();
                    countdownText.SetText("" + wholeSeconds);
                    countdownText.GetComponent<RectTransform>().sizeDelta = new Vector2(1f, 1f);
                    countdownText.fontSize = 8f;
                    countdownText.color = Color.black;
                    countdownText.sortingOrder = 999;
                }
            }

            // DEBUG: Count total highlights on screen
            if (DebugCountHighlights) Debug.Log($"Total Highlights: {mgr.GetByAssetPath(VFXType.ExplosionHighlight.GetAssetPath()).Values.Count}");

            for (int i = wholeSeconds; i > 0; i--)
            {
                // DEBUG: Update countdown timer
                if (DebugViewCountdown)
                {
                    newHighlights.FindAll(h => mgr.GetByAssetPath(VFXType.ExplosionHighlight.GetAssetPath()).ContainsValue(h))
                                 .ForEach(h => h.gameObject.transform.Find("countdown").GetComponent<TextMeshPro>().SetText("" + i));   
                }

                await Task.Delay(1000);
            }
            await Task.Delay(millisLeft);
            
            // Remove highlights that weren't already deleted by being overlapped
            newHighlights.FindAll(h => mgr.GetByAssetPath(VFXType.ExplosionHighlight.GetAssetPath()).ContainsValue(h))
                         .ForEach(h => h.Stop());

            AllocateUnits();
            _mutator.Mutate(this);
            PlayVfx();
        }

        /// <summary>
        /// GridCell allocator. Collect the GridCells covered by the pattern including the center
        /// </summary>
        private void AllocateCells()
        {
            Cells.Clear();
            foreach (GridCell cell in _pattern.GetGridCells(Center))
            {
                if (cell && !Cells.Contains(cell)) Cells.Add(cell);
            }
        }

        /// <summary>
        /// Unit allocator. Collect units on the allocated cells. With no source every unit is hit, otherwise only hostile units.
        /// </summary>
        private void AllocateUnits()
        {
            Units.Clear();
            foreach (GridCell cell in Cells)
            {
                EntityUnit unit = cell.OccupiedUnit;
                if (unit == null) continue;
                if (Source != null && !Source.IsHostile(unit)) continue;
                Units.Add(unit);
            }
        }

        /// <summary>
        /// Damage each allocated unit
        /// </summary>
        ///
        [Obsolete("Use the explosion mutators instead")]
        private void ApplyDamage()
        {
            foreach (EntityUnit unit in Units)
            {
                // Calculate range-based damage
                Vector2Int unitPos = unit.GetCurrentCell().GetCellPosition();
                float baseDmg = Damage + DamageStep * (Mathf.Abs(Center.x - unitPos.x) + Mathf.Abs(Center.y - unitPos.y));
                float clampedDmg = Mathf.Clamp(baseDmg, DamageMin, DamageMax);

                
                
                unit.TakeDamage(clampedDmg);

                // DEBUG: View damage applied to each unit
              //  if (debugViewDamage)
               // {
                    GameObject debugDamage = new GameObject($"{clampedDmg}");
                    debugDamage.transform.SetParent(unit.transform, false);

                    TextMeshPro debugDamageText = debugDamage.AddComponent<TextMeshPro>();
                    debugDamageText.text = $"{clampedDmg}";
                    debugDamageText.GetComponent<RectTransform>().sizeDelta = new Vector2(1f, 1f);
                    debugDamageText.fontSize = 8f;
                    debugDamageText.color = Color.black;
                    debugDamageText.sortingOrder = 99;

                    Object.Destroy(debugDamage, 2f);
              //  }
            }
        }
        
        

        /// <summary>
        /// Play the VFX on each allocated cell
        /// </summary>
        /// todo break into VFX class
        private void PlayVfx()
        {
            if (_vfx == null) return;
            foreach (GridCell cell in Cells)
            {
                Vector2Int position = cell.GetCellPosition();
                _vfx.Play(position.x, position.y, VfxDepth);
            }
        }
    }
}
