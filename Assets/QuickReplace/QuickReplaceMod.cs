using System.Linq;
using UnityEngine;
using Rewired;
using CoreLib;
using CoreLib.Submodule.ControlMapping;
using PugMod;
using QuickReplace.UI;

namespace QuickReplace
{
    public class QuickReplaceMod : IMod
    {
        public const string Name = "Quick Replace";
        public const string InternalName = "QuickReplace";
        public const string Version = "1.0.3";
        public static int Mode = 0;

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        private static GameObject _notificationPrefab;
        public static GameObject NotificationInstance { get; private set; }
        public static QuickReplaceUI NotificationUI { get; private set; }

        public void EarlyInit()
        {
            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo?.AssetBundles == null || ModInfo.AssetBundles.Count == 0) return;
            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null) return;

            CoreLibMod.LoadSubmodule(typeof(ControlMappingModule));
            int categoryId = ControlMappingModule.AddNewCategory("QuickReplace");
            ControlMappingModule.AddKeyboardBind("ModeQuickReplace", KeyboardKeyCode.X, categoryId: categoryId);

            _notificationPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/QuickReplaceUI.prefab");

            if (_notificationPrefab == null)
                Debug.LogError($"[{Name}] Could not load UI Prefab");
        }

        public void Init()
        {
            API.Client.OnWorldCreated += OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed += OnWorldDestroyedHandler;
        }

        public void Update()
        {
            Player player = ReInput.players.GetPlayer(0);
            if (player != null && player.GetButtonDown("ModeQuickReplace"))
            {
                Mode = (Mode + 1) % 3;
                ShowCurrentMode();
            }
        }

        public void Shutdown()
        {
            API.Client.OnWorldCreated -= OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed -= OnWorldDestroyedHandler;

            if (NotificationInstance != null)
            {
                Object.Destroy(NotificationInstance);
                NotificationInstance = null;
                NotificationUI = null;
            }

            if (AssetBundle != null)
            {
                AssetBundle.Unload(true);
                AssetBundle = null;
            }
        }

        public void ModObjectLoaded(Object obj) { }

        private void OnWorldCreatedHandler()
        {
            if (_notificationPrefab == null) return;

            NotificationInstance = Object.Instantiate(_notificationPrefab, API.Rendering.UICamera.transform);
            Object.DontDestroyOnLoad(NotificationInstance);
            NotificationUI = NotificationInstance.GetComponent<QuickReplaceUI>();
        }

        private void OnWorldDestroyedHandler()
        {
            if (NotificationInstance != null)
            {
                Object.Destroy(NotificationInstance);
                NotificationInstance = null;
                NotificationUI = null;
            }
        }

        private void ShowCurrentMode()
        {
            if (NotificationUI == null) return;

            string modeName = Mode switch
            {
                0 => API.Localization.GetLocalizedTerm("QuickReplace/ModeNormal"),
                1 => API.Localization.GetLocalizedTerm("QuickReplace/ModeReplace"),
                2 => API.Localization.GetLocalizedTerm("QuickReplace/ModeAdd"),
                _ => "?"
            };

            string iconClass = Mode switch
            {
                0 => "normal",
                1 => "replace",
                2 => "add",
                _ => ""
            };

            NotificationUI.ShowMode(modeName, iconClass);
        }
    }
}