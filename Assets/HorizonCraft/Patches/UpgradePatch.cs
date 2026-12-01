using HarmonyLib;
using Unity.Entities;
using Inventory;

namespace HorizonCraft.Patches
{
    [HarmonyPatch(typeof(CraftingHandler), nameof(CraftingHandler.Upgrade))]
    public static class UpgradePatch
    {
        public static bool Prefix(
            CraftingHandler __instance,
            PlayerController playerController,
            int index,
            InventoryHandler inventoryContainingItem)
        {
            Entity entity = playerController.entity;
            bool craftFree = Manager.ui.craftingMaterialsAreNotRequired;
            int slot = inventoryContainingItem.startPosInBuffer + index;
            ObjectDataCD objectData = inventoryContainingItem.GetObjectData(index);

            var actionData = Create.Upgrade(
                inventoryContainingItem.inventoryEntity,
                entity,
                __instance.craftingEntity,
                slot,
                objectData.objectID,
                0,
                craftFree);

            playerController.QueueInputAction(new UIInputActionData
            {
                action = UIInputAction.Craft,
                craftActionData = actionData
            });

            return false;
        }
    }
}