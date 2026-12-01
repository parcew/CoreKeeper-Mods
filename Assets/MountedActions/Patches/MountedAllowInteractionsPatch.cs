using HarmonyLib;
using PlayerState;

namespace MountedActions.Patches
{
    [HarmonyPatch(typeof(PlayerStateCD))]
    [HarmonyPatch(nameof(PlayerStateCD.HasAnyState))]
    internal static class MountedAllowInteractionsPatch
    {
        private const PlayerStateEnum CombinedMask = PlayerStateEnum.VehicleRiding | PlayerStateEnum.MountRiding;
        private const PlayerStateEnum VehicleMask = PlayerStateEnum.VehicleRiding;

        [HarmonyPostfix]
        static void Postfix(ref PlayerStateCD __instance, PlayerStateEnum state, ref bool __result)
        {
            if (state != CombinedMask) return;
            if (!__result) return;

            if ((__instance.level1State & VehicleMask) != PlayerStateEnum.Null) return;
            if ((__instance.level2State & VehicleMask) != PlayerStateEnum.Null) return;
            if ((__instance.level3State & VehicleMask) != PlayerStateEnum.Null) return;

            __result = false;
        }
    }
}