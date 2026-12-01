using HarmonyLib;
using MasterFishing.UI;

namespace MasterFishing.Patches
{
    [HarmonyPatch(typeof(UIMouse), "UpdateMouseVisibility")]
    public static class CursorPatch_UpdateMouseVisibility
    {
        static void Postfix(UIMouse __instance)
        {
            if (MenuScript.IsUIOpen && __instance.pointerSR != null && __instance.pointerSR.enabled)
                __instance.pointerSR.enabled = false;
        }
    }

    [HarmonyPatch(typeof(UIMouse), "LateUpdate")]
    public static class CursorPatch_LateUpdate
    {
        static void Postfix(UIMouse __instance)
        {
            if (MenuScript.IsUIOpen && __instance.pointerSR != null && __instance.pointerSR.enabled)
                __instance.pointerSR.enabled = false;
        }
    }
}