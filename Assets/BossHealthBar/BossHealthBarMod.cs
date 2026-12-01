using System.Linq;
using UnityEngine;
using PugMod;
using BossHealthBar.Helpers;
using BossHealthBar.Patches;
using BossHealthBar.UI;

namespace BossHealthBar
{
    public class BossHealthBarMod : IMod
    {
        public const string Name = "Boss Health Bar";
        public const string InternalName = "BossHealthBar";
        public const string Version = "1.0.3";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        internal static GameObject UIPrefab { get; private set; }
        internal static GameObject ArmorUIPrefab { get; private set; }

        public static GameObject UIInstance { get; private set; }
        public static BossHealthBarController UIController { get; private set; }

        public static GameObject ArmorUIInstance { get; private set; }
        public static BossArmorBarController ArmorUIController { get; private set; }

        public void EarlyInit()
        {
            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null) return;

            if (ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0) return;

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null) return;

            UIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/BossHealthBarUI.prefab");
            ArmorUIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/BossArmorBarUI.prefab");
        }

        public void Init()
        {
            API.Client.OnWorldCreated += OnWorldCreated;
            API.Client.OnWorldDestroyed += OnWorldDestroyed;
            API.Client.OnObjectSpawnedOnClient += BossHealthBarOwnerMap.RegisterSpawned;
            API.Client.OnObjectDespawnedOnClient += BossHealthBarOwnerMap.UnregisterDespawned;
        }

        public void Shutdown()
        {
            API.Client.OnWorldCreated -= OnWorldCreated;
            API.Client.OnWorldDestroyed -= OnWorldDestroyed;
            API.Client.OnObjectSpawnedOnClient -= BossHealthBarOwnerMap.RegisterSpawned;
            API.Client.OnObjectDespawnedOnClient -= BossHealthBarOwnerMap.UnregisterDespawned;

            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
                UIController = null;
            }

            if (ArmorUIInstance != null)
            {
                Object.Destroy(ArmorUIInstance);
                ArmorUIInstance = null;
                ArmorUIController = null;
            }

            if (AssetBundle != null)
            {
                AssetBundle.Unload(false);
                AssetBundle = null;
            }
        }

        public void Update()
        {
            BossHealthBarHelper.Update();
            BossArmorBarHelper.Update();
        }

        public void ModObjectLoaded(Object obj) { }

        private void OnWorldCreated()
        {
            if (UIPrefab != null && UIInstance == null)
            {
                UIInstance = Object.Instantiate(UIPrefab, API.Rendering.UICamera.transform);
                UIInstance.transform.localPosition = new Vector3(0f, 0f, 5f);

                UIController = UIInstance.GetComponent<BossHealthBarController>();
                if (UIController != null)
                    UIInstance.SetActive(false);
            }

            if (ArmorUIPrefab != null && ArmorUIInstance == null)
            {
                ArmorUIInstance = Object.Instantiate(ArmorUIPrefab, API.Rendering.UICamera.transform);
                ArmorUIController = ArmorUIInstance.GetComponent<BossArmorBarController>();
                ArmorUIInstance.SetActive(false);
            }

            BossHealthBarHelper.Reset();
            BossArmorBarHelper.Reset();
        }

        private void OnWorldDestroyed()
        {
            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
                UIController = null;
            }

            if (ArmorUIInstance != null)
            {
                Object.Destroy(ArmorUIInstance);
                ArmorUIInstance = null;
                ArmorUIController = null;
            }

            BossHealthBarHelper.Reset();
            BossArmorBarHelper.Reset();
        }
    }
}