using Rewired;
using UnityEngine;
using CoreLib;
using CoreLib.Submodule.ControlMapping;
using PugMod;

namespace QuickPotionMod
{
    public class QuickPotionMod : IMod
    {
        public const string Name = "Quick Potion";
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

            CoreLibMod.LoadSubmodule(typeof(ControlMappingModule));

            int categoryId = ControlMappingModule.AddNewCategory("QuickPotions");
            ControlMappingModule.AddKeyboardBind("QuickPotionHeal", KeyboardKeyCode.H, categoryId: categoryId);
            ControlMappingModule.AddKeyboardBind("QuickPotionMana", KeyboardKeyCode.J, categoryId: categoryId);
            ControlMappingModule.AddKeyboardBind("QuickPotionBuff", KeyboardKeyCode.K, categoryId: categoryId);
            ControlMappingModule.AddKeyboardBind("QuickPotionEat", KeyboardKeyCode.L, categoryId: categoryId);

            Debug.Log($"{Name} v{Version} loaded.");
        }

        public void Init() { }
        public void Shutdown() { }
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