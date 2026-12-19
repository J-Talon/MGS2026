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


        public bool Has(GUID id) {
            return _events.Contains(id);
        }
        

        public string GetName() {
            return _name;
        }

        public string Formatted() {
            return "bank:/" + _name;
        }


        public static readonly SoundBank TestSounds = new SoundBank("TestSounds");

    }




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
        }


        public void ResolveEventReference() {
            if (!RuntimeManager.HasBankLoaded(_bank.GetName())) {
                RuntimeManager.LoadBank(_bank.GetName(), true);
            }
            
            RESULT res = RuntimeManager.StudioSystem.getEvent(_path, out EventDescription e);

            if (!e.isValid() || res != RESULT.OK)
                throw new FileNotFoundException("[SoundType] "+_path+" was not found in the sound file banks!");
            
            _event  = RuntimeManager.PathToEventReference(this._path);


            if (!_bank.Has(_event.Guid))
                throw new InvalidConstraintException("[SoundType] "+ _path +" is not part of bank "+_bank.GetName());
            
            _resolved = true;
        }


        public void PlayOneShot(float x, float y, float z = 0f) {
            this.PlayOneShot(new Vector3(x,y,z));
        }

        public void PlayOneShot(Vector3 position)
        {
            if (!_resolved)
                throw new InvalidConstraintException("[SoundType] resolve the event reference first!");
            
            if (!RuntimeManager.HasBankLoaded(_bank.GetName()))
                RuntimeManager.LoadBank(_bank.GetName(), true);
                
            RuntimeManager.PlayOneShot(_event, position);
        }
        

    }


    static class FModSound {
        public static readonly SoundType TestSound1 = new SoundType(SoundBank.TestSounds, "event:/Test/TestSound1");




    }








    /*
     Quick crash course for those who haven't used Fmod before:
     EventReference = Sound effect
     Bank = Collection of sounds

     To create a new sound:
     1. Use fMod studio.
     2. Open the project file for the sounds using fmod studio.
       [!!!] IF YOU LOSE THE PROJECT FILE YOU'RE TOAST. THERE IS NO WAY TO "DECOMPILE" BUILD BANKS. ALWAYS ENSURE YOU SAVE YOUR FMOD PROJECT,
       CAUSE IF YOU DON'T AND YOU LOSE IT, YOU'RE STARTING FROM SCRATCH. THIS IS ALSO WHY IT IS IMPORTANT THAT YOU SAVE IT SO THAT OTHERS CAN EDIT THE SOUNDS

     3. Place sounds into a bank.
     4. Build the banks and put them into the folder for sounds in the unity project.
     5. Refresh unity sound banks.
     6. Add a new sound type, play yer sound.

     */
    
    
    
}