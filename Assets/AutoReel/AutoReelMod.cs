using UnityEngine;
using PugMod;

namespace AutoReel
{
    public class AutoReelMod : IMod
    {
        public const string Name = "Auto Reel";
        public const string Version = "1.0.0";

        public void EarlyInit() => Debug.Log($"[{Name}] {Version} loaded.");

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
        public void Shutdown() { }
    }
}