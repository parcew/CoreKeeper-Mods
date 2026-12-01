using UnityEngine;
using PugMod;

namespace EternalOreBoulders
{
    public class EternalOreBouldersMod : IMod
	{
		public const string Name = "Eternal Ore Boulders";
		public const string Version = "1.0.2r1";

        public void EarlyInit() => Debug.Log($"{Name} {Version} loaded.");

        public void Init() { }
		public void Shutdown() { }
		public void ModObjectLoaded(Object obj) { }
		public void Update() { }
	}
}