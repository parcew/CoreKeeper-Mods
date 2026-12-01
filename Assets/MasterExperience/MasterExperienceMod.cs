using Rewired;
using System.Linq;
using UnityEngine;
using CoreLib;
using CoreLib.Submodule.Command;
using CoreLib.Submodule.ControlMapping;
using PugMod;
using MasterExp.Config;
using MasterExp.SharedUI;

namespace MasterExp
{
    public class MasterExpMod : IMod
    {
        public const string Name = "Master Experience";
        public const string InternalName = "MasterExperience";
        public const string Version = "1.0.2r1";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        public static GameObject UIInstance { get; private set; }
        public static Sprite CursorSprite { get; private set; }
        private static GameObject UIPrefab { get; set; }

        public static bool IsDedicatedServer => Application.isBatchMode;
        public static bool IsHost => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld != null;
        public static bool IsClientInGame => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld == null;
        public static bool IsClientOnDedicatedServer => Manager.networking != null && Manager.networking.currentSessionIsDedicatedServer;
        public static bool IsInTitle => !IsHost && !IsClientInGame && !IsDedicatedServer;
        public static bool CanModifyOptions => IsHost || IsInTitle;

        public void EarlyInit()
        {
            ModInfo = GetModInfo(this);
            if (ModInfo == null)
            {
                Debug.Log($"[{Name}] Failed to load {Name}: mod metadata not found!");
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

            CoreLibMod.LoadSubmodule(typeof(CommandModule));
            CommandModule.AddCommands(ModInfo.ModId, Name);
            CoreLibMod.LoadSubmodule(typeof(ControlMappingModule));
            int categoryId = ControlMappingModule.AddNewCategory("MasterExperience");
            ControlMappingModule.AddKeyboardBind("CloseModMasterExp", KeyboardKeyCode.Escape, categoryId: categoryId);
            ControlMappingModule.AddKeyboardBind("OpenModMasterExp", KeyboardKeyCode.O, ModifierKey.Shift, categoryId: categoryId);

            UIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/MasterExp.prefab");

            if (UIPrefab == null)
                Debug.LogError($"[{Name}] Could not load UI Prefab");

            CursorSprite = AssetBundle.LoadAsset<Sprite>($"Assets/{InternalName}/Art/cursor.png");
            if (CursorSprite == null)
                Debug.LogError($"[{Name}] Could not load cursor sprite");

            Debug.Log($"[{Name}] v{Version} loaded.");
        }

        public void Init()
        {
            MasterExpConfig.Initialize();
            API.Client.OnWorldCreated += OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed += OnWorldDestroyedHandler;
        }

        public void Shutdown()
        {
            var coordinator = ModUICoordinator.GetOrCreate();
            var listener = coordinator?.GetComponent<MasterExpUIListener>();
            if (listener != null)
                Object.Destroy(listener);

            API.Client.OnWorldCreated -= OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed -= OnWorldDestroyedHandler;

            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }

            if (MasterExpConfig.IsInitialized)
                MasterExpConfig.Save();

            if (AssetBundle != null)
            {
                AssetBundle.Unload(true);
                AssetBundle = null;
            }
        }

        public void ModObjectLoaded(Object obj) { }

        public void Update()
        {
            if (MasterExpConfig.IsInitialized)
                MasterExpConfig.Update();

            if (UIInstance == null || !CanModifyOptions) return;

            Player player = ReInput.players.GetPlayer(0);

            if (player.GetButtonDown("OpenModMasterExp") && !UIInstance.activeSelf)
            {
                UIInstance.SetActive(true);
                MasterExpSounds.PlayOpen();
                ModUICoordinator.NotifyUIOpened(InternalName);
            }
            else if (UIInstance.activeSelf)
            {
                if (player.GetButtonDown("CloseModMasterExp") || Input.GetKeyDown(KeyCode.Escape))
                {
                    UIInstance.SetActive(false);
                    MasterExpSounds.PlayClose();
                }
            }
        }

        private void OnWorldCreatedHandler()
        {
            Debug.Log($"[{Name}] OnWorldCreatedHandler called. UIPrefab null={UIPrefab == null}, UICamera null={API.Rendering.UICamera == null}");

            if (UIPrefab == null)
            {
                Debug.LogError($"[{Name}] UI Prefab not loaded.");
                return;
            }

            UIInstance = Object.Instantiate(UIPrefab, API.Rendering.UICamera.transform);
            Object.DontDestroyOnLoad(UIInstance);
            UIInstance.SetActive(false);

            var coordinator = ModUICoordinator.GetOrCreate();
            if (coordinator.GetComponent<MasterExpUIListener>() == null)
                coordinator.AddComponent<MasterExpUIListener>();
        }

        private void OnWorldDestroyedHandler()
        {
            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }
        }

        public static LoadedMod GetModInfo(IMod mod)
        {
            return API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(mod));
        }
    }
}