// Authors: [Jacky, Jeremy, Mark]
// Added collectable entity check - Wilson October 26 2026
//edited by Jordan - Dec 24, 2026

using System;
using System.Data;
using Effect.Abstract;
using Entities.Abstract;
using Entities.Collectable.Base;
using Entities.Unit.Behaviour.Interfaces;
using Event;
using Grid;
using JetBrains.Annotations;
using UnityEngine;

namespace Entities.Unit
{
    /// <summary>
    /// Base unit class. Will make use of composition for specific behaviours
    /// </summary>
    public class EntityUnit : Entity, IUnitMoveSnappy, IUnitMoveSmooth, IUnitFire
    {
        //(Talon J) effect system
        public LocalizedEffectManager<EntityEffect> Effects { get; private set; }

        protected Renderer baseRenderer;

        public override void OnStart()
        {
        }


        /* Unity's Start() function on monobehaviours isn't called immediately.
         * This means that if we have any time critical functions such as cell occupancy (we do)
         * there is a race condition which means 2 entities can occupy the same cell
         * which isn't allowed
         */
        public override void Setup(bool friendly, EntityType type)
        {
            base.Setup(friendly, type);
            Effects = new LocalizedEffectManager<EntityEffect>();
            

            IGridSystemView gridManager = GridManager.instance;
            GridCell cell = gridManager.GetTileAtPosition(Vector2Int.RoundToInt(gameObject.transform.position));
            cell.EntityUnitOccupy(this); //register self to new cell
            
            baseRenderer = GetComponent<Renderer>();
            if (baseRenderer == null)
                throw new InvalidConstraintException("[EntityUnit] Renderer is null!");
        }
        


        /// <summary>
        /// Validates passed in firing data then creates projectile from factory
        /// </summary>
        /// <param name="deltaFiringPosition">The relative firing position to the unit</param>
        /// <param name="projectileType">actual unit to spawn</param>
        public void FireProjectile(Vector2Int deltaFiringPosition, EntityType projectileType)
        {
            Vector2 firePos = gameObject.transform.position + (Vector3Int)deltaFiringPosition;
            IGridSystemView gridManager = GridManager.instance;
            GridCell newCell = gridManager.GetTileAtPosition(Vector2Int.RoundToInt(firePos));
            if (newCell != null) //new cell exists
                EntityManager.GetInstance()
                    .GetEntity(projectileType, new Vector3(firePos.x, firePos.y, -1), isFriendly);
        }

        public virtual bool AddEffect(EntityEffect effect)
        {
            return this.Effects.AddEffect(effect);
        }

        //jank shit for units passing over grids. Passing units are probably dashing/retreating, so that means they overlap 2 grids at the same time quite often
        //because of this, we gotta determine which grid we should make them currently be passing on, aka which grid counts as their grid
        //because we cant just make it count as "im only covering half of grid x and half of grid y" due to how the game is designed and code is structured, gotta make a compromise
        //and so i made it so of the 2 grids your are currently overlapping, the one that counts is the one you cover more.
        //so if the unit is between 2 grids, but majority is on grid x, you count as passing state on grid x.
        //does that even make a lick of sense? idk, but it seems like a janky, but balanced way of determining if you should get hit by something
        //majority of you on grid x? -> get hit. Only a small portion of you on grid y? -> nah you didnt get hit in my book
        public Vector2Int PassingUnitOverlapping(Vector2Int hurtboxGrid)
        {
            //the grid the sprite is currently on. Used so that if the players hurtbox registered grid is different, it will match them
            Vector2Int spriteGrid = Vector2Int.RoundToInt(GetPosition());

            while (isAlive == true && hurtboxGrid.x != spriteGrid.x)
            {
                //grid checking stuff
                Vector2Int nextGrid = hurtboxGrid;

                //passing right
                if (spriteGrid.x - nextGrid.x > 0)
                {
                    nextGrid.x = nextGrid.x + 1;
                }

                //passing left
                else if (spriteGrid.x - nextGrid.x < 0)
                {
                    nextGrid.x = nextGrid.x - 1;
                }

                //update the grid data we are using. Leave the old grid, enter the new grid next to it
                IGridSystemView grid = GridManager.instance;
                GridCell oldCell = grid.GetTileAtPosition(hurtboxGrid);
                GridCell newCell = grid.GetTileAtPosition(nextGrid);

                LeaveGrid(oldCell);
                newCell.PassingUnitEnter(this);

                //collect colectable
                CollectableEntity collectable = newCell.OccupiedCollectable;
                if (collectable != null) collectable.OnGridEnter(this);

                hurtboxGrid = nextGrid;
            }

            //dead
            if (isAlive == false)
            {
                LeaveGrid(GridManager.instance.GetTileAtPosition(hurtboxGrid));
            }

            return hurtboxGrid;
        }

        //makes unit leave grid if they are occupying or passing by
        private void LeaveGrid(GridCell grid)
        {
            if (grid.PassingUnit == this)
            {
                grid.PassingUnitLeave();
            }

            else if (grid.OccupiedUnit == this)
            {
                grid.EntityUnitLeave();
            }
        }

