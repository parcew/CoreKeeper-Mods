using System.Linq;
using PugMod;
using UnityEngine;

namespace MasterMount
{
    public class MasterMountMod : IMod
    {
        public const string Name = "Master Mount";
        public const string InternalName = "MasterMount";
        public const string Version = "1.0.0";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        internal static GameObject UIPrefab { get; private set; }
        internal static GameObject UIInstance { get; private set; }

        public void EarlyInit()
        {
            Debug.Log($"[{Name}] v{Version} loaded.");

            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null || ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0)
            {
                Debug.LogError($"[{Name}] No asset bundles found.");
                return;
            }

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null)
            {
                Debug.LogError($"[{Name}] AssetBundle is null.");
                return;
            }

            UIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/MasterMountUI.prefab");
            if (UIPrefab == null)
                Debug.LogError($"[{Name}] Failed to load MasterMountUI.prefab");
            else
                Debug.Log($"[{Name}] MasterMountUI.prefab loaded OK.");
        }

        public void Init() { }

        public void Shutdown()
        {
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

        public void Update() { }
        public void ModObjectLoaded(Object obj) { }

        internal static GameObject GetOrInstantiateUI(Transform parent)
        {
            if (UIPrefab == null) return null;

            if (UIInstance == null)
            {
                UIInstance = Object.Instantiate(UIPrefab, parent, false);
                UIInstance.name = "MasterMountUI";
            }
            else if (UIInstance.transform.parent != parent)
            {
                UIInstance.transform.SetParent(parent, false);
            }

            return UIInstance;
        }

        internal static void HideUI()
        {
            if (UIInstance != null) UIInstance.SetActive(false);
        }
    }
}