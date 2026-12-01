using HarmonyLib;

namespace EternalUpgrade.Patches
{
    [HarmonyPatch(typeof(SlotUIBase), nameof(SlotUIBase.GetDurabilityOrFullnessOrXp))]
    public static class EternalDurabilityRestorePatch
    {
        static void Postfix(SlotUIBase __instance, ref bool __result, ref int durability, ref int maxDurability, ref AmountType amountType)
        {
            if (__result)
                return;

            var containedObject = __instance.GetContainedObject();
            if (containedObject.objectID == ObjectID.None || containedObject.variation < EternalUpgradeMod.EternalLevel)
                return;

            if (!PugDatabase.HasComponent<DurabilityCD>(containedObject.objectID, 0))
                return;

            maxDurability = PugDatabase.GetComponent<DurabilityCD>(containedObject.objectID, 0).maxDurability;
            durability = maxDurability;
            amountType = AmountType.Durability;
            __result = true;
        }
    }
}