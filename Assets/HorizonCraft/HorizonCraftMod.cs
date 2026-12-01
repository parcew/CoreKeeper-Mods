using UnityEngine;
using PugMod;

namespace HorizonCraft
{
    public class HorizonCraftMod : IMod
    {
        public const string Name = "Horizon Craft";
        public const string Version = "1.0.2";

        public void EarlyInit() => Debug.Log($"[{Name}] {Version} loaded.");

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
        public void Shutdown() { }
    }
}