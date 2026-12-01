using System.Linq;
using UnityEngine;
using PugMod;
using MasterFishing.Definitions;
using MasterFishing.Helpers;
using MasterFishing.Menu;
using MasterFishing.SharedUI;

namespace MasterFishing
{
    public class MasterFishingMod : IMod
    {
        public const string Name = "Master Fishing";
        public const string InternalName = "MasterFishing";
        public const string Version = "1.1.4";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }

        public static GameObject UIInstance { get; private set; }
        public static Sprite CursorSprite { get; private set; }
        private static GameObject MenuPrefab { get; set; }

        public static bool ForceCloseRequested { get; set; }
        public static int OriginalEquippedSlot = -1;

        public void EarlyInit()
        {
            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null)
            {
                Debug.LogError($"[{Name}] ModInfo null.");
                return;
            }

            if (ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0)
            {
                Debug.LogError($"[{Name}] AssetBundle no found.");
                return;
            }

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null)
            {
                Debug.LogError($"[{Name}] AssetBundle null.");
                return;
            }

            CursorSprite = AssetBundle.LoadAsset<Sprite>($"Assets/{InternalName}/Art/cursor.png");
            MenuPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/Menu.prefab");

            Debug.Log($"[{Name}] {Version} loaded.");
        }

        public void Init()
        {
            FishingDatabase.InitializeData();
            ColorCycling.Initialize();
            Options.Instance.Init();
            API.Client.OnWorldCreated += OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed += OnWorldDestroyedHandler;
        }

        public void Shutdown()
        {
            var coordinator = ModUICoordinator.GetOrCreate();
            var listener = coordinator?.GetComponent<MasterFishingUIListener>();
            if (listener != null)
                Object.Destroy(listener);

            API.Client.OnWorldCreated -= OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed -= OnWorldDestroyedHandler;

            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }

            MenuPrefab = null;
            CursorSprite = null;

            if (AssetBundle != null)
            {
                AssetBundle.Unload(true);
                AssetBundle = null;
            }
        }

        public void ModObjectLoaded(Object obj) { }

        public void Update() => Options.Instance.Update();

        private void OnWorldCreatedHandler()
        {
            if (MenuPrefab == null)
            {
                Debug.LogError($"[{Name}] Error instance prefab.");
                return;
            }

            UIInstance = Object.Instantiate(MenuPrefab, API.Rendering.UICamera.transform);
            Object.DontDestroyOnLoad(UIInstance);

            var coordinator = ModUICoordinator.GetOrCreate();
            if (coordinator.GetComponent<MasterFishingUIListener>() == null)
                coordinator.AddComponent<MasterFishingUIListener>();
        }

        private void OnWorldDestroyedHandler()
        {
            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }
        }

        public static void RequestForceClose() => ForceCloseRequested = true;

        public static void ClearForceCloseRequest() => ForceCloseRequested = false;
    }
}