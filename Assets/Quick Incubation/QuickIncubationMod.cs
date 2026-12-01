using PugMod;
using UnityEngine;

namespace QuickIncubation
{
    public class QuickIncubationMod : IMod
    {
        public const string Name = "Quick Incubation";
        public const string Version = "1.0.1r1";
        public const float MaxIncubationTime = 60f;

        public void EarlyInit() => Debug.Log($"{Name} v{Version} loaded.");

        public void Init() { }
        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
    }
}