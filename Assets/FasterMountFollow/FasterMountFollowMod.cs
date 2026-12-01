using UnityEngine;
using PugMod;

namespace FasterMountFollow
{
    public class MFasterMountFollowMod : IMod
    {
        public const string Name = "Faster Mount Follow";
        public const string Version = "1.0.0";

        public void EarlyInit() => Debug.Log($"[{Name}] v{Version} loaded.");

        public void Init() { }
        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
    }
}