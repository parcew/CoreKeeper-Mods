using System.Linq;
using UnityEngine;
using PugMod;
using Pug.Sprite;
using MasterFilter.Authoring;
using MasterFilter.Patches;
using MasterFilter.Utilities;
using MasterFilter.UI;

namespace MasterFilter
{
    public class MasterFilterMod : IMod
    {
        public const string Name = "Master Filter";
        public const string InternalName = "MasterFilter";
        public const string Version = "1.0.1";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        private static GameObject UIPrefab { get; set; }
        public static GameObject UIInstance { get; private set; }
        public static SpriteAsset NegativeFilterCursor { get; private set; }

        public void EarlyInit()
        {
            API.Authoring.OnObjectTypeAdded += MultiFilterAuthoringInitializer.Initialize;

            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null || ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0) return;

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null) return;

            UIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/MasterFilterUI.prefab");
            if (UIPrefab == null)
                Debug.LogError($"[{Name}] Failed to load MasterFilterUI.prefab");

            NegativeFilterCursor = AssetBundle.LoadAllAssets<SpriteAsset>()
                .FirstOrDefault(s => s.name == "filterPicker_iconN");
            if (NegativeFilterCursor == null)
                Debug.LogError($"[{Name}] Failed to load filterPicker_iconN");

            Debug.Log($"[{Name}] {Version} loaded.");
        }

        public void Init()
        {
            API.Client.OnWorldCreated += OnWorldCreated;
            API.Client.OnWorldDestroyed += OnWorldDestroyed;
        }

        public void Shutdown()
        {
            API.Authoring.OnObjectTypeAdded -= MultiFilterAuthoringInitializer.Initialize;
            API.Client.OnWorldCreated -= OnWorldCreated;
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

            MasterFilterUI.ClearCaches();
            FilterVisualsRegistry.Clear();
            ReflectionExtensions.ClearCache();
        }

        public void ModObjectLoaded(Object obj) { }
        public void Update() { }

        private void OnWorldCreated()
        {
            if (UIPrefab == null || UIInstance != null) return;

            Transform parent = Manager.ui != null ? Manager.ui.transform : API.Rendering.UICamera.transform;
            UIInstance = Object.Instantiate(UIPrefab, parent);
            Object.DontDestroyOnLoad(UIInstance);
            UIInstance.SetActive(false);
        }

        private void OnWorldDestroyed()
        {
            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }

            MasterFilterUI.ClearCaches();
            FilterVisualsRegistry.Clear();
            ReflectionExtensions.ClearCache();
        }
    }
}