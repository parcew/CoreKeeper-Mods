using HarmonyLib;

namespace EternalUpgrade.Patches
{
    [HarmonyPatch(typeof(LevelScaling), nameof(LevelScaling.GetMaxLevel))]
    public static class EternalMaxLevelPatch
    {
        static void Postfix(ref int __result)
        {
            __result = EternalUpgradeMod.EternalLevel;
        }
    }
}