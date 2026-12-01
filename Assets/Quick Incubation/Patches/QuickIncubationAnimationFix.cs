using HarmonyLib;
using Unity.Entities;
using UnityEngine;

namespace QuickIncubation.Patches
{
    [HarmonyPatch(typeof(CraftingHandler), "GetNormalizedElapsedCraftingTime")]
    public static class QuickIncubationAnimationFix
    {
        private static void Postfix(CraftingHandler __instance, int slotIndex, ref float __result)
        {
            World world = Manager.ecs.ClientWorld;
            if (world == null) return;

            Entity entity = __instance.craftingEntity;
            if (!EntityUtility.TryGetComponentData<ObjectDataCD>(entity, world, out var objectData)
                || objectData.objectID != ObjectID.EggIncubator) return;

            if (!EntityUtility.TryGetBuffer<CraftingTimerSlotBuffer>(entity, world, out var timerBuffer)
                || (uint)slotIndex >= (uint)timerBuffer.Length) return;

            float timeLeft = timerBuffer[slotIndex].timeLeftToCraft;
            __result = Mathf.Clamp01((QuickIncubationMod.MaxIncubationTime - timeLeft) / QuickIncubationMod.MaxIncubationTime);
        }
    }
}