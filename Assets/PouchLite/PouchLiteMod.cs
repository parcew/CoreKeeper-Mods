using System.Collections;
using System.Linq;
using UnityEngine;
using PugMod;
using Pug.UnityExtensions;
using PouchLite.Authoring;
using PouchLite.Utilities;

namespace PouchLite
{
    public class PouchLiteMod : IMod
    {
        public const string Name = "Pouch Lite";
        public const string InternalName = "PouchLite";
        public const string Version = "1.0.0";

        internal static LoadedMod ModInfo { get; private set; }
        internal static AssetBundle AssetBundle { get; private set; }
        private static GameObject UIPrefab { get; set; }
        public static GameObject UIInstance { get; private set; }
        public static bool ShouldPouchLiteRun { get; private set; } = true;

        private static readonly string[] DetectPatterns =
        {
            "8f7334e221e34bb889f3d8dc038c577e",
            "4b38494502524a3c9cb2cd266acad830",
            "pouch expansion",
            "extendpouches"
        };

        public void EarlyInit()
        {
            ModInfo = API.ModLoader.LoadedMods.FirstOrDefault(m =>
                m != null && m.Handlers != null && m.Handlers.Contains(this));

            if (ModInfo == null)
            {
                ShouldPouchLiteRun = false;
                Debug.LogError($"[{Name}] Could not find own LoadedMod entry. Disabling.");
                return;
            }

            ShouldPouchLiteRun = !DetectPouchMod();

            if (!ShouldPouchLiteRun)
            {
                TryUnloadOwnPatches(ModInfo.ModId);
                Debug.Log($"[{Name}] Pouch mod detected. Disabling.");
                return;
            }

            API.Authoring.OnObjectTypeAdded += PlayerPrefabModifier.OnObjectTypeAdded;

            if (ModInfo.AssetBundles == null || ModInfo.AssetBundles.Count == 0) return;

            AssetBundle = ModInfo.AssetBundles[0];
            if (AssetBundle == null) return;

            UIPrefab = AssetBundle.LoadAsset<GameObject>($"Assets/{InternalName}/UI/PouchLiteUI.prefab");
            if (UIPrefab == null)
                Debug.LogError($"[{Name}] Failed to load PouchLiteUI.prefab");

            Debug.Log($"[{Name}] {Version} loaded.");
        }

        public void Init()
        {
            if (!ShouldPouchLiteRun) return;

            API.Client.OnWorldCreated += OnWorldCreated;
            API.Client.OnWorldDestroyed += OnWorldDestroyed;
        }

        public void Shutdown()
        {
            if (!ShouldPouchLiteRun) return;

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

        private static void TryUnloadOwnPatches(long modId)
        {
            try
            {
                API.ModLoader.UnloadHarmonyPatches(modId);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[{Name}] Failed to unload Harmony patches: {e.Message}");
            }
        }

        private static bool DetectPouchMod()
        {
            if (API.ModLoader == null) return false;

            foreach (LoadedMod mod in API.ModLoader.LoadedMods)
            {
                if (mod == null) continue;

                string text = (mod.Metadata.name + " " + mod.Metadata.guid).ToLowerInvariant();

                for (int i = 0; i < DetectPatterns.Length; i++)
                    if (text.Contains(DetectPatterns[i])) return true;
            }

            return false;
        }

        private void OnWorldCreated()
        {
            if (!ShouldPouchLiteRun) return;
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
                Debug.LogWarning($"[{Name}] PouchSlots not found.");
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
            if (!ShouldPouchLiteRun) return;

            if (UIInstance != null)
            {
                Object.Destroy(UIInstance);
                UIInstance = null;
            }
        }
    }
}