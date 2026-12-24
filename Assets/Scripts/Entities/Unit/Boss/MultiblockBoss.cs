using Entities.Abstract;
using Entities.Unit.Behaviour;
using UnityEngine;

namespace Entities.Unit.Boss {
    public class MultiblockBoss: EntitySentient {


        /*
         the filler and boss handle should ideally have no texture
         let the handle manage a separate renderer which actually deals with the render of the boss sprite, etc
         
         
         * Why is this?
         *  -> the boss handle is not guaranteed to be in the center of the formation (what's the center of a 2x2? that's off-grid)
         *  -> I know that gd is gonna come to us and say
         * "I want the boss to have a cool entry animation!!!"
         * "I want the boss to leave the arena and then come back!!!"
         * "I want the boss to split into multiple mini boss guys!!!"
         * "I want the boss to jump around on the grid tiles instead of snapping to them!"
         * 
         * The idea is this:
         * let this class be the renderer and controller for whatever amazing boss ideas they have
         * (alll the effects, allllll the damage, etc is routed here)
         * 
         * and then let the filler entities be the actual hitbox of the boss
         */

        
        [SerializeField] private int dimensionX = 1;
        [SerializeField] private int dimensionY = 1;
        
        private readonly EntityType _filler = EntityType.UnitTest;
        
        public override void Setup(bool friendly, EntityType type) {
            base.Setup(friendly, type);
            CreateFormation();
        }

        
        public void CreateFormation() {
            formation = new EntityFormation(this);
        }


        public override void Despawn() {
            formation.Disband();
            base.Despawn();
        }
    }
}