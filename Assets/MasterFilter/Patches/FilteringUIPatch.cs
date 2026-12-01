using HarmonyLib;
using MasterFilter.UI;

namespace MasterFilter.Patches
{
    [HarmonyPatch(typeof(FilteringUI), "isShowing", MethodType.Getter)]
    public static class FilteringUIIsShowingPatch
    {
        static void Postfix(FilteringUI __instance, ref bool __result)
        {
            if (MasterFilterUI.Instance != null && MasterFilterUI.Instance.gameObject.activeSelf)
                __result = true;
        }
    }

    [HarmonyPatch(typeof(FilteringUI), "ShowUI")]
    public static class FilteringUIShowPatch
    {
        static bool Prefix(FilteringUI __instance)
        {
            var player = Manager.main.player;
            var building = player?.GetActiveFilteringBuilding() as EntityMonoBehaviour;
            if (building == null) return false;

            if (__instance.root != null)
                __instance.root.SetActive(false);

            if (MasterFilterUI.Instance != null)
                MasterFilterUI.Instance.ShowForEntity(building.entity, building.world);

            return false;
        }
    }

    [HarmonyPatch(typeof(FilteringUI), "HideUI")]
    public static class FilteringUIHidePatch
    {
        static bool Prefix(FilteringUI __instance)
        {
            if (MasterFilterUI.Instance != null)
                MasterFilterUI.Instance.Hide();

            return false;
        }
    }
}