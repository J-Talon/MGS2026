using System.Data;
using Effect.Abstract;
using Entities.Abstract;
using Entities.Unit.Behaviour;
using FX.VFX;
using FX.VFX.Base;
using Grid;
using UnityEngine;

namespace Entities.Unit.Boss {
    public class BossCore: BaseBossComponent {


        /*
         the filler and boss handle should ideally have no texture
         let the handle manage a separate renderer which actually deals with the render of the boss sprite, etc
         
         
         * Why is this?
         *  -> the boss handle is not guaranteed to be in the center of the formation (what's the center of a 2x2? that's off-grid)
         *  -> I know that gd is gonna come to us and say
         * "I want the boss to have a cool entry animation!!!"
         * "I want the boss to leave the arena and then come back!!!"  <<== Oh look they already did
         * "I want the boss to split into multiple mini boss guys!!!"
         * "I want the boss to jump around on the grid tiles instead of snapping to them!"
         * "I want the boss to do a triple backflip and fire 3 projectiles at the player!"
         * 
         * The idea is this:
         * let this class be the renderer and controller for whatever amazing boss ideas they have
         * (alll the effects, allllll the damage, etc is routed here)
         * 
         * and then let the filler entities be the actual hitbox of the boss
         *
         *
         *
         * challenges:
         *  => effects!!!! For flip sake we're gonna need to make effects compatible with this renderer
         *   ==> we're probably gonna need to make entities return a renderer object to make this work
         * 
         *  => Spellllllllssssssss!!!! ... we're gonna need to define a custom spell caster class augghhhhhhh!!!!!
         *
         *
         *   boss tutorial :
         *
         *  The boss is 2 things:
         *  1: A group of entities which serve as the hitbox of the boss (entity formation)
         *  2: An EntityVFX object which acts as the visual representation of the boss
         *
         *  this way, we can separate out whatever crap game design wants us to do and par it onto the EntityVFX object
         *   heck we should be able to plop a spell caster onto the VFX if we really wanted to
         *
         *  The idea is that the behaviour gets control of the renderer where needed.
         *  This means that the hitbox and the renderer is detached, so if game design wants the thing to bounce, it can bounce.
         *   if they want it to fly, it can fly.
         *
         *  (This is why the renderer is currently just sitting there)
         *   
         *
         *
         * 
         */

        /*
         * todo:
         * - make the boss accept a spellcaster
         * - make boss specific behaviours
         */
        
        
        [SerializeField] private static int dimensionX = 3;
        [SerializeField] private static int dimensionY = 3;

        private VisualEffect _coreRenderer;
        
        
        
        public override void Setup(bool friendly, EntityType type) {
            base.Setup(friendly, type);
            NewFormation(EntityType.BossComponent);
            
            _coreRenderer = VFXType.BossRenderer.Create(transform.position);
        }

        
        public void NewFormation(EntityType siblings) {
            formation = new EntityFormation(this);
            EntityManager entityMan = EntityManager.GetInstance();
            GridManager gridMan = GridManager.instance;
            Vector2Int currentCell = GetCurrentCell().GetCellPosition();
            
            for (int x = 0; x < dimensionX; x++) {
                for (int y = 0; y < dimensionY; y++) {

                    if (x == y && x == 0)
                        continue;
                    
                    Vector2Int position = new Vector2Int(currentCell.x + x, currentCell.y - y);
                    GridCell cell = gridMan.GetTileAtPosition(position);

                    if (cell == null)
                        throw new InvalidConstraintException("[BossCore] There is not enough space to create a formation here!");

                    if (cell.isOccupied || cell.isFriendly != this.isFriendly)
                        throw new InvalidConstraintException("[BossCore] Boss should only be on corrupted tiles!");

                    BaseBossComponent comp = (BaseBossComponent)entityMan.GetEntity(siblings, cell);
                    comp.EnterFormation(formation);
                }
            }
            
            formation.Compile();
        }


        public override bool BlocksTerraform() {
            return true;
        }

        public override bool PushReaction(Vector2Int initialPushDir) {
            float damage = maxHealth / 10f;
            TakeDamage(damage);
            return false;
        }


        public override bool MoveLeft() {
            if (formation == null)
                return base.MoveLeft();
            
            return formation.ForceMoveLeft();
        }


        public override bool MoveRight() {
            if (formation == null)
                return base.MoveRight();
            
            return formation.ForceMoveRight();
        }

        public override bool MoveUp() {
            if (formation == null)
                return base.MoveUp();
            
            return formation.ForceMoveUp();
        }

        public override bool MoveDown() {
            if (formation == null)
                return base.MoveDown();
            
            return formation.ForceMoveDown();
        }

        public override bool TryMoving(Vector2Int dir) {
            if (formation == null)
                return base.TryMoving(dir);
            
            return formation.TryMoving(dir);
        }


        public override Renderer GetRenderer() {
            return _coreRenderer.GetRenderer();
        }


        public override void Despawn() {
            
            if (formation != null)
                formation.Destroy();
            
            base.Despawn();
        }
    }
}