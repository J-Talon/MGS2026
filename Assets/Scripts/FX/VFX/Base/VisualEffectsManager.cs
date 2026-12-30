using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

/*
Manages visual effects.
Different from particle effects.
Literally anything visual that particles cannot do (puddles, highlights, materials, etc.)
In this case I am using a sprite for the player's crosshair.
The VFX can include particles in them! (maybe)

This is basically completely copied from EntityManager.cs (Oct 25 2026)
(I'm sorry, I'm not writing another manager if there is one that exists and works. Please forgive me.)
Some slight changes:
    - No factory script, it spawns the object here (Probably gonna change in the future oh well)
    - Added UniqueID assignment to the manager

@author Wilson (1oopy)

Modified by Talon - Refactoring
*/
namespace FX.VFX.Base
{
    public class VisualEffectsManager
    {
        //tip for you: 
        // It is good form to use primitive types as keys for maps instead of compound objects.
        // this is especially true for OOP languages like java, where objects such as 2 vectors with the same coordinate will be treated
        // as separate objects.
        // strings are the exception
        // - Talon
        
        private readonly Dictionary<int, VisualEffect> _activeEffects = new();


        private static VisualEffectsManager _instance = null;

        public static VisualEffectsManager GetInstance()
        {
            if (_instance == null)
                _instance = new VisualEffectsManager();

            return _instance;
        }
         
        
        public void StartTracking(VisualEffect effect)
        {
            _activeEffects.Add(effect.GetId(), effect);
        }
        

        [CanBeNull]
        public VisualEffect GetById(int id)
        {
            return _activeEffects.GetValueOrDefault(id, null);
        }

        /// <summary>
        /// Gets a list of all currently active VFX objects with the same path.
        /// </summary>
        /// <param name="assetPath">The path name to compare with.</param>
        /// <returns>A list of the same VFX object.</returns>
        /// <remarks>Author: Daniel (devlenko)</remarks>
        public List<VisualEffect> GetAllByPath(string assetPath)
        {
            return _activeEffects.Where(kvp => kvp.Value.GetAssetPath() == assetPath)
                                 .Select(kvp => kvp.Value)
                                 .ToList();
        }

        public void Clear(VisualEffect effect) {
            _activeEffects.Remove(effect.GetId());
        }


        public void ClearByType(VFXType type)
        {
            
        }

        
        
        
        
        
        


        // Stealing doesn't necessarily mean it will fit your use case. Consider that before you
        // steal. You had GridVFX and a manager, but you were not even using it to instantiate effects which renders it useless.
        // Think before you steal. Don't just do what someone else does because they're doing it. 

        /*
    get an effect from pool
    (Stolen from EntityManager)

    If effect with matching type exists in pool, reset it and return it.
    Else create a new one and return it
    */
    
    
        // public VisualEffect GetVisualEffect(VFXType type, Vector3? initPosition = null, GameObject otherObject = null)
        // {
        //     Vector3 position = initPosition ?? Vector3.zero;
        //
        //     VisualEffect vfx;
        //
        //     if (_reservePool.ContainsKey(type) != true) //pool list for this specific effect doesn't even exist
        //     {
        //         _reservePool.Add(type, new Queue<VisualEffect>());
        //     }
        //
        //     if (_reservePool[type].Count == 0) //no effects were pooled, must make a new one
        //     {
        //         //prefab should never be null
        //         //this is checked in vfx type, rendering the check here redundant
        //         GameObject prefabToSpawn = type.GetPrefab();
        //         vfx = Object.Instantiate(prefabToSpawn, position, Quaternion.identity).GetComponent<VisualEffect>();
        //         Object.DontDestroyOnLoad(vfx); //ensure vfx that is part of pool system cannot be destroyed via scene change
        //
        //         vfx.Setup(type, position, otherObject);
        //     }
        //     else
        //     { //can remove from pool, set up and return it
        //         vfx = _reservePool[type].Dequeue();
        //     
        //         vfx.Setup(type, position, otherObject);
        //     }
        //
        //     //Debug.Log("adding " + entity.GetEntityID());
        //     _activeEffects.Add(vfx.GetVFXID(), vfx); //add to active dictionary for tracking
        //     return vfx;
        // }

        /*
    return an effect to the pool
    (Stolen from EntityManager)
    */
        // public void ReturnVisualEffect(VisualEffect vfx)
        // {
        //     _activeEffects.Remove(vfx.GetVFXID()); //remove from active dictionary
        //
        //     //disable and ensure it won't be removed on scene change, etc...
        //     vfx.gameObject.SetActive(false);
        //
        //     if (_reservePool.ContainsKey(vfx.GetAssetPath()) != true) //will have to instantiate the new dictionary element since it didn't exist in pool before 
        //     {
        //         _reservePool.Add(vfx.GetAssetPath(), new Queue<VisualEffect>());
        //     }
        //
        //     _reservePool[vfx.GetAssetPath()].Enqueue(vfx); //add to pool
        // }

        // To be called manually to unregister an effect (in the event it should be destroyed rather than be pooled)
        // public void Unregister(VisualEffect vfx)
        // {
        //     _activeEffects.Remove(vfx.GetVFXID());
        // }

       // #endregion Pooling
    }
}
