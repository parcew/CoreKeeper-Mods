using HarmonyLib;
using PouchExpansion.Components;
using PouchExpansion.Utilities;

namespace PouchExpansion.Patches
{
    [HarmonyPatch(typeof(ItemSlotsUIContainer), "GetInventoryHandler")]
    public static class ItemSlotsUIContainerGetInventoryHandlerRedirect
    {
        static bool Prefix(ItemSlotsUIContainer __instance, ref InventoryHandler __result)
        {
            if (__instance.containerType != ItemSlotsUIContainerType.PouchInventory) return true;
            if (__instance.inventoryIndex < 4) return true;

            __result = PouchHandlerManager.GetContentHandler(Manager.main.player, __instance.inventoryIndex);
            return false;
        }
    }

    [HarmonyPatch(typeof(InventorySlotUI), "GetInventoryHandler")]
    public static class GetInventoryHandlerRedirect
    {
        static bool Prefix(InventorySlotUI __instance, ref InventoryHandler __result)
        {
            var idxComp = __instance.GetComponent<PouchSlotIndex>();
            if (idxComp != null)
            {
                __result = PouchHandlerManager.GetEquipHandler(Manager.main.player, idxComp.pouchIndex);
                return false;
            }

            if (__instance.slotType != ItemSlotsUIType.PouchInventorySlot) return true;

            var container = __instance.GetComponentInParent<ItemSlotsUIContainer>();
            if (container == null) return true;
            if (container.inventoryIndex < 4) return true;

            __result = PouchHandlerManager.GetContentHandler(Manager.main.player, container.inventoryIndex);
            return false;
        }
    }

    [HarmonyPatch(typeof(InventorySlotUI), "GetContainedObjectData")]
    public static class GetContainedObjectDataRedirect
    {
        static bool Prefix(InventorySlotUI __instance, ref ContainedObjectsBuffer __result)
        {
            var idxComp = __instance.GetComponent<PouchSlotIndex>();
            if (idxComp != null)
            {
                var handler = PouchHandlerManager.GetEquipHandler(Manager.main.player, idxComp.pouchIndex);
                __result = handler != null ? handler.GetContainedObjectData(0) : default;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(SlotUIBase), "GetSlotObject")]
    public static class GetSlotObjectRedirect
    {
        static bool Prefix(SlotUIBase __instance, ref ContainedObjectsBuffer __result)
        {
            if (!(__instance is InventorySlotUI invSlot)) return true;

            var idxComp = invSlot.GetComponent<PouchSlotIndex>();
            if (idxComp != null)
            {
                var handler = PouchHandlerManager.GetEquipHandler(Manager.main.player, idxComp.pouchIndex);
                __result = handler != null ? handler.GetContainedObjectData(0) : default;
                return false;
            }

            if (invSlot.slotType != ItemSlotsUIType.PouchInventorySlot) return true;

            var container = invSlot.GetComponentInParent<ItemSlotsUIContainer>();
            if (container == null) return true;
            if (container.inventoryIndex < 4) return true;

            var contentHandler = PouchHandlerManager.GetContentHandler(Manager.main.player, container.inventoryIndex);
            __result = contentHandler != null ? contentHandler.GetContainedObjectData(invSlot.inventorySlotIndex) : default;
            return false;
        }
    }
}