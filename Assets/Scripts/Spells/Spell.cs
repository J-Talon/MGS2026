//author - Jordan -> Nov 08, 2026
//edited by Jordan - Nov 20, 2026
//edited by Daniel (devlenko) - Dec 29, 2026

using System.Collections.Generic;
using Entities.Unit;

namespace Spells
{
    public class TargetUpdateLock
    {
        public bool IsLocked { get; set; } = false;
    }

    public class Spell
    {
        //this is a spell wrapper thing

        private List<SpellAction> actionList; //a list tht holds all the actions
        private int actionIndex = 0; //keeps track of where in the actionList we are
        private SpellAction currentAction; //the current performing action
        private SpellCastingData castingData; //data relating to teh spellCaster (aka the unit who uses the spells). Check SpellCastingData.cs

        public TargetUpdateLock TargetUpdateLock {get; set;}

        //the makings of a spell.
        //a spell is composed of a a List of Actions, see SpellAction.cs and the related folders.
        //think of the spell being split into multiple parts/components where each action is each specific thing the spell does throughout
        //it uses SpellCastingData to determine certain factors (like direction)
        public Spell(List<SpellAction> spellActions, SpellCastingData spellCastingData) 
        {
            //set stuff
            actionList = spellActions;
            castingData = spellCastingData;

            for (int i = 0; i < actionList.Count; i = i + 1)
            {
                actionList[i].SetCastingData(castingData);
            }
        }

        //tells the SpellCaster to StartSpell, passing the who and the where (aka who cast the spell, and teh target). See SpellCaster.cs and SpellCastingData.cs
        public void StartSpell(EntityUnit spellCaster, SpellTarget spellTarget) {
            //set stuff
            castingData.SetSpellCaster(spellCaster, spellTarget);


            bool isCancelled = false;
            spellCaster.Effects.EffectCallback((effect) => effect.PreUseSpell(ref castingData, ref spellTarget, ref isCancelled));

            if (isCancelled)
                return;
        
            actionIndex = 0;
            currentAction = actionList[0]; //sets currentAction to the start of the list
            currentAction.PerformAction();
            StartNextAction();
        }

        public void Tick() //calls the action tick
        {
            currentAction.Tick();
            StartNextAction(); //start endingAction when its time for it
        }

        //tells us if spell is finished being cast
        public bool IsSpellFinished() 
        {
            // current action == null ? true : isActionFinished()
            
            return currentAction?.IsActionFinished() ?? true;
        }

        //tells us if our movement is locked (aka, we the player cannot move the character)
        public bool IsMovementLocked()
        {
            return currentAction?.IsMovementLocked() ?? false;

        }

        //tells us if the player can or cannot do stuff with the player character (besides move the reticle). Aka, can they move, shoot, etc.
        public bool IsActionable()
        {
            return currentAction?.IsActionable() ?? true;
         
        }

        //tells us if the spell can be cancelled via doing anything with the player character, like move, shoot, etc. Does not count moving the reticle
        public void CancelSpell()
        {
            if (currentAction == null)
                return;
            
            
            if (currentAction.IsCancelledOnAction() == true)
            {
                currentAction.EndAction();
            }
        }

        //tries to start the next action if the current one is done (assuming there is another action to do)
        public void StartNextAction()
        {
            // Check if the target grid can be recalculated based on the current action type
            if (currentAction is SpellActionHighlight)
                TargetUpdateLock.IsLocked = true;
            else if (currentAction is SpellActionExplode or SpellActionBeam or SpellActionEndless)
                TargetUpdateLock.IsLocked = false;

            while (currentAction.IsActionFinished() == true && actionIndex < actionList.Count - 1)
            {
                actionIndex = actionIndex + 1;
                currentAction = actionList[actionIndex];
                currentAction.PerformAction();
            }
        }

        /// <summary>
        /// Stops the VFX for each action within the spell.
        /// </summary>
        /// <remarks>Author: Daniel (devlenko)</remarks>
        public void StopSpellVFX()
        {
            foreach (SpellAction action in actionList)
            {
                // Keep the highlights if a bomb is mid-air, stop them otherwise
                if (action is SpellActionHighlight actionHighlight && currentAction is not SpellActionLob)
                    actionHighlight.StopHighlights();
            }
        }
    }
}

/*
Changelog

///
Jordan - Nov 20, 2026

Swapped out the StartSpell parameter of reticle to spellTarget. THats it, nothing burger
*/
