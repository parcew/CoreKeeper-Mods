using System.Linq;
using UnityEngine;
using PugMod;
using MasterCooking.Config;
using MasterCooking.SharedUI;

namespace MasterCooking
{
    public class MasterCookingMod : IMod
    {
        public const string Name = "Master Cooking";
        public const string InternalName = "MasterCooking";
        public const string Version = "1.0.4";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        public static GameObject UIInstance { get; private set; }
        public static Sprite CursorSprite { get; private set; }
        private static GameObject CookbookPrefab { get; set; }
        public static Sprite ButtonSprite { get; private set; }
        public static bool IsDedicatedServer => Application.isBatchMode;
        public static bool IsHost => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld != null;
        public static bool IsClientInGame => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld == null;
        public static bool IsClientOnDedicatedServer => Manager.networking != null && Manager.networking.currentSessionIsDedicatedServer;
        public static bool IsInTitle => !IsHost && !IsClientInGame && !IsDedicatedServer;
        public static bool CanModifyOptions => IsHost || IsInTitle;

        public void EarlyInit()
        {
            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null)
            {
                Debug.LogError($"[{Name}] ModInfo null");
                return;
            }

            if (ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0)
            {
                Debug.LogError($"[{Name}] AssetBundle not found");
                return;
            }

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null)
            {
                Debug.LogError($"[{Name}] AssetBundle null");
                return;
            }

            CookbookPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/MasterCooking.prefab");
            if (CookbookPrefab == null)
                Debug.LogError($"[{Name}] Could not load prefab");

            CursorSprite = AssetBundle.LoadAsset<Sprite>($"Assets/{InternalName}/Art/cursor.png");
            if (CursorSprite == null)
                Debug.LogError($"[{Name}] Could not load cursor sprite");

            ButtonSprite = AssetBundle.LoadAsset<Sprite>($"Assets/{InternalName}/Art/mcbutton.png");
            if (ButtonSprite == null)
                Debug.LogError($"[{Name}] Could not load button sprite");

            Debug.Log($"[{Name}] v{Version} loaded.");
        }

        public void Init()
        {
            API.Client.OnWorldCreated += OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed += OnWorldDestroyedHandler;
        }

        public void Shutdown()
        {
            var coordinator = ModUICoordinator.GetOrCreate();
            var listener = coordinator?.GetComponent<MasterCookingUIListener>();
            if (listener != null)
                Object.Destroy(listener);

            API.Client.OnWorldCreated -= OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed -= OnWorldDestroyedHandler;

            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }

            CookbookPrefab = null;
            CursorSprite = null;
            ButtonSprite = null;

            if (AssetBundle != null)
            {
                AssetBundle.Unload(true);
                AssetBundle = null;
            }
        }

        public void ModObjectLoaded(Object obj) { }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && UIInstance != null && UIInstance.activeSelf)
            {
                UIInstance.SetActive(false);
                Sounds.PlayClose();
                return;
            }
        }

        private void OnWorldCreatedHandler()
        {
            if (CookbookPrefab == null)
            {
                Debug.LogError($"[{Name}] Prefab not loaded.");
                return;
            }

            UIInstance = Object.Instantiate(CookbookPrefab, API.Rendering.UICamera.transform);
            Object.DontDestroyOnLoad(UIInstance);
            UIInstance.SetActive(false);

            var coordinator = ModUICoordinator.GetOrCreate();
            if (coordinator.GetComponent<MasterCookingUIListener>() == null)
                coordinator.AddComponent<MasterCookingUIListener>();
        }

        private void OnWorldDestroyedHandler()
        {
            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }
        }
    }
}