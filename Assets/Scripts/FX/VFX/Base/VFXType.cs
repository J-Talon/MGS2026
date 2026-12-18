using System.IO;
using Grid;
using UnityEngine;

/*
Effect types.
Different from particle effects.
Literally anything visual that particles cannot do (puddles, highlights, etc.)
The VFX can include particles in them!

@author Wilson (1oopy)

Talon - Refactored the system to streamline handling

edited by Jordan - Dec 11, 2026
*/
namespace FX.VFX.Base
{
    public class VFXType
    {
        private readonly string _assetPath;
        private readonly GameObject _prefab;

        public VFXType(string assetPath) {
            _assetPath = assetPath;
            _prefab = Resources.Load<GameObject>(assetPath);
        
            // Yells at you
            // indeed it does. Do you know why?
            if (_prefab == null) 
                throw new FileNotFoundException("[VFXType] Could not find the VFX asset:"+assetPath);
            
            if (_prefab.GetComponent<VisualEffect>() == null)
                throw new MissingComponentException("[VFXType] The particle asset "+assetPath+" must have a visual effect component");
        }


        public VisualEffect Create(Vector2 position) {
            return Create(position.x, position.y, Quaternion.identity);
        }

        

        public VisualEffect Create(GridCell position, Quaternion rotation)
        {
            Vector2Int vec = position.GetCellPosition();
            return Create(vec.x, vec.y, rotation);
        }

        
        
        public VisualEffect Create(float x, float y, Quaternion rotation) {
            GameObject o = Object.Instantiate(_prefab, Vector2.zero, rotation);
            VisualEffect wrapper = o.GetComponent<VisualEffect>();
            Object.DontDestroyOnLoad(o);

            o.transform.position = new Vector3(x, y, 0f);
            o.transform.rotation = rotation;

            wrapper.Setup(this);
            VisualEffectsManager.GetInstance().StartTracking(wrapper);

            wrapper.OnPlay();
            
            return wrapper;
        }




        public string GetAssetPath() { return _assetPath;}
        public GameObject GetPrefab() { return _prefab; }
        

        
        //built in the fashion of the particle system
        //because it is a system that can work for what we're doing here.
        
        /**
         * Yes, you can create particles inside the VFX classes.
         * but don't you dare try to manage particles with the VFX manager. the particle manager already does that. so USE IT.
         * -Talon
         */
        
        // TYPES add more if needed
        public static readonly VFXType GridPersistent = new VFXType("VFX/Prefabs/GridPersistent");
        public static readonly VFXType PlayerCrosshair = new VFXType("PlayerController/TestCrosshair");
        
        public static readonly VFXType ExplosionHighlight = new VFXType("Explosions/ExplosionHighlight");
    }
}

/*
Changelog

Jordan - Dec 11, 2026

swapped wrapper setup to be before StartTracking(wrapper)
this was because it was bugged and made all the thingys have the same id, giving a warning, then breaking. Swapping the order seems to have fixed the id sharing thing
 
*/
