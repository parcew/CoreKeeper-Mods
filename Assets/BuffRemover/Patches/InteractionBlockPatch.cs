using HarmonyLib;
using UnityEngine;

namespace BuffRemover.Patches
{
    [HarmonyPatch(typeof(PlayerController), "get_isInteractionBlocked")]
    public static class InteractionBlockPatch
    {
        static void Postfix(ref bool __result)
        {
            if (Time.unscaledTime < BuffRemoverMod.BlockInteractionUntil)
                __result = true;
        }
    }
}