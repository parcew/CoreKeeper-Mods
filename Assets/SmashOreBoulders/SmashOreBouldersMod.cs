using PugMod;
using UnityEngine;

namespace SmashOreBoulders
{
    public class SmashOreBouldersMod : IMod
    {
        public const string Name = "Smash Ore Boulders";
        public const string Version = "1.0.1r1";

        public void EarlyInit() => Debug.Log($"{Name} {Version} loaded.");

        public void Init() { }
        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
    }
}