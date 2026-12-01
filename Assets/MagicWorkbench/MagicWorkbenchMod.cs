using UnityEngine;
using CoreLib;
using CoreLib.Submodule.Entity;
using PugMod;

namespace MagicWorkbench
{
    public class MagicWorkbenchMod : IMod
    {
        public const string Name = "Magic Workbench";
        public const string Version = "1.0.4";
        private LoadedMod modInfo;

        public void EarlyInit()
        {
            modInfo = GetModInfo(this);
            if (modInfo == null)
            {
                Debug.Log($"[{Name}]: Failed to load {Name}: mod metadata not found!");
                return;
            }

            CoreLibMod.LoadSubmodule(typeof(EntityModule));

            API.Authoring.OnObjectTypeAdded += Modifiers.RecipeModifier.OnObjectTypeAdded;
            Debug.Log($"{Name} {Version} loaded.");
        }

        public void Init() { }

        public void Shutdown() => API.Authoring.OnObjectTypeAdded -= Modifiers.RecipeModifier.OnObjectTypeAdded;

        public void ModObjectLoaded(Object obj) { }
        public void Update() { }

        public static LoadedMod GetModInfo(IMod mod)
        {
            foreach (var loadedMod in API.ModLoader.LoadedMods)
            {
                if (loadedMod.Handlers.Contains(mod))
                    return loadedMod;
            }
            return null;
        }
    }
}