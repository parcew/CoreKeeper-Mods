using HarmonyLib;

namespace ItemSpawner.Patches
{
    [HarmonyPatch(typeof(CreativeModeOptionsUI), "UpdateUITexts")]
    public static class ButtonTextPatch
    {
        static void Postfix(CreativeModeOptionsUI __instance)
        {
            if (ItemSpawnerMod.IsDedicatedServer) return;
            if (ItemSpawnerMod.IsRealCreativeWorld) return;

            __instance.toggleCreativeModeWindowButton.SetText(
                Manager.ui.creativeModeUI.isShowing ? "ItemSpawner/HideItems" : "ItemSpawner/ShowItems"
            );
        }
    }
}