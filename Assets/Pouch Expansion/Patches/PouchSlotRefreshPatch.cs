using HarmonyLib;
using PouchExpansion.Components;

namespace PouchExpansion.Patches
{
    [HarmonyPatch(typeof(InventorySlotUI), "UpdateSlot")]
    public static class PouchSlotRefreshPatch
    {
        static void Prefix(InventorySlotUI __instance)
        {
            var idxComp = __instance.GetComponent<PouchSlotIndex>();
            if (idxComp != null)
                __instance.dirty = true;
        }
    }

    [HarmonyPatch(typeof(InventorySlotUI), "IsRarityBorderApplicableToSlot")]
    public static class PouchSlotRarityPatch
    {
        static void Postfix(InventorySlotUI __instance, ref bool __result)
        {
            var idxComp = __instance.GetComponent<PouchSlotIndex>();
            if (idxComp != null)
                __result = true;
        }
    }

    [HarmonyPatch(typeof(InventorySlotUI), "TryingToPlaceItemShouldShowError")]
    public static class PouchSlotErrorCheckPatch
    {
        static bool Prefix(InventorySlotUI __instance, ObjectDataCD objectBeingPlaced, ref bool __result)
        {
            var idxComp = __instance.GetComponent<PouchSlotIndex>();
            if (idxComp == null) return true;

            if (objectBeingPlaced.objectID == ObjectID.None) { __result = false; return false; }
            var info = PugDatabase.GetObjectInfo(objectBeingPlaced.objectID, 0);
            __result = info == null || info.objectType != ObjectType.Pouch;
            return false;
        }
    }
}