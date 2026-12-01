using System.Collections.Generic;
using System.Threading;
using FX_Manager.VFX.Base;
using UnityEngine;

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
namespace FX.VFX
{
    public class VisualEffectsManager
    {
        /// Track effects that are no longer actively used
        /// Key of vfx type to check specific lists for those specific vfx
        private readonly Dictionary<VFXType, Queue<VisualEffectBase>> _reservePool = new();
        private readonly Dictionary<int, VisualEffectBase> _activeEffects = new();

        /// Singleton instance
        private static VisualEffectsManager _instance = null;

        /// Returns the singleton instance.
        public static VisualEffectsManager GetInstance()
        {
            if (_instance == null)
                _instance = new VisualEffectsManager();

            return _instance;
        }

        // Unique ID assignment
        private static int _nextVfxid = 0;

        public static int GetUniqueID()
        {
            return Interlocked.Increment(ref _nextVfxid);
        }

        #region stats

        public int GetTotalPooledVFXCount()
        {
            int totalPooled = 0;
            foreach (var vfxType in _reservePool)
            {
                totalPooled += vfxType.Value.Count;
            }
            return totalPooled;
        }

        public int GetActiveVFXCount()
        {
            return _activeEffects.Count;
        }

        public int GetAllVFXCount()
        {
            return GetTotalPooledVFXCount() + GetActiveVFXCount();
        }

        #endregion

        #region Pooling Handling

        /*
    get an effect from pool
    (Stolen from EntityManager)

    If effect with matching type exists in pool, reset it and return it.
    Else create a new one and return it
    
    Stealing doesn't necessarily mean it will fit your use case. Consider that before you
    steal. You had CellVFX and a manager, but you were not even using it to instantiate effects.
    - Talon
    */
        public VisualEffectBase GetVisualEffect(VFXType type, Vector3? initPosition = null, GameObject otherObject = null)
        {
            Vector3 position = initPosition ?? Vector3.zero;

            VisualEffectBase vfx;
        
            if (_reservePool.ContainsKey(type) != true) //pool list for this specific effect doesn't even exist
            {
                _reservePool.Add(type, new Queue<VisualEffectBase>());
            }

            if (_reservePool[type].Count == 0) //no effects were pooled, must make a new one
            {
                //prefab should never be null
                //this is checked in vfx type, rendering the check here redundant
                GameObject prefabToSpawn = type.GetPrefab();
                vfx = Object.Instantiate(prefabToSpawn, position, Quaternion.identity).GetComponent<VisualEffectBase>();
                Object.DontDestroyOnLoad(vfx); //ensure vfx that is part of pool system cannot be destroyed via scene change

                vfx.Setup(type, position, otherObject);
            }
            else
            { //can remove from pool, set up and return it
                vfx = _reservePool[type].Dequeue();
            
                vfx.Setup(type, position, otherObject);
            }

            //Debug.Log("adding " + entity.GetEntityID());
            _activeEffects.Add(vfx.GetVFXID(), vfx); //add to active dictionary for tracking
            return vfx;
        }

        /*
    return an effect to the pool
    (Stolen from EntityManager)
    */
        public void ReturnVisualEffect(VisualEffectBase vfx)
        {
            _activeEffects.Remove(vfx.GetVFXID()); //remove from active dictionary

            //disable and ensure it won't be removed on scene change, etc...
            vfx.gameObject.SetActive(false);

            if (_reservePool.ContainsKey(vfx.GetVFXType()) != true) //will have to instantiate the new dictionary element since it didn't exist in pool before 
            {
                _reservePool.Add(vfx.GetVFXType(), new Queue<VisualEffectBase>());
            }

            _reservePool[vfx.GetVFXType()].Enqueue(vfx); //add to pool
        }

        /// To be called manually to unregister an effect (in the event it should be destroyed rather than be pooled)
        public void Unregister(VisualEffectBase vfx)
        {
            _activeEffects.Remove(vfx.GetVFXID());
        }

        #endregion Pooling
    }
}
