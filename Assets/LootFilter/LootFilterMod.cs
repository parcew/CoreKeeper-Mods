using System.Linq;
using UnityEngine;
using Rewired;
using CoreLib;
using CoreLib.Submodule.Command;
using CoreLib.Submodule.ControlMapping;
using PugMod;
using LootFilter.Config;
using LootFilter.Sounds;
using LootFilter.Helpers;
using LootFilter.UI;
using LootFilter.SharedUI;

namespace LootFilter
{
    public class LootFilterMod : IMod
    {
        public const string Name = "Loot Filter";
        public const string InternalName = "LootFilter";
        public const string Version = "1.0.1";
        private static bool DebugMode = false;

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        internal static Sprite CursorSprite { get; private set; }
        private static GameObject _uiPrefab;
        private static GameObject _notificationPrefab;
        public static GameObject UIInstance { get; private set; }
        public static GameObject NotificationInstance { get; private set; }
        public static LootFilterNotification Notification { get; private set; }

        public void EarlyInit()
        {
            ModInfo = GetModInfo(this);
            if (ModInfo == null) return;
            if (ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0) return;
            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null) return;

            _uiPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/LootFilterUI.prefab");
            _notificationPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/LootFilterNotification.prefab");
            CursorSprite = AssetBundle.LoadAsset<Sprite>($"Assets/{InternalName}/Art/cursor.png");

            CoreLibMod.LoadSubmodule(typeof(CommandModule));
            CommandModule.AddCommands(ModInfo.ModId, Name);
            CoreLibMod.LoadSubmodule(typeof(ControlMappingModule));
            int categoryId = ControlMappingModule.AddNewCategory("LootFilter");
            ControlMappingModule.AddKeyboardBind("CloseModLootFilter", KeyboardKeyCode.C, ModifierKey.Shift, categoryId: categoryId);
            ControlMappingModule.AddKeyboardBind("OpenModLootFilter", KeyboardKeyCode.F, ModifierKey.Shift, categoryId: categoryId);
        }

        public void Init()
        {
            FilterListConfig.Initialize();
            if (DebugMode) PrintAllCategories();

            API.Client.OnWorldCreated += OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed += OnWorldDestroyedHandler;

            if (Manager.ecs?.ClientWorld != null && Manager.ecs.ClientWorld.IsCreated)
                OnWorldCreatedHandler();
        }

        public void Shutdown()
        {
            API.Client.OnWorldCreated -= OnWorldCreatedHandler;
            API.Client.OnWorldDestroyed -= OnWorldDestroyedHandler;
            FilterListConfig.Save();

            if (UIInstance != null) { Object.Destroy(UIInstance); UIInstance = null; }
            if (NotificationInstance != null) { Object.Destroy(NotificationInstance); NotificationInstance = null; Notification = null; }
            if (AssetBundle != null) { AssetBundle.Unload(true); AssetBundle = null; }
        }

        public void Update()
        {
            if (UIInstance == null) return;

            Player player = ReInput.players.GetPlayer(0);

            if (player.GetButtonDown("OpenModLootFilter") && !UIInstance.activeSelf)
            {
                UIInstance.SetActive(true);
                LootFilterSounds.PlayOpen();
                ModUICoordinator.NotifyUIOpened(InternalName);
            }
            else if (UIInstance.activeSelf &&
                     (player.GetButtonDown("CloseModLootFilter") || Input.GetKeyDown(KeyCode.Escape)))
            {
                UIInstance.SetActive(false);
                LootFilterSounds.PlayClose();
            }

            HandleMiddleClickToggle();
            FilterListConfig.Update();
        }

        public void ModObjectLoaded(Object obj) { }

        private void HandleMiddleClickToggle()
        {
            if (!Input.GetMouseButtonDown(2)) return;
            if (Manager.ui == null || Manager.ui.currentSelectedUIElement == null) return;

            ObjectData objectData = GetSelectedObjectData();
            if (objectData.objectID == ObjectID.None) return;

            int id = (int)objectData.objectID;
            int variation = objectData.variation;
            string itemName = LootFilterTextHelper.GetLocalizedItemName(objectData.objectID);
            Sprite itemSprite = LootFilterUIHelper.GetItemSprite(objectData.objectID, objectData.variation);

            if (FilterListConfig.IsBlocked(id, variation))
            {
                FilterListConfig.RemoveBlockedID(id, variation);
                LootFilterSounds.PlaySuccess(Vector3.zero);
                Notification?.ShowBlockToggle(itemName, false, itemSprite);
            }
            else
            {
                FilterListConfig.AddBlockedID(id, variation);
                LootFilterSounds.PlaySuccess(Vector3.zero);
                Notification?.ShowBlockToggle(itemName, true, itemSprite);
            }
        }

        private ObjectData GetSelectedObjectData()
        {
            var element = Manager.ui.currentSelectedUIElement;
            if (element is InventorySlotUI invSlot)
            {
                ObjectDataCD cd = invSlot.GetObjectData();
                return new ObjectData { objectID = cd.objectID, variation = cd.variation };
            }
            if (element is CraftingSelectorSlot craftSlot && craftSlot.ObjectData.objectID != ObjectID.None)
                return craftSlot.ObjectData;
            return default;
        }

        private void OnWorldCreatedHandler()
        {
            if (_uiPrefab != null)
            {
                UIInstance = Object.Instantiate(_uiPrefab, API.Rendering.UICamera.transform);
                Object.DontDestroyOnLoad(UIInstance);
                UIInstance.SetActive(false);
            }
            if (_notificationPrefab != null)
            {
                NotificationInstance = Object.Instantiate(_notificationPrefab, API.Rendering.UICamera.transform);
                Object.DontDestroyOnLoad(NotificationInstance);
                Notification = NotificationInstance.GetComponent<LootFilterNotification>();
            }

            var coordinator = ModUICoordinator.GetOrCreate();
            if (coordinator.GetComponent<LootFilterUIListener>() == null)
                coordinator.AddComponent<LootFilterUIListener>();
        }

        private void OnWorldDestroyedHandler()
        {
            if (UIInstance != null) { Object.Destroy(UIInstance); UIInstance = null; }
            if (NotificationInstance != null) { Object.Destroy(NotificationInstance); NotificationInstance = null; Notification = null; }
        }

        private static void PrintAllCategories()
        {
            Debug.Log("[LootFilter DEBUG] === CATEGORIAS PADRE ===");
            foreach (var parent in ObjectIDCategoryCache.ParentCategories)
                Debug.Log($"  name='{parent.name}' | category='{parent.category}' | {parent.ObjectIds.Count} objetos");

            Debug.Log("[LootFilter DEBUG] === SUBCATEGORIAS ===");
            foreach (var sub in ObjectIDCategoryCache.SubCategories)
            {
                string parentName = sub.ParentCategory != null ? sub.ParentCategory.category : "null";
                Debug.Log($"  name='{sub.name}' | category='{sub.category}' | padre='{parentName}' | {sub.ObjectIds.Count} objetos");
            }
        }

        private static LoadedMod GetModInfo(IMod mod)
        {
            return API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(mod));
        }
    }
}