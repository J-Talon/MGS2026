using Entities.Abstract;
using Entities.Collectable.Base;
using Event;
using FX.Particle.Base;
using UnityEngine;

namespace Entities.Collectable
{
    public class CollectableChlorophyll: CollectableEntity
    {

        [SerializeField] private int value = 10;
        
        
        public override void OnGridEnter(Entity entity)
        {
            if (!isAlive)
                return;
                
            if (entity.GetEntityType() != EntityType.Player)
                return;
            
            //this would be better if player was subclassed
            PlayerController controller = entity.GetComponent<PlayerController>();
            
            //if controller is null let it throw an exception
            //cause at this state really, it should be guaranteed.
            //if there is any possibility that this is not true (there is),
            //that points to the case that there's some tech debt to resolve
            GameplayEvents.EntityEvents.CollectablePickupEvent.CallEvent((controller, this));
            
            controller.AddChlorophyll(value);
            GameplayEvents.EntityEvents.ChlorophyllIncreaseEvent.CallEvent((controller, value, controller.GetChlorophyll()));
            ParticleType.POOF.Play(this.transform.position);
            DespawnFull();
        }
        
        public void SetValue(int val) {
            this.value = val;
        }
        
    }
}