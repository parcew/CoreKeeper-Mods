using UnityEngine;
using CoreLib;
using CoreLib.Submodule.Entity;
using PugMod;

namespace DecoHall
{
    public class DecoHallMod : IMod
    {
        public const string Name = "Deco Hall";
        public const string Version = "1.0.2r1";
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
            Debug.Log($"[{Name}] v{Version} loaded.");
        }

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }

        public void Shutdown() => API.Authoring.OnObjectTypeAdded -= Modifiers.RecipeModifier.OnObjectTypeAdded;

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