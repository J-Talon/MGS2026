
using System;
using Entities.Abstract;
using Entities.Collectable.Base;
using Entities.Unit;
using Entities.Unit.Behaviour;
using Grid;
using UnityEngine;
namespace Event
{

    public static class GameplayEvents
    {
        /// <summary>
        /// Groups the event relating to the Input System ||
        /// Flow Rule: Only called from InputEvents.cs -> can be listened to from anywhere (mostly listened to from PlayerController)
        /// </summary>
        public static class Input
        {
            public static readonly EventDispatcher<Vector2Int> movePressed = new EventDispatcher<Vector2Int>();
            public static readonly EventDispatcher<Vector2Int> moveReleased = new EventDispatcher<Vector2Int>();
            public static readonly EventDispatcher<ValueTuple> crosshairLeftPressed = new EventDispatcher<ValueTuple>();
            public static readonly EventDispatcher<ValueTuple> crosshairRightPressed = new EventDispatcher<ValueTuple>();

            public static readonly EventDispatcher<ValueTuple> interactPressed = new EventDispatcher<ValueTuple>();

            public static readonly EventDispatcher<int> spellPressed = new EventDispatcher<int>();

            public static readonly EventDispatcher<ValueTuple> spawnTurretPressed = new EventDispatcher<ValueTuple>();
        }


        /// It is good practice to name an event based on the convention [Action]Event
        /// E.g   EntityDeathEvent : where [EntityDeath] is the action
        public static class EntityEvents {
            
            //called immediately before 
            public static readonly EventDispatcher<(PlayerController, CollectableEntity)> CollectablePickupEvent = new EventDispatcher<(PlayerController, CollectableEntity)>();
            
            //called after
            //params: PlayerController c, int a, int b
            //-> a: the amount added
            //-> b: the new chlorophyll balance the player has
            public static readonly EventDispatcher<(PlayerController, int, int)> ChlorophyllIncreaseEvent = new EventDispatcher<(PlayerController, int, int)>();
            
            //params: PlayerController c, int a, int b
            //-> a: the amount removed
            //-> b: the new chlorophyll balance the player has
            public static readonly EventDispatcher<(PlayerController, int, int)> ChlorophyllDecreaseEvent = new EventDispatcher<(PlayerController, int, int)>();
            
            
            
            //called when any entity inheriting entity sentient despawns
            public static readonly EventDispatcher<EntitySentient> EntityDeathEvent =  new EventDispatcher<EntitySentient>();
            
            
            //called when a collectable despawns. Either because it's lifespan ran out or it was picked up, destroyed, etc.
            //not the same as picking it up
            //A collectable might be picked up without despawning
            //(Though we have none that do that currently)
            public static readonly EventDispatcher<CollectableEntity> CollectableDespawnEvent = new EventDispatcher<CollectableEntity>();
            
            /// <summary>
            /// Called after any unit changes cell, whether from input, a push, or anything else.
            /// </summary>
            public static readonly EventDispatcher<(EntityUnit unit, Vector2Int from, Vector2Int to)> UnitMoveEvent = new EventDispatcher<(EntityUnit unit, Vector2Int from, Vector2Int to)>();
            
        }

        /// <summary>
        /// Group the event for the Grid ||
        /// Flow Rule: Called From (file.cs OR anywhere) -> Listened From (file.cs Or Anywhere) [Ideally either called OR listen from one file]
        ///
        ///
        /// It is good practice to name an event based on the convention [Action]Event
        /// E.g   EntityDeathEvent : where [EntityDeath] is the action
        /// </summary>
        public static class Grid
        {
            //called when the number of rows in the grid changes
            public static readonly EventDispatcher<(GridRowSide, GridState)> GridRowDimensionUpdateEvent = new EventDispatcher<(GridRowSide, GridState)>(); 
            
            //called when the number of columns in the grid changes
            public static readonly EventDispatcher<(GridSide, GridState)> GridColumnDimensionUpdateEvent = new EventDispatcher<(GridSide,  GridState)>();
            
