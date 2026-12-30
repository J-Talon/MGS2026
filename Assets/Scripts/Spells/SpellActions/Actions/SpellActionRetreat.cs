//author - Jordan -> Nov 08, 2026
//edited by Jordan - Dec 24, 2026

using Entities.Unit;
using Grid;
using UnityEngine;
using Entities.Abstract;
using Entities.Unit;
using FX.Particle.Base;
using Grid;

//retreating back
public class SpellActionRetreat : SpellAction
{
    //time it takes to reach the casterGrid
    //maybe better to replace with a speed, because its always the same duration no matter distance, it looks really slow for closer distance targets
    public float travelTime;
    public float travelTimer; //timer that helps the above
    private Vector2 startPosition; //tracks the starting position
    private GridCell returnPosition; //cell to return to

    //set the stuff from the settings. See RetreatSettings.cs
    public SpellActionRetreat(RetreatSettings retreatSettings)
    {
        travelTime = retreatSettings.travelTime;
    }

    //more setting of stuff, overriden function, see SpellAction.cs
    public override void OnPerformAction()
    {
        travelTimer = travelTime;
        startPosition = castingData.spellCaster.transform.position;
        
        returnPosition = GridManager.instance.GetTileAtPosition(castingData.casterGrid);
        
        if (returnPosition == null)
            EndAction();

    }

    //more setting of stuff, overriden function, see SpellAction.cs
    public override void OnTick()
    {
        //do the time stuff for the travelling
        travelTimer = travelTimer - Time.deltaTime;
        Retreat();
        castingData.occupiedGrid = castingData.spellCaster.PassingUnitOverlapping(castingData.occupiedGrid);
        //done travelling? end the action
        if (travelTimer < 0f)
        {
            FinishRetreat();
            EndAction();
        }
    }

    //override the IsActionable() to instead check if the entire action itself is still running or not. If still going, stop player from controlling, if not you can control them
    //does not apply to reticle movement
    public override bool IsActionable() {
        return IsActionFinished();
    }

    //we'll have to clean this up a bit but that's a thing for later
    //lerp of the dash to move the player
    public void Retreat() {
        float lerpTime = 1f - (travelTimer / travelTime);
        Backtrack();

        castingData.spellCaster.transform.position = Vector2.Lerp(startPosition, returnPosition.GetCellPosition(), lerpTime);
    }



    private void Backtrack() {
        EntityUnit spellCaster = castingData.spellCaster;
        bool friendly = spellCaster.GetIsFriendly();

        Vector2Int backDir = -castingData.direction;


        while (returnPosition.GetIsFriendly() != friendly) {
            returnPosition = returnPosition.GetRelativeCell(backDir);
         
            //there is nowhere to run
            if (returnPosition == null) {
                spellCaster.Despawn();
                EndAction();
                return;
            }
        
            if (!returnPosition.isOccupied || returnPosition.OccupiedUnit == null)
                break;
            
            bool space = returnPosition.OccupiedUnit.PushReaction(backDir);
        
            if (space)
                break;
            
        }
        
    }

    //this plays after Retreat(). Reason for this is that sometimes, the retreats end location could be terraformed to hostile mid spell.
    //so we gotta push the user back until a valid grid is found
    private void FinishRetreat()
    {
        EntityUnit caster = castingData.spellCaster;
        //Vector2Int endGrid = castingData.casterGrid;
        //GridCell cell = GridManager.instance.GetTileAtPosition(endGrid);

        // while (cell != null && cell.isFriendly != caster.GetIsFriendly())
        // {
        //     endGrid = endGrid - castingData.direction;
        //     cell = GridManager.instance.GetTileAtPosition(endGrid);
        // }
        //
        Backtrack();
        
        if (returnPosition == null)
            caster.Despawn();
        
        
        

        //The main thing this needs to do is simply find an empty friendly grid cell, and then move the player to that cell
        // Talon J
        
        
        //I wish there was a SetPosition() method for entities that uses a grid cell as the parameter
        
        GridManager.instance.GetManipulator().PushUnit(caster, returnPosition.GetCellPosition(), -castingData.direction);
    }
}

/*
CHANGELOG
///
Jordan - Dec 24, 2026

Added Passing state support, as well as push support for cases when the retreat ends on an hostile grid becasue of mid spell terraforming
*/
