using HarmonyLib;
using MasterFishing.UI;

namespace MasterFishing.Patches
{
    [HarmonyPatch(typeof(PlayerController), "HandleHotBarSlotNavigation")]
    public static class HotbarScrollPatch
    {
        public static bool Prefix()
        {
            if (MasterFishingMod.UIInstance != null && MenuScript.IsMouseOverUI)
                return false;

            return true;
        }
    }
}
