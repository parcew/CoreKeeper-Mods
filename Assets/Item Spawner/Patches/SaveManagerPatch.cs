using HarmonyLib;

namespace ItemSpawner.Patches
{
    internal static class CreativeScope
    {
        public static bool ForceCreative;
    }

    [HarmonyPatch(typeof(SaveManager), "IsCreativeModeWorld")]
    public static class SaveManagerPatch
    {
        static bool Prefix(ref bool __result)
        {
            if (ItemSpawnerMod.IsDedicatedServer) return true;
            if (!CreativeScope.ForceCreative) return true;

            __result = true;
            return false;
        }
    }

    [HarmonyPatch(typeof(UIManager), "OnPlayerInventoryOpen")]
    public static class OnPlayerInventoryOpenPatch
    {
        static void Prefix(out bool __state)
        {
            __state = CreativeScope.ForceCreative;
            CreativeScope.ForceCreative = true;
        }

        static void Postfix(bool __state)
        {
            CreativeScope.ForceCreative = __state;
        }
    }
}