using HarmonyLib;
using UnityEngine;
using Pug.UnityExtensions;
using MasterMount.UI;
using MasterMount.Utilities;

namespace MasterMount.Patches
{
    [HarmonyPatch(typeof(MountUI), nameof(MountUI.ShowUI))]
    public static class MountUIShowPatch
    {
        static void Postfix(MountUI __instance)
        {
            if (__instance == null || __instance.root == null) return;

            GameObject ui = MasterMountMod.GetOrInstantiateUI(__instance.root.transform);
            if (ui == null) return;

            ui.SetActive(true);
            SetupNavigation(__instance, ui);
        }

        static void SetupNavigation(MountUI mountUI, GameObject ui)
        {
            var ourButton = ui.GetComponentInChildren<MountColorButton>(true);
            if (ourButton == null) return;

            var inputField = mountUI.inputField;

            if (inputField != null)
                NavHelper.Link(ourButton, inputField, Direction.Id.right);

            if (inputField != null)
                NavHelper.Link(inputField, ourButton, Direction.Id.left);
        }

        static void CleanupNavigation(MountUI mountUI, GameObject ui)
        {
            var ourButton = ui.GetComponentInChildren<MountColorButton>(true);
            if (ourButton == null) return;

            var inputField = mountUI.inputField;

            if (inputField != null)
                NavHelper.Unlink(ourButton, inputField, Direction.Id.right);

            if (inputField != null)
                NavHelper.Unlink(inputField, ourButton, Direction.Id.left);
        }

        internal static void OnHide(MountUI instance)
        {
            if (MasterMountMod.UIInstance != null)
                CleanupNavigation(instance, MasterMountMod.UIInstance);
        }
    }

    [HarmonyPatch(typeof(MountUI), nameof(MountUI.HideUI))]
    public static class MountUIHidePatch
    {
        static void Postfix(MountUI __instance)
        {
            MountUIShowPatch.OnHide(__instance);
            MasterMountMod.HideUI();
        }
    }
}