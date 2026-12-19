using System.Collections.Generic;
using System.Data;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace FX.Sound
{

    
    /*
     * @author Talon J
     */
    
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
        private Bus _masterBus;
        
        //todo bank loading / unloading 
        
        
        private SoundManager() {
            RESULT res = RuntimeManager.StudioSystem.getBus("bus:/", out _masterBus);
            if (res != RESULT.OK)
                throw new InvalidConstraintException("[Sound manager] Master bus not found!" + res);
            
            _events = new Dictionary<string, List<EventInstance>>();
        }

        public static SoundManager GetInstance() {
            if (_instance == null)
                _instance = new SoundManager();                                                                                                                                    
            return _instance;
        }


        public bool SetGlobalVolume(float percent) {
            return _masterBus.setVolume(percent) == RESULT.OK;
        }


        public bool Pause(bool pause) {
           return _masterBus.setPaused(pause) == RESULT.OK;
        }


        public bool IsPaused()
        { 
            RESULT res = _masterBus.getPaused(out bool paused);
            if (res != RESULT.OK)
                throw new InvalidConstraintException("[SoundManager] could not get pause status of master bus: " + res);
            return paused;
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
        
        


        public bool StopAllSounds(FMOD.Studio.STOP_MODE mode = STOP_MODE.IMMEDIATE) {
            RESULT res = _masterBus.stopAllEvents(mode);
            _events.Clear();
            return res == RESULT.OK;
        }





    }
}
