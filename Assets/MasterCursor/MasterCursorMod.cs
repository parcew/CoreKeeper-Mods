using UnityEngine;
using PugMod;

namespace MasterCursor
{
    public class MasterCursorMod : IMod
    {
        public const string Name = "Master Cursor";
        public const string Version = "1.0.2";

        public void EarlyInit() => Debug.Log($"[{Name}] v{Version} loaded.");

        public void Init() { }
        public void Shutdown() { }
        public void Update() { }
        public void ModObjectLoaded(Object obj) { }
    }
}