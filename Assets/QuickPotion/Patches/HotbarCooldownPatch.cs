using HarmonyLib;
using UnityEngine;
using QuickPotionMod.Utilities;

namespace QuickPotionMod.Patches
{
    [HarmonyPatch(typeof(InventorySlotUI), nameof(InventorySlotUI.UpdateSlot))]
    public static class HotbarCooldownPatch
    {
        [HarmonyPostfix]
        static void Postfix(InventorySlotUI __instance)
        {
            if (__instance.slotType != ItemSlotsUIType.PlayerInventorySlot) return;
            if (__instance.cooldownPivot == null) return;

            float normalized = VisualCooldownTimer.GetNormalized(__instance.inventorySlotIndex);
            if (normalized < 0f) return;

            __instance.cooldownPivot.localScale = new Vector3(1f, normalized, 1f);
        }
    }
}