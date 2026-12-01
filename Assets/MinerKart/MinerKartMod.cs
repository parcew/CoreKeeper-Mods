using UnityEngine;
using PugMod;

namespace MinerKart
{
    public class MinerKartMod : IMod
    {
        public const string Name = "Miner Kart";
        public const string Version = "1.0.1";

        public void EarlyInit() => Debug.Log($"[{Name}] v{Version} loaded.");

        public void Init() { }
        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
    }
}