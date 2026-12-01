using System.Linq;
using UnityEngine;
using PugMod;
using BetterMinimap.Config;

namespace BetterMinimap
{
    public class BetterMinimapMod : IMod
    {
        public const string Name = "Better Minimap";
        public const string InternalName = "BetterMinimap";
        public const string Version = "1.0.1";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        internal static GameObject UIPrefab { get; private set; }
        public static GameObject UIInstance { get; private set; }

        public void EarlyInit()
        {
            MinimapConfig.Initialize();

            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null || ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0)
            {
                Debug.LogError($"[{Name}] ModInfo or AssetBundles missing.");
                return;
            }

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null)
            {
                Debug.LogError($"[{Name}] AssetBundle is null.");
                return;
            }

            UIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/ControlBarBMM.prefab");
            if (UIPrefab == null)
                Debug.LogError($"[{Name}] Failed to load ControlBarBMM.prefab");

            Debug.Log($"[{Name}] {Version} loaded.");
        }

        public void Init() => API.Client.OnWorldDestroyed += OnWorldDestroyed;

        public void Shutdown()
        {
            MinimapConfig.Save();

            API.Client.OnWorldDestroyed -= OnWorldDestroyed;

            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }

            if (AssetBundle != null)
            {
                AssetBundle.Unload(true);
                AssetBundle = null;
            }
        }

        public void ModObjectLoaded(Object obj) { }

        public void Update() => MinimapConfig.Update();

        internal static void TrySpawnUI(MapUI mapUI)
        {
            if (UIInstance != null) return;
            if (UIPrefab == null) return;
            if (mapUI == null) return;
            if (mapUI.container == null) return;
            if (!mapUI.container.activeInHierarchy) return;

            UIInstance = Object.Instantiate(UIPrefab, mapUI.container.transform);
            UIInstance.SetActive(true);
        }

        internal static void SyncVisibility(MapUI mapUI)
        {
            if (UIInstance == null || mapUI == null || mapUI.miniMapBorder == null) return;

            bool shouldShow = mapUI.miniMapBorder.gameObject.activeInHierarchy;
            if (UIInstance.activeSelf != shouldShow)
                UIInstance.SetActive(shouldShow);
        }

        private void OnWorldDestroyed()
        {
            MinimapConfig.Save();

            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }
        }
    }
}