// Authors: [Jacky, Jeremy, Mark]
//edited by - Jordan October 14, 2026
// Edit by Jeremy October 15, 2026
// edited by - Wilson October 25, 2026
//edited by - Jordan Nov 08, 2026
//edited by - Jordan Nov 20, 2026

using System;
using System.Runtime.CompilerServices;
using Effect.EntityEffect;
using Effect.GridEffect;
using Event;

using UnityEngine;
using Entities.Unit;
using Grid;

/// <summary>
/// This script manages the player controller, handling player input and movement within the game.
/// </summary>
[RequireComponent(typeof(EntityUnit))]
public class PlayerController : MonoBehaviour
{
    protected EntityUnit parentUnit;
    protected CrosshairController crosshairController;
    public Vector2Int GetCrosshairPosition() { return crosshairController.GetPosition(); }
    private float movementCooldownTimer = 0f; //a timer that actually keeps track of the remaining time before the next movement
    private PlayerSpellCaster spellCaster;

    public void Awake()
    {
        spellCaster = GetComponent<PlayerSpellCaster>();
        crosshairController = new CrosshairController(new Vector2(5, 0));
    }

    void Start()
    {
        parentUnit = GetComponent<EntityUnit>();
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
    }

    //unsubscribe the events
    private void OnDisable()
    {
        GameplayEvents.Input.movePressed.RemoveEventListener(OnMovePressed);
        GameplayEvents.Input.moveReleased.RemoveEventListener(OnMoveReleased);
        GameplayEvents.Input.crosshairLeftPressed.RemoveEventListener(OnCrosshairLeft);
        GameplayEvents.Input.crosshairRightPressed.RemoveEventListener(OnCrosshairRight);

        GameplayEvents.Input.spellPressed.RemoveEventListener(OnSpellCast);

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
            Debug.Log("Movement Locked");
            return;
        }

        //player inputs a buffered movement (aka pressing and holding a movement during movement cooldown)
        //exits the function after setting the buffer direction as the player cant move yet
        if (movementCooldownTimer > 0f)
        {
            bufferedMovement = moveDir;
            return;
        }

        // // used to check whether the square tile is friendly
        // Vector2Int currentPosition = Vector2Int.RoundToInt(parentUnit.GetPosition());
        // Vector2Int newPosition = currentPosition + moveDir;

        bool result = parentUnit.TryMoving(moveDir);
        if (!result) return;


        movementCooldownTimer = parentUnit.GetMovementTickTimer();
        GridCell cell = parentUnit.GetCurrentCell();

        //////testing
        GridState state = GridManager.instance.GetState();
        GridColumnDecorator deco = state.CellColumns[cell.GetCellPosition().x];
        Debug.Log("Cell type: "+deco.GetCellType() +" "+ cell.GetCellPosition().x);
        
        //////
 
        if (cell != null)
            crosshairController.UpdatePosition(cell.GetCellPosition());


        // IGridSystemView gridView = GridManager.instance;
        // GridCell targetTile = gridView.GetTileAtPosition(newPosition);
        // if (targetTile != null && targetTile.isFriendly)
        // {
        //     movementCooldownTimer = parentUnit.GetMovementTickTimer();
        //     parentUnit.MoveUnitSnappy(newPosition - currentPosition); // Move the player to the new position
        //     crosshairController.UpdatePosition(newPosition); // update the crosshair position
        // }

    }

    //if the player is buffering a movement during cooldown, but lets go of it before the movementCooldownTimer finishes, cancel the future movement
    public void OnMoveReleased(Vector2Int direction)
    {
        if (bufferedMovement == direction)
        {
            bufferedMovement = null;
        }
    }

    // Moves crosshair left
    public void OnCrosshairLeft(System.ValueTuple _)
    {
        crosshairController.MoveOnRow(Vector2Int.left);
    }

    // Moves crosshair right
    private void OnCrosshairRight(System.ValueTuple _)
    {
        crosshairController.MoveOnRow(Vector2Int.right);
    }

    //when a spell is cast
    public void OnSpellCast(int deckIndex)
    {
        spellCaster.CastDeckSpell(deckIndex);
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
*/
