using UnityEngine;
using PugMod;

namespace FreeCraft
{
    public class FreeCraftMod : IMod
    {
        public const string Name = "Free Craft";
        public const string Version = "1.0.1";

        public void EarlyInit() => Debug.Log($"[{Name}] v{Version} loaded.");

        public void Init() => ApplyFreeCraftFlag();

        public void ModObjectLoaded(Object obj) { }

        public void Update()
        {
            if (Manager.main != null && Manager.ui != null && !Manager.ui.craftingMaterialsAreNotRequired)
            {
                Manager.ui.craftingMaterialsAreNotRequired = true;
            }
        }

        public void Shutdown()
        {
            if (Manager.main != null && Manager.ui != null)
            {
                Manager.ui.craftingMaterialsAreNotRequired = false;
            }
        }

        private static void ApplyFreeCraftFlag()
        {
            if (Manager.main == null || Manager.ui == null)
            {
                Debug.LogWarning($"[{Name}] Manager.ui not available yet.");
                return;
            }
            Manager.ui.craftingMaterialsAreNotRequired = true;
        }
    }
}