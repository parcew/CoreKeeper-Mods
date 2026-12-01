using System.Linq;
using Rewired;
using UnityEngine;
using CoreLib;
using CoreLib.Submodule.Command;
using CoreLib.Submodule.ControlMapping;
using PugMod;
using NeverDark.Config;
using NeverDark.Patches;

namespace NeverDark
{
    public class NeverDarkMod : IMod
    {
        public const string Name = "Never Dark";
        public const string Version = "1.0.1";
        public const string InternalName = "NeverDark";

        private LoadedMod modInfo;
        internal static AssetBundle AssetBundle { get; private set; }
        internal static Material AddWhiteMaterial { get; private set; }
        internal static RenderTexture AdditiveRT { get; set; }

        public void EarlyInit()
        {
            modInfo = GetModInfo(this);
            if (modInfo == null)
            {
                Debug.Log($"[{Name}]: Failed to load {Name}: mod metadata not found!");
                return;
            }

            AssetBundle = modInfo.AssetBundles[0];
            if (AssetBundle == null)
            {
                Debug.LogError($"[{Name}] Asset bundle is null.");
                return;
            }

            AddWhiteMaterial = AssetBundle.LoadAsset<Material>($"Assets/{InternalName}/Shaders/AddWhiteMaterial.mat");
            if (AddWhiteMaterial == null)
            {
                Debug.LogError($"[{Name}] Failed to load AddWhiteMaterial.mat");
                return;
            }

            CoreLibMod.LoadSubmodule(typeof(CommandModule));
            CommandModule.AddCommands(modInfo.ModId, Name);
            CoreLibMod.LoadSubmodule(typeof(ControlMappingModule));
            int categoryId = ControlMappingModule.AddNewCategory(InternalName);
            ControlMappingModule.AddKeyboardBind("ToggleNeverDark", KeyboardKeyCode.L, ModifierKey.Shift, categoryId: categoryId);

            NeverDarkConfig.Instance.Init();

            Debug.Log($"[{Name}] v{Version} loaded.");
        }

        public void Init()
        {
            AlwaysBrightPatch.Enabled = NeverDarkConfig.Instance.Enabled;
        }

        public void Update()
        {
            NeverDarkConfig.Instance.Update();

            if (ReInput.players == null || ReInput.players.playerCount == 0)
                return;

            Player player = ReInput.players.GetPlayer(0);
            if (player.GetButtonDown("ToggleNeverDark"))
            {
                ToggleEffect();
            }
        }

        public void Shutdown()
        {
            NeverDarkConfig.Instance.Save();

            Shader.SetGlobalTexture("_IndirectIrradiance", null);

            if (AdditiveRT != null)
            {
                AdditiveRT.Release();
                AdditiveRT = null;
            }

            if (AssetBundle != null)
            {
                AssetBundle.Unload(true);
                AssetBundle = null;
            }
        }

        public void ModObjectLoaded(Object obj) { }

        public static void ToggleEffect()
        {
            SetEffectEnabled(!NeverDarkConfig.Instance.Enabled);
        }

        public static void SetEffectEnabled(bool enabled)
        {
            NeverDarkConfig.Instance.Enabled = enabled;
            AlwaysBrightPatch.Enabled = enabled;

            if (!enabled)
                Shader.SetGlobalTexture("_IndirectIrradiance", null);
        }

        public static LoadedMod GetModInfo(IMod mod)
        {
            return API.ModLoader.LoadedMods.FirstOrDefault(modInfo => modInfo.Handlers.Contains(mod));
        }
    }
}