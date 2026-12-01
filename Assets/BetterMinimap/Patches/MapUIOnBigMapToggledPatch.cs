using HarmonyLib;
using BetterMinimap.Utilities;

namespace BetterMinimap.Patches
{
    [HarmonyPatch(typeof(MapUI), "OnBigMapToggled")]
    internal static class MapUIOnBigMapToggledPatch
    {
        private static void Postfix(bool isShowingBigMap)
        {
            if (isShowingBigMap) return;
            MinimapZoomController.Reapply();
        }
    }
}