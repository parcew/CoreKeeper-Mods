using HarmonyLib;
using UnityEngine;
using MasterFilter.Handlers;

namespace MasterFilter.Patches
{
    [HarmonyPatch(typeof(UIMouse), "UpdateMouseIcon")]
    public static class UIMouseCursorPatch
    {
        static void Postfix(UIMouse __instance)
        {
            if (__instance.mouseMode != UIMouse.MouseMode.FilterPicking) return;
            if (FilterPickingHandler.ActiveSlotIndex < 3) return;
            if (MasterFilterMod.NegativeFilterCursor == null) return;
            if (__instance.pointerSR == null) return;

            __instance.pointerSR.asset = MasterFilterMod.NegativeFilterCursor;
            __instance.pointerSR.color = Color.white;
        }
    }
}