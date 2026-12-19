using System.Collections.Generic;
using FMOD;
using FMOD.Studio;
using Unity.VisualScripting;

namespace FX.Sound
{

    public class SoundManager
    {
        private static SoundManager _instance = null;
        
        /*
        Because I cannot guarantee that sounds are part of an actual bus, we need this
        unless we can QA that all sounds are from a bus
        cause otherwise there's literally no other way to reference them aside from the master bus
        and that (to my knowledge) doesn't have a release all function
        
        */
        private Dictionary<string, List<EventInstance>> _events;
        
        //todo bank loading / unloading 
        
        
        private SoundManager() {
            _events = new Dictionary<string, List<EventInstance>>();
        }

        public static SoundManager GetInstance() {
            if (_instance == null)
                _instance = new SoundManager();                                                                                                                                    
            return _instance;
        }


        public void SetGlobalVolume(float percent)
        {
            
        }


        public void AddInstance(SoundType type, EventInstance reference) {
            
            List<EventInstance> instances = _events.GetValueOrDefault(type.GetPath(), null);
            if (instances == null) {

                instances = new List<EventInstance>();
                _events[type.GetPath()] = instances;
            }

            instances.Add(reference);
        }


        public void StopSoundByType(SoundType type, FMOD.Studio.STOP_MODE mode = STOP_MODE.IMMEDIATE) {
            List<EventInstance> instances = _events.GetValueOrDefault(type.GetPath(), null);
            if (instances == null)
                return;

            for (int i = instances.Count - 1; i >= 0; i--)
            {
                EventInstance inst = instances[i];

                if (!inst.isValid()) {
                    instances.RemoveAt(i);
                    continue;
                }

                inst.stop(mode);
                inst.release();
                instances.RemoveAt(i);
            }
        }


        public void StopAllSounds()
        {
            
            
        }





    }
}
