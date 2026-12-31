// Authors: [Jacky, Jeremy, Mark]
//edited by - Jordan October 14, 2026
// Edit by Jeremy October 15, 2026
// edited by - Wilson October 25, 2026
//edited by - Jordan Nov 08, 2026
//edited by - Jordan Nov 20, 2026
//Dec 3 - Talon - Chlorophyll II
//edited by - Jordan Dec 24, 2026

using Entities.Abstract;
using Event;

using UnityEngine;
using Entities.Unit;
using Entities.Unit.Behaviour;
using Grid;
using System;

/// <summary>
/// This script manages the player controller, handling player input and movement within the game.
/// </summary>
[RequireComponent(typeof(EntityUnit))]
public class PlayerController : MonoBehaviour
{
    protected EntityUnit parentUnit;
    protected CrosshairController crosshairController;

    //if we had a dedicated player class I'd put it there instead
    //but we don't. so...
    //move this some place else if possible.
    //if the player controller is only for INPUT, then it shouldn't also handle player DATA
    private int chlorophyll;
    
    private float movementCooldownTimer = 0f; //a timer that actually keeps track of the remaining time before the next movement
    private PlayerSpellCaster spellCaster;


    public Vector2Int GetCrosshairPosition() {
        return crosshairController.GetPosition();
    }
    
    
    //--------------------------------------------------------------------------------------------

    public void AddChlorophyll(int addition) {
        
        chlorophyll += addition;
        GameplayEvents.EntityEvents.ChlorophyllIncreaseEvent.CallEvent((this, addition, chlorophyll));
    }

    public void SubtractChlorophyll(int sub) {
        chlorophyll -= sub;
        GameplayEvents.EntityEvents.ChlorophyllDecreaseEvent.CallEvent((this, sub, chlorophyll));
    }

    public int GetChlorophyll() {
        return chlorophyll;
    }

    //event listener
    public void OnEntityDeath(EntitySentient entitySentient)
    {

        if (entitySentient.GetIsFriendly()) return;
        
        foreach (EntityDrop drop in entitySentient.GetDrops()) {
            drop.Apply(this);
        }
    }


    //------------------------------------------------------------------------------------------------------------------
    
    public void Awake()
    {
        spellCaster = GetComponent<PlayerSpellCaster>();
        chlorophyll = 0;
    }

    void Start()
    {
        parentUnit = GetComponent<EntityUnit>();
        Vector2Int playerCell = parentUnit.GetCurrentCell().GetCellPosition();
        int firstEnemyColumn = GridManager.instance.GetEnemyGridBounds().min.x;
        crosshairController = new CrosshairController(new Vector2(firstEnemyColumn, playerCell.y));
        spellCaster.SetCrossHair(crosshairController);
    }

    //holds the direction for a buffered movement (if it exists).
    //aka, if during the movement cooldown the player holds another direction, execute it as soon as the cooldown ends
    private Vector2Int? bufferedMovement;

    //subscribe the events
    public void OnEnable()
    {
        GameplayEvents.Input.movePressed.AddEventListener(OnMovePressed);
        GameplayEvents.Input.moveReleased.AddEventListener(OnMoveReleased);
        GameplayEvents.Input.crosshairLeftPressed.AddEventListener(OnCrosshairLeft);
        GameplayEvents.Input.crosshairRightPressed.AddEventListener(OnCrosshairRight);
        GameplayEvents.Input.spellPressed.AddEventListener(OnSpellCast);
        GameplayEvents.EntityEvents.EntityDeathEvent.AddEventListener(OnEntityDeath);
        GameplayEvents.EntityEvents.UnitMoveEvent.AddEventListener(OnUnitMoved);
        GameplayEvents.Grid.GridTerraformEvent.AddEventListener(OnTerraform);
    }

    //unsubscribe the events
    private void OnDisable()
    {
        GameplayEvents.Input.movePressed.RemoveEventListener(OnMovePressed);
        GameplayEvents.Input.moveReleased.RemoveEventListener(OnMoveReleased);
        GameplayEvents.Input.crosshairLeftPressed.RemoveEventListener(OnCrosshairLeft);
        GameplayEvents.Input.crosshairRightPressed.RemoveEventListener(OnCrosshairRight);
        GameplayEvents.Input.spellPressed.RemoveEventListener(OnSpellCast);
        GameplayEvents.EntityEvents.EntityDeathEvent.RemoveEventListener(OnEntityDeath);
        GameplayEvents.EntityEvents.UnitMoveEvent.RemoveEventListener(OnUnitMoved);
        GameplayEvents.Grid.GridTerraformEvent.RemoveEventListener(OnTerraform);
        bufferedMovement = null;
    }

