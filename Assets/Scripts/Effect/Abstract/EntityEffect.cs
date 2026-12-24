using Entities.Abstract;
using Entities.Unit;
using Grid;
using JetBrains.Annotations;
using UnityEngine;

namespace Effect.Abstract
{
    /*
     * @author Talon J
     */
    public abstract class EntityEffect : Effect
    {
        
        protected EntityUnit affector;

        public EntityEffect(EntityUnit affector, double duration, bool finite) : base(duration, finite) {
            this.affector = affector;
        }
        
        //callbacks for events local to the current entity
        //if you need global events then sure define them below
        
        //if an entity effect needs to damage something on tick, but not have any callbacks, we should
        //use a damageRaw function that is also defined in entity
        //This should be called on the victim's side when they are about to RECEIVE damage
        public virtual void PreReceiveDamage([CanBeNull] Entity damager, ref float damage, ref bool isCancelled) { }
        
        public virtual void PreOnGridMove(GridCell oldCell, GridCell newCell, Vector2Int moveDir, ref bool isCancelled) { }

        public virtual void PostOnGridMove(GridCell oldCell, GridCell newCell, Vector2Int movDir) { }

        /*
         * on a damage interaction, there's 2 things to consider:
         * - The effects that the victim has
         * - the effects that the attacker has
         *
         *  this should be used to modify the ATTACKER'S damage on the victim, called on the ATTACKER's side
         *  the victim should handle their own effects
         *  the attacker only needs to handle their own
         */
        public virtual void PreImposeDamage(EntityUnit victim, ref float damage, ref bool isCancelled) { }

        /*
         * Do not call this in spell ACTIONS
         * Call this before using the spell itself.
         */
        public virtual void PreUseSpell(ref SpellCastingData data, ref SpellTarget target, ref bool isCancelled) { }

        //add other callbacks here
        
    }
}