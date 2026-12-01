using System.Collections;
using System.Linq;
using UnityEngine;
using PugMod;
using Pug.UnityExtensions;
using PouchExpansion.Authoring;
using PouchExpansion.Utilities;

namespace PouchExpansion
{
    public class PouchExpansionMod : IMod
    {
        public const string Name = "Pouch Expansion";
        public const string Version = "1.1.5";
        public const string InternalName = "PouchExpansion";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        private static GameObject UIPrefab { get; set; }
        public static GameObject UIInstance { get; private set; }

        public void EarlyInit()
        {
            API.Authoring.OnObjectTypeAdded += PlayerPrefabModifier.OnObjectTypeAdded;

            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            if (ModInfo == null || ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0) return;

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null) return;

            UIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{Name}/UI/PouchExpansionUI.prefab");
            if (UIPrefab == null)
                Debug.LogError($"[{Name}] Failed to load PouchExpansionUI.prefab");

            Debug.Log($"[{Name}] {Version} loaded.");
        }

        public void Init()
        {
            API.Client.OnWorldCreated += OnWorldCreated;
            API.Client.OnWorldDestroyed += OnWorldDestroyed;
        }

        public void Shutdown()
        {
            API.Authoring.OnObjectTypeAdded -= PlayerPrefabModifier.OnObjectTypeAdded;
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
        }

        public void ModObjectLoaded(Object obj) { }
        public void Update() { }

        private void OnWorldCreated()
        {
            if (UIPrefab == null || UIInstance != null) return;
            Manager.ui.StartCoroutine(ReplacePouchWindow());
        }

        private IEnumerator ReplacePouchWindow()
        {
            yield return null;

            PouchesWindow originalWindow = null;

            GameObject go = GameObject.Find("PouchSlots");
            if (go != null)
                originalWindow = go.GetComponent<PouchesWindow>();

            if (originalWindow == null)
            {
                var all = Resources.FindObjectsOfTypeAll<PouchesWindow>();
                if (all.Length > 0)
                    originalWindow = all[0];
            }

            if (originalWindow == null)
            {
                Debug.LogWarning("[PouchExpansion] PouchSlots not found.");
                yield break;
            }

            Transform parent = originalWindow.transform.parent;
            originalWindow.gameObject.SetActive(false);

            UIInstance = Object.Instantiate(UIPrefab, parent);
            UIInstance.SetActive(true);
            Object.DontDestroyOnLoad(UIInstance);

            if (Manager.main.player != null)
            {
                PouchHandlerManager.RefreshAllHandlers(Manager.main.player);
                PouchesWindowExpansion.InitializeContentContainers();
            }

            SetupNav();
        }

        private void SetupNav()
        {
            var pouchesWindow = UIInstance.GetComponent<PouchesWindow>();
            if (pouchesWindow == null || pouchesWindow.openButton == null) return;

            var ourButton = pouchesWindow.openButton;

            var bagSlot = FindBagSlot();
            if (bagSlot != null)
                NavHelper.Link(bagSlot, ourButton, Direction.Id.right);

            var stats = Manager.ui.characterWindow != null
                ? Manager.ui.characterWindow.statsButton
                : null;
            if (stats != null)
                NavHelper.Link(stats, ourButton, Direction.Id.back);

            var pet = Object.FindFirstObjectByType<PetTalentsWindow>(FindObjectsInactive.Include);
            if (pet != null && pet.openTalentWindowButton != null)
                NavHelper.Link(pet.openTalentWindowButton, ourButton, Direction.Id.forward);
        }

        private UIelement FindBagSlot()
        {
            var inv = Manager.ui.equipmentInventoryUI;
            if (inv == null || inv.itemSlots == null) return null;

            for (int i = 0; i < inv.itemSlots.Count; i++)
            {
                var slot = inv.itemSlots[i];
                if (slot != null
                    && slot.slotType == ItemSlotsUIType.BagSlot
                    && slot is UIelement ui)
                    return ui;
            }
            return null;
        }

        private void OnWorldDestroyed()
        {
            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }
        }
    }
}