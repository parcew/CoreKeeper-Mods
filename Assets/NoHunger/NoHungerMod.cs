using UnityEngine;
using PugMod;

namespace NoHunger
{
    public class NoHungerMod : IMod
    {
        public const string Name = "No Hunger";
        public const string Version = "1.0.0";

        public void EarlyInit() => Debug.Log($"[{Name}] {Version} loaded.");

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
        public void Shutdown() { }
    }
}