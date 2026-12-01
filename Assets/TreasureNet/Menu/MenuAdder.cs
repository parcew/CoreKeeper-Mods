using System;
using System.Collections.Generic;
using HarmonyLib;
using PugMod;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TreasureNet.Menu
{
    public static class MenuAdder
    {
        public static event Action OnInit;

        private static readonly Dictionary<RadicalMenu.MenuType, RadicalMenu> MenusByType = new();
        public static GameObject HostMessageInstance;
        public static RadicalMenu ModMenuInstance { get; private set; }
        public static GameObject EntryGameObject;

        public static RadicalMenu AddMenu(RadicalOptionsMenu parentMenu, int id, string term, int siblingOffset = 0)
        {
            var menuType = (RadicalMenu.MenuType)id;
            if (MenusByType.TryGetValue(menuType, out var existing))
            {
                Object.Destroy(existing.gameObject);
                MenusByType.Remove(menuType);
            }

            if (HostMessageInstance != null)
            {
                Object.Destroy(HostMessageInstance);
                HostMessageInstance = null;
            }

            if (EntryGameObject != null)
            {
                Object.Destroy(EntryGameObject);
                EntryGameObject = null;
            }

            var modMenu = Object.Instantiate(Manager.menu.uiOptionsMenuPrefab, API.Rendering.UICamera.transform)
                .GetComponent<RadicalOptionsMenu>();

            modMenu.gameObject.SetActive(false);
            modMenu.transform.Find("Title/Title bigtext").GetComponent<PugText>().Render(term);
            modMenu.transform.Find("Title/Title bigtext shadow").GetComponent<PugText>().Render(term);

            var scroll = modMenu.transform.Find("Options/Scroll");
            modMenu.menuOptions.Clear();
            for (int i = 0; i < scroll.childCount; i++)
                Object.Destroy(scroll.GetChild(i).gameObject);

            var prefabAsset = TreasureNetMod.AssetBundle.LoadAsset<GameObject>("Assets/TreasureNet/Prefabs/MenuOptions.prefab");
            if (prefabAsset != null)
            {
                var prefabRoot = Object.Instantiate(prefabAsset);
                prefabRoot.SetActive(false);

                try
                {
                    var hostTemplate = prefabRoot.transform.Find("HostMsg");
                    if (hostTemplate != null)
                    {
                        var hostInstance = Object.Instantiate(hostTemplate.gameObject, scroll, false);
                        hostInstance.name = "HostMsg";

                        var rogueOption = hostInstance.GetComponent<RadicalMenuOption>();
                        if (rogueOption != null)
                            Object.Destroy(rogueOption);

                        var txt = hostInstance.GetComponentInChildren<PugText>();
                        if (txt != null)
                        {
                            txt.Render("TreasureNet/HostMsg");
                        }

                        HostMessageInstance = hostInstance;
                        HostMessageInstance.SetActive(false);
                    }
                }
                finally
                {
                    if (prefabRoot != null)
                        Object.Destroy(prefabRoot);
                }
            }

            var parentScroll = parentMenu.transform.Find("Options/Scroll");
            var template = Manager.menu.optionsMenu.transform
                .Find("Options/Scroll")
                .Find("Go to UI settings")
                .GetComponent<RadicalMenuOption>();

            var entry = Object.Instantiate(template.gameObject, parentScroll)
                .GetComponent<RadicalOptionsMenuOption_PushMenu>();

            if (siblingOffset != 0)
                entry.transform.SetSiblingIndex(template.transform.GetSiblingIndex() + siblingOffset);

            entry.labelText.Render(term);
            entry.menuToPush = menuType;
            entry.SetParentMenu(parentMenu);

            entry.gameObject.SetActive(true);
            EntryGameObject = entry.gameObject;

            MenusByType[menuType] = modMenu;
            ModMenuInstance = modMenu;

            return modMenu;
        }

        public static void AddOptionFromPath(this RadicalMenu menu, AssetBundle assetBundle, string prefabPath)
        {
            var scroll = menu.transform.Find("Options/Scroll");
            if (scroll == null) return;

            var prefabRoot = Object.Instantiate(assetBundle.LoadAsset<GameObject>(prefabPath));
            prefabRoot.SetActive(false);

            try
            {
                var options = prefabRoot.GetComponentsInChildren<RadicalMenuOption>(true);

                foreach (var prefabMenuOption in options)
                {
                    if (prefabMenuOption.name == "HostMsg") continue;

                    var instance = Object.Instantiate(prefabMenuOption.gameObject, scroll, false);
                    instance.SetActive(true);

                    var menuOption = instance.GetComponent<RadicalMenuOption>();
                    menuOption.SetParentMenu(menu);
                    menu.menuOptions.Add(menuOption);
                }
            }
            finally
            {
                if (prefabRoot != null)
                    Object.Destroy(prefabRoot);
            }

            if (HostMessageInstance != null)
            {
                if (HostMessageInstance.transform.parent != scroll)
                    HostMessageInstance.transform.SetParent(scroll, false);

                HostMessageInstance.transform.SetAsLastSibling();
            }
        }

        [HarmonyPatch]
        public static class Patches
        {
            [HarmonyPatch(typeof(MenuManager), "Init")]
            [HarmonyPostfix]
            public static void MenuManager_Init(MenuManager __instance)
            {
                OnInit?.Invoke();
            }

            [HarmonyPatch(typeof(RadicalMenu), "TypeToMenu")]
            [HarmonyPrefix]
            public static bool RadicalMenu_TypeToMenu(RadicalMenu.MenuType type, ref RadicalMenu __result)
            {
                if (!MenusByType.TryGetValue(type, out var menu))
                    return true;

                __result = menu;
                return false;
            }
        }
    }
}