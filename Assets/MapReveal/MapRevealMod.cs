using UnityEngine;
using PugMod;

namespace MapReveal
{
    public class MapRevealMod : IMod
    {
        public const string Name = "Map Reveal";
        public const string Version = "1.0.1r1";

        public void EarlyInit() 
        { 
            Manager.enableConsole = true;
            Debug.Log($"[{Name}] v{Version} loaded.");
        }

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
        public void Shutdown() { }
    }
}