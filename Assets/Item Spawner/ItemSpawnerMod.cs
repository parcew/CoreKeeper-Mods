using System.Linq;
using UnityEngine;
using PugMod;

namespace ItemSpawner
{
    public class ItemSpawnerMod : IMod
    {
        public const string Name = "Item Spawner";
        public const string Version = "1.0.6";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }

        public void EarlyInit() => Debug.Log($"[{Name}] {Version} loaded.");

        public void Init() 
        {
            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null || ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0)
            {
                Debug.LogError($"[{Name}] Could not get the AssetBundle.");
                return;
            }

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null)
            {
                Debug.LogError($"[{Name}] AssetBundle null.");
                return;
            }

            Sprite icon = AssetBundle.LoadAsset<Sprite>($"Assets/{Name}/Art/FallingRock_down.png");
            Sprite smallIcon = AssetBundle.LoadAsset<Sprite>($"Assets/{Name}/Art/FallingRock_small.png");

            ObjectInfo info = PugDatabase.GetObjectInfo(ObjectID.FallingRockDestructible, 0);
            if (info != null)
            {
                if (icon != null) info.icon = icon;
                if (smallIcon != null) info.smallIcon = smallIcon;
            }
            else
            {
                Debug.LogWarning($"[{Name}] FallingRockDestructible ObjectInfo not found. Icon assignment skipped.");
            }
        }

        public void Shutdown()
        {
            if (AssetBundle != null)
            {
                AssetBundle.Unload(true);
                AssetBundle = null;
            }
        }

        public void ModObjectLoaded(Object obj) { }

        public void Update()
        {
            if (IsDedicatedServer) return;
            if (Manager.ui == null || Manager.ui.currentSelectedUIElement == null) return;

            ObjectData objectData = GetSelectedObjectData();
            if (objectData.objectID == ObjectID.None) return;

            if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
            {
                GUIUtility.systemCopyBuffer = objectData.objectID.ToString();
            }
            else if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadEquals))
            {
                GUIUtility.systemCopyBuffer = ((int)objectData.objectID).ToString();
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

        public static bool IsDedicatedServer => Application.isBatchMode;

        public static bool IsRealCreativeWorld
        {
            get
            {
                var world = Manager.ecs?.ClientWorld ?? Manager.ecs?.ServerWorld;
                if (world == null) return false;
                var worldInfoSystem = world.GetExistingSystemManaged<WorldInfoSystem>();
                if (worldInfoSystem == null) return false;
                return (worldInfoSystem.WorldInfo.worldModeMask & WorldMode.Creative) == WorldMode.Creative;
            }
        }
    }

    public static class SpawnBypass
    {
        public static bool Active = false;
    }
}