        //unit exits occupying a grid, and enters a passing state (mostly for dash/retreat). See SpellActionDash.cs and SpellActionRetreat.cs
        public void EnterPassingState()
        {
            GridCell grid = GridManager.instance.GetTileAtPosition(Vector2Int.RoundToInt(GetPosition()));

            if (grid.OccupiedUnit == this)
            {
                grid.EntityUnitLeave();
                grid.PassingUnitEnter(this);
            }
        }

        /// <summary>
        /// Implementation of continuous movement
        /// </summary>
        /// <param name="deltaMovement"></param>
        public void MoveUnitSmooth(Vector2 deltaMovement)
        {
            gameObject.transform.position = gameObject.transform.position + (Vector3)deltaMovement;
        }


        public GridCell GetCurrentCell()
        {
            Vector2 pos = gameObject.transform.position;
            Vector2Int rounded = Vector2Int.RoundToInt(pos);

            GridCell cell = GridManager.instance.GetTileAtPosition(rounded);
            if (cell == null)
                throw new NullReferenceException("[EntityUnit] The referenced entity unit isn't on a grid cell!");
            return cell;
        }


        //whether the entity will stop terraforming actions
        public virtual bool BlocksTerraform() {
            return false;
        }
        
        
        /*
         * @author talon j
         * The reaction that the entity has to being pushed by another entity
         * mostly for terraforming actions
         *
         * return: true -> this entity created vacant space (it was destroyed or moved to another tile)
         *         false -> this entity did not move
         *
         * to avoid a never ending chain of calls, direction should be limited implicitly.
         * this means that if you push (0,1), the next entity cannot push (0,-1), as well as the
         * direction towards the enemy grid
         *
         * [!] this is a recursive method
         */
        public virtual bool PushReaction(Vector2Int initialPushDir) {
            int dirX = isFriendly ? -1 : 1;
            
            GridCell current = GetCurrentCell();
            GridCell reactionCell = current.GetRelativeCell(initialPushDir);
            
            
            //case 1  - move in direction of push
            if (Push(reactionCell, initialPushDir))
                return ForceMoveUnitSnappy(initialPushDir);
            
            //case 2 - push offset
            // -->   [^ v]   |   ^  [ --> ]

            Vector2Int alternatePushDir;
            bool res;
            
            //if y direction != 0, then we can ONLY try pushing in 1 direction, which is backwards
            if (initialPushDir.y != 0) {
                alternatePushDir = new Vector2Int(dirX, 0);
                reactionCell = current.GetRelativeCell(alternatePushDir);
                res = Push(reactionCell, alternatePushDir);

                res = res && ForceMoveUnitSnappy(alternatePushDir);
                return res;
            }
            
            //y == 0, so push up / down
            
            //try pushing up
            alternatePushDir = new Vector2Int(0, 1);
            reactionCell = current.Up();
            res = Push(reactionCell, alternatePushDir);

            if (res)
                return ForceMoveUnitSnappy(alternatePushDir);
            
            
            //try pushing down
            alternatePushDir = new Vector2Int(0, -1);
            reactionCell = current.Down();
            res = Push(reactionCell, alternatePushDir);

            if (res)
                return ForceMoveUnitSnappy(alternatePushDir);

            return false;
            
        }
        

        private bool Push(GridCell cell, Vector2Int pushDir) {
            if (cell == null)
                return false;
            
            if (!cell.isOccupied)
                return true;

            EntityUnit occupied = cell.OccupiedUnit;
            if (occupied == null)
                return true;

            return occupied.PushReaction(pushDir);
        }


        //
        public virtual void TerminalTerraformReaction() {
            Despawn();
        }

        
        

        public sealed override bool TakeDamage(float attackDamage)
        {
            return this.TakeDamage(attackDamage, null);
        }

        
        
        public virtual bool TakeDamage(float attackDamage, [CanBeNull] Entity source)
        {
            if (!isAlive || isInvulnerable || attackDamage <= 0f) return false;

            //(Talon J) effect system
            bool isCancelled = false;
            Effects.EffectCallback((effect) =>
            {
                effect.PreReceiveDamage(source, ref attackDamage, ref isCancelled);
            });
            if (isCancelled) return false;

            currentHealth -= attackDamage;
            if (currentHealth <= 0f) Despawn();
            return true;
        }

