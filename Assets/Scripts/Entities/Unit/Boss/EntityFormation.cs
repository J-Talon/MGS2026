using System.Collections.Generic;
using System.Data;
using System.Linq;
using Grid;
using UnityEngine;

namespace Entities.Unit.Boss
{
    
    
    /* @Author Talon J
     * 
     * boss architecture, part 1
     * There isn't really a good way to do the boss without having to refactor our system
     * -> we can't use colliders cause explosions, bullets wouldn't work without alotta refactoring
     * -> we can't smear the occupied cell of an entity over multiple cells cause then GetOccupiedCell() won't be reliable
     * -> We also can't use offsets for the same reason
     * -> Which would also potentially mess with the spell casting, etc
     *  > also can't do this cause I know, I FRICKIN KNOW that gd is gonna get a smart idea and say
     * "so we decided to make the boss toxic sludge. can you guys make it separate into smaller sludglings???"
     *
     * -> We could define a master-slave relationship using different entity types though
     * that's basically what this is
     *
     * this is in no way ideal and it would have been nice to manage this differently.
     *
     * now for the purposes of simplicity this system only supports rectangular formations
     * I'm not gonna support egg shaped or y shaped, etc
     * 
     * 
     * 
     *
     * just a rundown of the physics for this:
     * 1. Effects and damage that affect any of the parts are piped to the formation core instead
     * 2. you should use the formation to move stuff, since that's the controlling variable for everything
     * the idea is that you call the formation's methods, and then that calls the stuff in the core / parts depending on what it is
     *
     * now unfortunately cause of cyclic calling stuff we can't just pipe the behaviour by overriding the
     * methods for moving
     * I.e if we said:
     *
     * EntityUnit.MoveLeft() {
     *   formation.moveLeft();
     * }
     *
     * we'd get a stackoverflow eventually
     * so unfortunately, that means the behaviours gotta be changed instead.
     *
     *
     * in whatever thing you have, instead of going:
     * Entity.MoveLeft()
     *
     * you essentially gotta do:
     * 
     * Entity.GetFormation().MoveLeft()
     *
     * 
     */
    
    
    public class EntityFormation {
        
        private BossCore _core;
        private Dictionary<int, BaseBossComponent> _parts;
 
        private List<BaseBossComponent> _sortByX;
        private List<BaseBossComponent> _sortByY;

        private int dimensionX;
        private int dimensionY;
        
        
        private int _modifyId;
        private int _compileId;

        public EntityFormation(BossCore core)
        {
            this._core = core;
            _parts = new Dictionary<int, BaseBossComponent>();
            _core.EnterFormation(this);
            _compileId = 0;
            _modifyId = 1;
        }

        public void AddPart(BaseBossComponent unit) {
            if (_parts.ContainsKey(unit.GetEntityID()))
                return;
            
            _parts[unit.GetEntityID()] = unit;
            _modifyId++;
        }


        public void RemovePart(BaseBossComponent unit) {
            _parts.Remove(unit.GetEntityID());
            _modifyId++;
        }

        public BossCore GetCore() {
            return _core;
        }


        //validates if the formation is 0.k
        public void Compile()
        {
            _sortByX = _parts.Values.ToList();
            _sortByY = _parts.Values.ToList();

            _sortByX.Sort((a, b) =>
            {
                Vector2Int posA = a.GetCurrentCell().GetCellPosition();
                Vector2Int posB = b.GetCurrentCell().GetCellPosition();
                return posA.x > posB.x ? 1 : -1;
            });

            _sortByY.Sort((a, b) =>
            {
                Vector2Int posA = a.GetCurrentCell().GetCellPosition();
                Vector2Int posB = b.GetCurrentCell().GetCellPosition();
                return posA.y > posB.y ? 1 : -1;
            });

            if (_sortByY.Count <= 0)
                throw new InvalidConstraintException("[EntityFormation] formation must have at least 1 entity!");


            if (_sortByY.Count == 1) {
                _compileId = _modifyId;
                return;
            }


            int dimX = 0, dimY = 0;
            GridCell xRef = _sortByX[0].GetCurrentCell();
            GridCell yRef = _sortByY[0].GetCurrentCell();

            //x
            for (int i = 0; i < _sortByX.Count; i++)
            {
                int x = _sortByX[i].GetCurrentCell().GetCellPosition().x;
                if (x == xRef.GetCellPosition().x)
                    dimX++;
                else break;
            }

            for (int i = 0; i < _sortByY.Count; i++)
            {
                int y = _sortByY[i].GetCurrentCell().GetCellPosition().y;
                if (y == yRef.GetCellPosition().y)
                    dimY++;
                else break;
            }
            
            if (dimX * dimY != _parts.Count)
                throw new InvalidConstraintException("[EntityFormation] formation is not rectangular");

            dimensionX = dimX;
            dimensionY = dimY;
            _compileId = _modifyId;
        }