    //unsubscribe the events
    private void OnDestroy()
    {
        GameplayEvents.Input.movePressed.RemoveEventListener(OnMovePressed);
        GameplayEvents.Input.moveReleased.RemoveEventListener(OnMoveReleased);
        GameplayEvents.Input.crosshairLeftPressed.RemoveEventListener(OnCrosshairLeft);
        GameplayEvents.Input.crosshairRightPressed.RemoveEventListener(OnCrosshairRight);
        GameplayEvents.Input.spellPressed.RemoveEventListener(OnSpellCast);
        GameplayEvents.EntityEvents.UnitMoveEvent.RemoveEventListener(OnUnitMoved);
        GameplayEvents.Grid.GridTerraformEvent.RemoveEventListener(OnTerraform);
        bufferedMovement = null;
    }

    private void Update()
    {
        //checks the movementCooldownTimer. If the countdown is greater than 0, continue counting down
        if (movementCooldownTimer > 0f)
        {
            movementCooldownTimer -= Time.deltaTime;
        }

        // if the countdown is 0 or less, the players buffered movement direction can be executed
        if (movementCooldownTimer <= 0f && bufferedMovement.HasValue)
        {
            Vector2Int nextMovement = bufferedMovement.Value;
            bufferedMovement = null; //reset buffer for any potential future buffering of movements
            OnMovePressed(nextMovement);
        }
    }

    public static event Action playerMoved;

    /// <summary>
    /// Handles player movement input for moving around on the grid in all directions. The player can only move to a tile that is friendly.
    /// </summary>
    public void OnMovePressed(Vector2Int moveDir)
    {
        //if there are any endless spells (aka ShootingStar spells), cancel because you just tried to move
        spellCaster.CancelEndlessSpells();

        //if your movement is locked or player is not allowed to control their character because of the spell, block the movement attempt
        if (spellCaster.IsMovementLocked() == true || spellCaster.IsActionable() == false)
        {
           // Debug.Log("Movement Locked");
            return;
        }

        //player inputs a buffered movement (aka pressing and holding a movement during movement cooldown)
        //exits the function after setting the buffer direction as the player cant move yet
        if (movementCooldownTimer > 0f)
        {
            bufferedMovement = moveDir;
            return;
        }

        bool result = parentUnit.TryMoving(moveDir);
        if (!result) return;


        movementCooldownTimer = parentUnit.GetMovementTickTimer();
        GridCell cell = parentUnit.GetCurrentCell();

        playerMoved?.Invoke();
    }

    //if the player is buffering a movement during cooldown, but lets go of it before the movementCooldownTimer finishes, cancel the future movement
    public void OnMoveReleased(Vector2Int direction)
    {
        if (bufferedMovement == direction)
        {
            bufferedMovement = null;
        }
    }

    /// <summary>
    /// Keep the player's crosshair on its row, regardless of how the player moved.
    /// </summary>
    private void OnUnitMoved((EntityUnit unit, Vector2Int from, Vector2Int to) move)
    {
        if (move.unit != parentUnit) return;
        if (move.from != move.to) crosshairController.SetRow(move.to.y);
    }

    // Moves crosshair left
    public void OnCrosshairLeft(System.ValueTuple _)
    {
        crosshairController.Move(Vector2Int.left, parentUnit.GetCurrentCell().GetCellPosition());
    }

    // Moves crosshair right
    private void OnCrosshairRight(System.ValueTuple _)
    {
        crosshairController.Move(Vector2Int.right, parentUnit.GetCurrentCell().GetCellPosition());
    }

    //when a spell is cast
    public void OnSpellCast(int deckIndex)
    {
        spellCaster.CastDeckSpell(deckIndex);
    }

    //when player terraforms, if the players reticle was on that enemy column that was terraformed, it needs to be adjusted to the next existing enemy column
    //this is so the player doesnt aim on their own territory
    //function has parameters because the event says so, even though its unused. Jank 
    public void OnTerraform((int, int, bool) unusedVariable)
    {
        GridCell cell = GridManager.instance.GetTileAtPosition(crosshairController.GetPosition());

        if (cell.isFriendly == true)
        {
            crosshairController.SetColumn(GridManager.instance.GetEnemyGridBounds().min.x);
        }
    }
}

/*
CHANGELOG
///
Jordan October 14, 2026
added movement buffering stuff and fixed situations with multiple inputs pressed and held

///
Jordan Nov 08, 2026
added the spellCast stuff, removed the temp SpellManager stuff

///
Jordan Nov 08, 2026
now has PlayerSpellCaster instead of SpellCaster. Nothing burger change


Talon - Refactor VFX manager

///
Jordan Dec 24, 2026
added support for the OnTerraform event in the PlayerController.
this was for reticle adjustments during terraforming so it doesnt cause aiming on players own territory
*/
