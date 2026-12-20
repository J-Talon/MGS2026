using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using NUnit.Framework.Internal.Commands;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace FX.Sound
{

    
    /*
     *@author Talon J
     * 
     */
    public class SoundBank
    {
        private readonly string _name;
        private bool _validated;
        private HashSet<GUID> _events;
        

        public SoundBank(String name) {
            this._name = name;
            _validated = false;
            _events = new HashSet<GUID>();
            Validate();
        }

        public void Validate()
        {
            if (_validated) return;
            
            
            RESULT res = RuntimeManager.StudioSystem.getBank(Formatted(), out Bank bank);
            if (!bank.isValid() || res != RESULT.OK)
                throw new FileNotFoundException("[SoundBank] "+ GetName() +" does not exist!");
            
            res = bank.getEventList(out EventDescription[] events);
            
            
            if (res != RESULT.OK)
                throw new InvalidConstraintException("[SoundBank] Issue resolving bank " + _name + " : " + res);

            foreach (EventDescription desc in events) {
                desc.getID(out GUID id);
                _events.Add(id);
            }


            _validated = true;
        }


        public bool HasSound(GUID id) {
            return _events.Contains(id);
        }
        

        public string GetName() {
            return _name;
        }

        public string Formatted() {
            return "bank:/" + _name;
        }



        public void LoadBank() {
            if (RuntimeManager.HasBankLoaded(_name)) return;
            RuntimeManager.LoadBank(_name);
        }


        public void UnloadBank() {
            if (!RuntimeManager.HasBankLoaded(_name)) return;
            RuntimeManager.UnloadBank(_name);
        }

        //todo: optimizations for loading / unloading banks
        
        //----------------------------------
        
        
        public static readonly SoundBank TestSounds = new SoundBank("TestSounds");
        public static readonly SoundBank TestMusic = new SoundBank("TestMusic");

    }



    /*
     *@author Talon J
     *
     */
    public class SoundType
    {
        private EventReference _event;
        
        private readonly string _path;
        private readonly SoundBank _bank;
        private bool _resolved;
        
        private Guid _soundGuid;

        public SoundType(SoundBank bank, string assetPath) {
            this._path = assetPath;
            this._bank = bank;
            ResolveEventReference();
        }


        public void ResolveEventReference() {
            
            RESULT res = RuntimeManager.StudioSystem.getEvent(_path, out EventDescription e);

            if (!e.isValid() || res != RESULT.OK)
                throw new FileNotFoundException("[SoundType] "+_path+" was not found in the sound file banks!");
            
            _event  = RuntimeManager.PathToEventReference(this._path);


            if (!_bank.HasSound(_event.Guid))
                throw new InvalidConstraintException("[SoundType] "+ _path +" is not part of bank "+_bank.GetName());
            
            _resolved = true;
        }

        public string GetPath() {
            return _path;
        }



        //-------------------------------------------------------------------
        
        

        public void PlayOneShot(float x, float y, float z = 0f) {
            this.PlayOneShot(new Vector3(x,y,z));
        }
        
        //one shot sounds cannot be tracked by the sound manager because they're immediately released
        public void PlayOneShot(Vector3 position)
        {
            if (!_resolved)
                throw new InvalidConstraintException("[SoundType] resolve the event reference first!");
            
            if (!RuntimeManager.HasBankLoaded(_bank.GetName()))
                RuntimeManager.LoadBank(_bank.GetName(), true);
            
            RuntimeManager.PlayOneShot(_event, position);
        }


        
        
        
        public EventInstance Play(float x, float y, float z = 0) {
            return this.Play(new Vector3(x, y, z));
        }

        
        

        public EventInstance Play(Vector3 position)
        {
            EventInstance instance = RuntimeManager.CreateInstance(_event);
            instance.set3DAttributes(position.To3DAttributes());
            RESULT res = instance.start();
            if (res != RESULT.OK)
                throw new InvalidConstraintException("[SoundType] Could not play sound " + _path + ": " + res);
            
            SoundManager.GetInstance().AddInstance(this, instance);
            return instance;
        }
        
    }

    
    
    /*
     Quick crash course for those who haven't used Fmod before:
     EventReference = Sound effect
     Bank = Collection of sounds. Like a cache. We use banks to save on memory, cause loading 100+ sounds is expensive. Try to not load them if not necessary
     Bus = sound category. used by fmod to group sounds to stop, start, etc. basically fmod's sound manager. this only works IF THE SOUNDS are SET INTO A SPECIFIC BUS

     To create a new sound:
     1. Use fMod studio.
     2. Open the project file for the sounds using fmod studio.
       [!!!] IF YOU LOSE THE PROJECT FILE YOU'RE TOAST. THERE IS NO WAY TO "DECOMPILE" BUILD BANKS. ALWAYS ENSURE YOU SAVE YOUR FMOD PROJECT,
       CAUSE IF YOU DON'T AND YOU LOSE IT, YOU'RE STARTING FROM SCRATCH. THIS IS ALSO WHY IT IS IMPORTANT THAT YOU SAVE IT SO THAT OTHERS CAN EDIT THE SOUNDS

     3. Place sounds into a bank.
     4. Build the banks and put them into the folder for sounds in the unity project.
     5. Refresh unity sound banks.
     6. Add a new sound type, play yer sound.
     
     Because I cannot guarantee that sounds are part of an actual bus, I genuinely cannot use references to buses here
     so we therefore need the sound manager
     
     if buses can be guaranteed then we can get rid of it

     */

    
    
    
    /*
     *
     * todo IMPORTANT [!!!!!!!111!!!!1!!!!!!!!!!!!!]
     *  if the sound that you play is called via Play() and not PlayOneShot() AND/OR the sound is looping,
     *  you MUST take care to release the sound once it is no longer needed
     * 
     * otherwise IT WILL CAUSE A MEMORY LEAK
     *                           MEMORY LEAK
     *                           MEMORY LEAK
     *                           MEMORY LEAK
     *                           MEMORY LEAK
     *                           MEMORY LEAK
     *                           MEMORY LEAK
     *                           MEMORY LEAK
     * 
     * 
     *  [!!!] This is only relevant for sounds that are created via Play() and not PlayOneShot(), AND for which are not looping
     * (to set a song to loop you must edit it in the fmod project)
     *
     * The repository for the fmod project is here:
     * https://github.com/J-Talon/TerraTrellisSounds
     *
     *  if they're not played via one shot, we put them in the manager as a safety net, but it's still MUST BE MANAGED
     *  (this is why Play() returns an event reference)
     * - Talon
     * 
     */
    static class FModSound {
        public static readonly SoundType TestSound1 = new SoundType(SoundBank.TestSounds, "event:/Test/TestSound1");
        public static readonly SoundType TestSound2 = new SoundType(SoundBank.TestSounds, "event:/Test/TestSound2");

        public static readonly SoundType TestMusic1 = new SoundType(SoundBank.TestMusic, "event:/Test/TestMusic1");
        public static readonly SoundType TestMusic2 = new SoundType(SoundBank.TestMusic, "event:/Test/TestMusic2");




    }




    
    
    
}