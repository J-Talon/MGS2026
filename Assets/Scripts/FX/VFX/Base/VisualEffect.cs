using UnityEngine;
using System.Threading;
using Grid;

/*
Abstract base class for vfx
Should not allow other functions to run in its entirety without Setup being ran once

@author Wilson (1oopy)

 Simplified the class and performed refactoring - Talon
 if you're gonna put renderers, follow through with it
 Otherwise I'm leaving it out

*/
namespace FX.VFX.Base
{
    public abstract class VisualEffect : MonoBehaviour
    {

        // Stats
        protected string effectType;
        protected bool initialized;
        protected int vfxID;


        private static int _staticId = 0;
        
        private static int GenerateId()
        {
            _staticId = Interlocked.Increment(ref _staticId );
            return _staticId;
        }

        

        // Set up
        // Pass an object reference through to set the vfx active renderer to the objects.
        public virtual void Setup(VFXType type)
        {
            if (initialized)
                return;
            
            this.effectType = type.GetAssetPath();
            this.vfxID = GenerateId();
            initialized = true;
        }
        
        
        ///called when the effect is created, after all initialization is done
        public virtual void OnPlay() { }

        
        ///just for the meantime, we'll destroy it
        ///maybe we'll put it into a reserve pool in the future
        public void Stop()
        {
            OnStop();
            VisualEffectsManager.GetInstance().Clear(this);
            Destroy(gameObject);
        }

        /// <summary>
        /// Returns the effect's current position vector.
        /// </summary>
        /// <returns>A <c>Vector2</c> containing the effect's position.</returns>
        /// <remarks>Author: Daniel (devlenko)</remarks>
        public Vector2 GetPosition()
        {
            return gameObject.transform.position;
        }

        public virtual void SetPosition(GridCell position)
        {
            SetPosition(position.GetCellPosition());
        }

        
        
        
        public virtual void SetPosition(Vector2 position)
        {
            SetPosition(position.x, position.y);
        }

        
        
        
        public virtual void SetPosition(Vector2Int position)
        {
            SetPosition(position.x, position.y);
        }

        
        
        
        public virtual void SetPosition(float x, float y)
        {
            gameObject.transform.position = new Vector3(x, y);
        }
        
        
        
        public int GetId() {return vfxID;}
        
        public string GetAssetPath() {return effectType;}
        
        protected virtual void Tick() { }
        
        protected virtual void OnStop() { }





    }
}
