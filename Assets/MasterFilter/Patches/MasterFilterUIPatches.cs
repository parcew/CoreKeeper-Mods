using HarmonyLib;
using MasterFilter.UI;

namespace MasterFilter.Patches
{
    [HarmonyPatch]
    public static class MasterFilterUIPatches
    {
        private static bool IsOpen => MasterFilterUI.Instance != null && MasterFilterUI.Instance.gameObject.activeSelf;

        [HarmonyPatch(typeof(PlayerController), "get_isInteractionBlocked")]
        [HarmonyPostfix]
        private static void InteractionBlocked(ref bool __result)
        {
            if (IsOpen) __result = true;
        }

        [HarmonyPatch(typeof(PlayerController), "get_isMovingBlocked")]
        [HarmonyPostfix]
        private static void MovingBlocked(ref bool __result)
        {
            if (IsOpen) __result = true;
        }

        [HarmonyPatch(typeof(UIManager), "get_isAnyInventoryShowing")]
        [HarmonyPostfix]
        private static void AnyInventoryShowing(ref bool __result)
        {
            if (IsOpen) __result = true;
        }

        [HarmonyPatch(typeof(ShortCutsWindow), "LateUpdate")]
        [HarmonyPostfix]
        private static void HideShortcuts(ShortCutsWindow __instance)
        {
            if (IsOpen && __instance != null)
                __instance.HideUI();
        }
    }
}