            //params: int column affected (x position), int newMeridian, bool friendlyTakeover
            //called when a single column is terraformed (see AdvanceTerritory)
            public static readonly EventDispatcher<(int, int, bool)> GridTerraformEvent = new EventDispatcher<(int, int, bool)>(); 
        }

        /// <summary>
        /// Group the event relating to levels (waves and modifiers) ||
        /// Flow Rule: Called From (LevelManager.cs OR Wave.cs) -> Listened from anywhere
        /// 
        /// It is good practice to name an event based on the convention [Action]Event
        /// E.g   EntityDeathEvent : where [EntityDeath] is the action
        /// </summary>
        public static class Level
        {
            public static readonly EventDispatcher<ValueTuple> WaveCompleteEvent = new EventDispatcher<ValueTuple>();

            public static readonly EventDispatcher<GameMode.LevelLogic.Level> levelCompleteEvent = new EventDispatcher<GameMode.LevelLogic.Level>();
        }
        
        
        
        
        
        /// It is good practice to name an event based on the convention [Action]Event
        /// E.g   EntityDeathEvent : where [EntityDeath] is the action
        public static class Spells
        {
            public static readonly EventDispatcher<(SpellCaster caster, SpellCard spellCard)> spellCasted = new EventDispatcher<(SpellCaster caster, SpellCard spellCard)>();
        }
        
    }

}



/*
@author Talon J    (see below for changelog)
How to use the event system:

1: Declare a listener function where you need it.

==================
private void MyListenerFunction(ValueTuple _) {   // <== use ValueTuple _ if you need no parameters
//do stuff here

}

private void MyListenerFunction((int a, float b) event) {   // <== Example with an int and float parameter
//do stuff here

}

==================

2: Declare an event in the GameplayEvents.class

//Sample event declarations
public static readonly EventDispatcher<ValueTuple> playerEvent = new EventDispatcher<ValueTuple>();  //< no params

public static readonly EventDispatcher<(int, float)> playerEvent = new EventDispatcher<(int, float)>();  //< int, float param

==================


3: Register the listener function
GameplayEvents.playerEvent.AddEventListener(MyListenerFunction);

==================


4: Call the event
GameplayEvents.playerEvent.callEvent(ValueTuple.create());  <== no arguments

GameplayEvents.playerEvent.callEvent(new ValueTuple<int, float>(1,1.23));  <== int, float argument

==================


5:
Remember to unregister the event when the object is destroyed, otherwise you will get a null reference exception
(this usually happens when you forget, and then change scenes)

GameplayEvents.playerEvent.RemoveEventListener(MyListenerFunction);


---CHANGELOG---

Edited by Jordan - October 14, 2026
Removed the general "move" event and replaced it with two events called "movePressed" and "moveReleased"
Reasoning for this is because i had to deal with multiple inputs. If multiple inputs were done at the same time, the character moves very incorrectly
The 2 events handling it let me break it up between a move input, and whether you pressed another movement within the movement period (has a small cooldown window)
This lets me have a buffer system 
Basically means that during the movement cooldown, if i am holding down another direction to move, it will execute that movement as soon as the cooldown ends
And to account for someone changing their buffered input to a different one, the moveReleased deals with it (hence the name)
For more details about this stuff, go to InputEvents.cs and PlayerController.cs

Edited by Wilson - October 25 2026
Added crosshair left and right pressed events

///
Edited by Jordan - Nov 08, 2026
simplified the spell event stuff so its easier if we need more spellDeck and buttons. Aka, the same thing i did for the Oct 14 2026 movement stuff, but for spells

Edited by Wilson - November 23 2026
added level events (wave ended)
///
Edited by Talon Nov 26
Refactor some grid events

///
Edited by Jordan - Nov 27, 2026
added an event that spell that flags when a spell is cast. Useful for the cloneTurret so it knows to copy the spell when its owner casts a spell.
See CastSpellCard() in SpellCaster.cs
 */
