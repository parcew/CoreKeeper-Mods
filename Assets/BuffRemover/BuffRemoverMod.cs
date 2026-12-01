using UnityEngine;
using PugMod;

namespace BuffRemover
{
    public class BuffRemoverMod : IMod
    {
        public const string Name = "Buff Remover";
        public const string Version = "1.0.0r1";
        public static float BlockInteractionUntil;

        public void EarlyInit() => Debug.Log($"[{Name}] {Version} loaded.");

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
        public void Shutdown() { }
    }
}