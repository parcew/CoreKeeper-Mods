using HarmonyLib;
using FreeCraft.Redirects;

namespace FreeCraft.Patches
{
    [HarmonyPatch(typeof(ProcessResourcesCraftingUI), nameof(ProcessResourcesCraftingUI.ActivateRecipeSlot))]
    internal static class ProcessResourcesCraftingUI_Patch
    {
        static bool Prefix(int visibleSlotIndex, bool mod1, bool mod2)
        {
            return !FreeCraftRedirect.TryRedirect(visibleSlotIndex, mod1);
        }
    }
}