        //-------------------------------------------------------------
        public bool CanMoveLeft()
        {
            Vector2Int direction = Vector2Int.left;
            bool isValid = true;
            for (int i = 0; i < dimensionX; i++) {
                BaseBossComponent sen = _sortByX[i];
                isValid = isValid && sen.IsLegalMove(direction);
            }

            return isValid;
        }


        public bool ForceMoveLeft() {

            if (_compileId != _modifyId)
                throw new InvalidConstraintException("[EntityFormation] compile id and modify ids must match for accurate operations!");
            
            if (!CanMoveLeft())
                return false;

            Vector2Int direction = Vector2Int.left;
            for (int i = 0; i < _sortByX.Count; i++) {
                BaseBossComponent sen = _sortByX[i];
                sen.ForceMoveUnitSnappy(direction); //we require forces to override any effects the components have
            }
            return true;
        }

        //-------------------------------------------------------------

        public bool CanMoveRight()
        {
            Vector2Int direction = Vector2Int.right;
            bool isValid = true;
            int lastIndex = _sortByX.Count - 1;
            for (int i = lastIndex; i > (lastIndex - dimensionX); i--) {
                BaseBossComponent comp = _sortByX[i];
                isValid = isValid && comp.IsLegalMove(direction);
            }

            return isValid;
        }


        public bool ForceMoveRight() {
            if (_compileId != _modifyId)
                throw new InvalidConstraintException("[EntityFormation] compile id and modify ids must match for accurate operations!");

            if (!CanMoveRight())
                return false;

            Vector2Int direction = Vector2Int.right;
            for (int i = _sortByX.Count - 1; i >= 0; i--) {
                BaseBossComponent comp = _sortByX[i];
                comp.ForceMoveUnitSnappy(direction);
            }

            return true;
        }
        
        //--------------------------------------------------------



        public bool CanMoveUp() {
            Vector2Int direction = Vector2Int.up;
            bool isValid = true;
            
            int lastIndex = _sortByY.Count - 1;
            for (int i = lastIndex; i > (lastIndex - dimensionY); i--) {
                BaseBossComponent comp = _sortByY[i];
                isValid = isValid && comp.IsLegalMove(direction);
            }
            return isValid;
        }

        public bool ForceMoveUp() {
            if (_compileId != _modifyId)
                throw new InvalidConstraintException("[EntityFormation] compile id and modify ids must match for accurate operations!");

            if (!CanMoveUp())
                return false;

            Vector2Int direction = Vector2Int.up;
            for (int i = _sortByY.Count - 1; i >= 0; i --) {
                BaseBossComponent comp = _sortByY[i];
                comp.ForceMoveUnitSnappy(direction);
            }

            return true;
        }

        
        
        //=-----------------------------------------------------------------
        
        public bool CanMoveDown() {
            Vector2Int direction = Vector2Int.down;
            bool isValid = true;
            for (int i = 0; i < dimensionY; i++) {
                BaseBossComponent sen = _sortByY[i];
                isValid = isValid && sen.IsLegalMove(direction);
            }
            return isValid;
        }
        
        
        
        public bool ForceMoveDown() {
            if (_compileId != _modifyId)
                throw new InvalidConstraintException("[EntityFormation] compile id and modify ids must match for accurate operations!");
            
            if (!CanMoveDown())
                return false;

            Vector2Int direction = Vector2Int.down;
            for (int i = 0; i < _sortByY.Count; i++) {
                BaseBossComponent comp = _sortByY[i];
                comp.ForceMoveUnitSnappy(direction);
            }

            return true;
        }


        public bool TryMoving(Vector2Int direction) {
            int x = direction.x;
            int y = direction.y;
            if (x > 0)
                return ForceMoveLeft();
            
            if (x < 0)
                return ForceMoveDown();

            if (y > 0)
                return ForceMoveUp();

            if (y < 0)
                return ForceMoveDown();

            return false;
        }

        
        //frees all entities in the formation to do their own thing
        public void Disband() {
            _core.LeaveFormation();
            
            List<BaseBossComponent> comps = _parts.Values.ToList();
            for (int i = comps.Count - 1; i >= 0; i--) {
                comps[i].LeaveFormation();
            }
        }


        //destroys the formation excluding the core
        //the core should handle it's own despawning
        //if it was part of the formation, then all damage, etc should be piped to it,
        //therefore you really shouldn't need to worry about it
        //if you do, then something wack has gone on
        public void Destroy() {
            _core.LeaveFormation();
            
            List<BaseBossComponent> comps = _parts.Values.ToList();
            for (int i = comps.Count - 1; i >= 0; i--) { 
                comps[i].Despawn();
            }
            
            _parts.Clear();
            _sortByX.Clear();
            _sortByY.Clear();
        }
    }
}