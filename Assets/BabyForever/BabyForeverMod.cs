using UnityEngine;
using PugMod;

namespace BabyForever
{
    public class BabyForeverMod : IMod
    {
        public const string Name = "Baby Forever";
        public const string Version = "1.0.0";

        public void EarlyInit() => Debug.Log($"[{Name}] {Version} loaded.");

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
        public void Shutdown() { }
    }
}