        /// <summary>
        /// Implementation of snappy based movement (int)
        /// also registers self to grid cell while also preventing movement if new grid cell is occupied
        /// To account for possible 0 delta movement, unregistration is done first to grid cell before registration to avoid unit accidentlaly unoccuppying its current cell
        ///
        /// Talon J: Add return true or false for whether the movement was successful
        /// </summary>
        /// <param name="deltaMovement"></param>
        public virtual bool MoveUnitSnappy(Vector2Int deltaMovement)
        {
            Vector2Int oldPos = Vector2Int.RoundToInt(gameObject.transform.position);
            Vector2Int newPos = Vector2Int.RoundToInt(gameObject.transform.position) + deltaMovement;
            IGridSystemView gridManager = GridManager.instance;
            GridCell newCell = gridManager.GetTileAtPosition(Vector2Int.RoundToInt(newPos));


            if (newCell.isOccupied) //new cell is not occupied, can move there
                return false;

            GridCell oldCell = gridManager.GetTileAtPosition(Vector2Int.RoundToInt(oldPos));

            //   (Talon J) effect system
            bool isCancelled = false;
            Effects.EffectCallback((effect) =>
            {
                effect.PreOnGridMove(oldCell, newCell, deltaMovement, ref isCancelled);
            });
            if (isCancelled) return false;


            LeaveGrid(oldCell); //unregister from old cell

            CollectableEntity collectable = newCell.OccupiedCollectable;
            if (collectable != null)
            {
                collectable.OnGridEnter(this);
            }

            newCell.EntityUnitOccupy(this); //register self to new cell
            transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
            Effects.EffectCallback((effect) => {
                effect.PostOnGridMove(oldCell, newCell, deltaMovement);
            });

            // Raise move event
            GameplayEvents.EntityEvents.UnitMoveEvent.CallEvent((this, oldPos, newPos));

            return true;
        }




        /*
         * @author Talon J
         * returns whether the direction that the entity wants to move towards is legal
         * i.e there are no entities blocking, it's not hostile, etc
         * DOES NOT account for effects
         *
         * ideally I'd wanna refactor the entire architecture to be more robust
         * cause this is a C + V
         * we'll have to worry about that later unfortunately cause this will be a can of worms already
         */
        public bool IsLegalMove(Vector2Int delta) {
            Vector2Int oldPos = Vector2Int.RoundToInt(transform.position);
            Vector2Int newPos = oldPos + delta;
            IGridSystemView grid = GridManager.instance;
            GridCell newCell = grid.GetTileAtPosition(newPos);

            // Fail cases
            if (newCell == null || newCell.isOccupied || newCell.isFriendly != isFriendly) return false;
            return true;
        }

        /// <summary>
        /// Moves the unit even if an effect would cancel the move (e.g. ensnare). Used for terraform knockback.
        /// Returns false if the target cell is missing, occupied, or not this unit's territory.
        /// </summary>
        ///
        /// todo: separate this out into a push() method and a true forciblyMove() method
        public virtual bool ForceMoveUnitSnappy(Vector2Int deltaMovement)
        {
            Vector2Int oldPos = Vector2Int.RoundToInt(transform.position);
            Vector2Int newPos = oldPos + deltaMovement;
            IGridSystemView grid = GridManager.instance;
            GridCell oldCell = grid.GetTileAtPosition(oldPos);
            GridCell newCell = grid.GetTileAtPosition(newPos);

            // Fail cases
            if (newCell == null || newCell.isOccupied || newCell.isFriendly != isFriendly || isAlive == false) return false;

            // Perform move
            LeaveGrid(oldCell);
            CollectableEntity collectable = newCell.OccupiedCollectable;
            if (collectable != null) collectable.OnGridEnter(this);
            newCell.EntityUnitOccupy(this);
            transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);

            // Raise move event
            GameplayEvents.EntityEvents.UnitMoveEvent.CallEvent((this, oldPos, newPos));

            return true;
        }

        public override void Despawn()
        {
            GridCell gridPosition = GetCurrentCell();
            LeaveGrid(gridPosition); //unregister from grid cell
            base.Despawn();
        }

        public override void Tick()
        {
            if (!isAlive) return;

            Effects.Tick(Time.deltaTime);

            if (!isInvulnerable && currentHealth <= 0) {
                Despawn();
            }
        }
        

        public virtual bool MoveUp()
        {
            return TryMoving(Vector2Int.up);
        }

        public virtual bool MoveRight()
        {
            return TryMoving(Vector2Int.right);
        }

        public virtual bool MoveDown()
        {
            return TryMoving(Vector2Int.down);
        }

        public virtual bool MoveLeft()
        {
            return TryMoving(Vector2Int.left);
        }
        

        // function to try to move in a direction, if it can it will
        public virtual bool TryMoving(Vector2Int dir)
        {
            Vector2Int currentPosition = Vector2Int.RoundToInt(GetPosition());
            Vector2Int newPosition = currentPosition + dir;

            IGridSystemView gridView = GridManager.instance;
            GridCell targetTile = gridView.GetTileAtPosition(newPosition);

            if (targetTile != null && targetTile.isFriendly == this.isFriendly && !targetTile.isOccupied)
            {
                MoveUnitSnappy(newPosition - currentPosition);
                return true;
                // Debug.Log("Valid move: " + dir.dir);
            }

            return false;
        }
        
        
        [NotNull]
        public virtual Renderer GetRenderer() {
            return baseRenderer;
        }
        
        
    }
}

/*
Changelog

///
Jordan - Dec 24, 2026

added support for the Passing state. 
This is for dash/retreat, because the user will move over grids, even if they are occupied, but they still need a way to get hit without overwriting occupancy
*/
