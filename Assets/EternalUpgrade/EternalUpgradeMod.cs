using UnityEngine;
using PugMod;

namespace EternalUpgrade
{
    public class EternalUpgradeMod : IMod
    {
        public const string Name = "Eternal Upgrade";
        public const string Version = "1.0.5";
        public const int EternalLevel = 21;

        public void EarlyInit()
        {
            Manager.enableConsole = true;
            Debug.Log($"[{Name}] {Version} loaded.");
        }

        public void Init() { }
        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
    }
}