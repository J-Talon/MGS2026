using FX.VFX.Base;

/*
Grid VFX
The vfx can only be played on the grid.
(Stuff like decals, sprites...)
@author Wilson (1oopy)

this isn't really necessary actually.
you can make simple subclass that isn't bound to the grid cell.


*/
namespace FX.VFX
{
    public class PersistentVFX : VisualEffect
    {
        
        protected override void OnPlay()
        {
            gameObject.SetActive(true);
        }

        protected override void OnStop()
        {
            gameObject.SetActive(false);
        }
    }
}
