using UnityEngine;
using PugMod;

namespace MountedActions
{
    public class MountedActionsMod : IMod
    {
        public const string Name = "Mounted Actions";
        public const string Version = "1.0.2";

        public void EarlyInit() => Debug.Log($"[{Name}] v{Version} loaded.");

        public void Init() { }
        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
    }
} 