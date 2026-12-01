using Particle.Interfaces;
using UnityEngine;


/*
 * @Author Talon J
 *
 *  Particle wrapper base wraps unity's particle system
 *  define subclasses of particle wrapper base for more complex functionality
 *
 *
 * 
 */
namespace FX.Particle.Base
{
    public abstract class ParticleWrapperBase : MonoBehaviour, IParticleWrapper
    {
        protected ParticleSystem particleEmitter;
        
        private string _particleType; //this is used as identification for the particle to denote type
        private bool _initialized;


        protected abstract void OnStop();

        protected abstract void OnPlay();



        private void Awake() {
            particleEmitter = GetComponent<ParticleSystem>();
            DontDestroyOnLoad(gameObject);
        }
       
        
        /**
         * Do not modify or define your own OnParticleSystemStopped function. Instead override the
         * OnStop function in a subclass.
         * You should have good reason to want to modify this. 
         */
        private void OnParticleSystemStopped() {
            ParticleManager.GetInstance().ReturnObject(this);
            this.OnStop();
        }
        
        
        /**
         *
         * You can also use this to return this object to the manager
         * 
         */
        public void Clear() {
            ParticleManager.GetInstance().ReturnObject(this);
        }


        /**
         * UNDER NO CIRCUMSTANCE should you call this function by itself.
         * Instead do ParticleManager.GetInstance().ReturnObject(particle) to stop the particle from playing
         * Doing this without returning the particle will cause it to not be properly tracked by the manager.
         *
         *You can also use the Clear() function above to return this particle to the manager
         * 
         */
        public void StopPlaying()
        {
            gameObject.SetActive(false);
            particleEmitter.Stop();
            gameObject.transform.SetParent(null); //if for some reason people attach them to objects
            gameObject.transform.localScale = Vector3.one;

        }
        
        
        /**
         *  use this function to set the parent of a particle object
         *  so that the scale is preserved. Useful if you need particle objects to follow
         *  their parent objects without wanting to call Update() every tick
         *
         */
        public void SetScaledParent(Transform parent)
        {
            Transform form = gameObject.transform;
            Vector3 lossyScale = form.lossyScale;
            
            form.parent = parent;
            form.localScale = lossyScale;
        }
        
        

        /**
         * UNDER NO CIRCUMSTANCE should you call this function by itself if you want it to be automatically handled
         * by the particle manager
         * Create a new particle instead.
         */
        public void StartPlaying()
        {
            transform.SetParent(null);  //if for some reason people attach them to objects
            gameObject.SetActive(true);
            transform.localScale = Vector3.one;
            
            if (particleEmitter.isEmitting) return;
            particleEmitter.Play();
            this.OnPlay();
        }


        public string GetAssetPath() {
            return _particleType;
        }

        public ParticleSystem GetParticleSystem() {
            return this.particleEmitter;
        }



        public void Initialize(string particleType)
        {
            if (_initialized) return;
            
            _particleType = particleType;
            _initialized = true;
        }
        
        
    }
}