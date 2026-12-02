using UnityEngine;
using System.Threading;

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

        private bool _playing;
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

        
        public void Play()
        {
            _playing = true;
            OnPlay();
        }
        
        
        
        public void Stop()
        {
            _playing = false;
            OnStop();
            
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
        
        public string GetVFXType() {return effectType;}
     
        
        protected virtual void Tick(){}
        
        protected abstract void OnPlay();
        protected abstract void OnStop();

        
        

        
    }
}
