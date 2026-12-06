namespace Entities.Abstract
{
    
    
    public abstract class EntityDrop {
        public abstract void Apply(PlayerController player);
    }


    //todo: fetch value data from level or something
    public class ChlorophyllDrop : EntityDrop
    {
        private int _value;
        public ChlorophyllDrop(int value) {
            this._value = value;
        }

        public void SetValue(int value) {
            this._value = value;
        }
        
        public override void Apply(PlayerController player) {
            player.AddChlorophyll(_value);
        }
    }


}