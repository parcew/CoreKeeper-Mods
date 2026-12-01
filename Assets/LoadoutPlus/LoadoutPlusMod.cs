using UnityEngine;
using PugMod;
using LoadoutPlus.Utilities;

namespace LoadoutPlus
{
    public class LoadoutPlusMod : IMod
    {
        public const string Name = "Loadout Plus";
        public const string Version = "1.0.3r1";

        public void EarlyInit() 
        { 
            API.Authoring.OnObjectTypeAdded += LoadoutSlotsInitializer.Initialize;
            Debug.Log($"[{Name}] v{Version} loaded.");
        }

        public void Init() { }

        public void Shutdown() => API.Authoring.OnObjectTypeAdded -= LoadoutSlotsInitializer.Initialize;

        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
    }
}