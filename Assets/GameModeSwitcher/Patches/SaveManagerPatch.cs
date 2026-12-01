using HarmonyLib;

namespace GameModeSwitcher.Patches
{
    [HarmonyPatch(typeof(SaveManager), "IsCreativeModeWorld")]
    public static class SaveManagerPatch
    {
        static bool Prefix(ref bool __result)
        {
            if (GameModeSwitcherMod.IsDedicatedServer)
                return true;

            if (Manager.saves != null && (Manager.saves.GetWorldMode() & WorldMode.Creative) == WorldMode.Creative)
            {
                __result = true;
                return false;
            }

            return true;
        }
    }
}