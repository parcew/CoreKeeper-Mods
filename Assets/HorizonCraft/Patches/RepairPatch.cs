using HarmonyLib;
using Unity.Entities;
using Inventory;

namespace HorizonCraft.Patches
{
    [HarmonyPatch(typeof(CraftingHandler), nameof(CraftingHandler.RepairOrReinforce))]
    public static class RepairPatch
    {
        public static bool Prefix(
            CraftingHandler __instance,
            PlayerController playerController,
            int index,
            InventoryHandler inventoryContainingItem,
            bool reinforce)
        {
            Entity entity = playerController.entity;
            bool craftFree = Manager.ui.craftingMaterialsAreNotRequired;
            int slot = inventoryContainingItem.startPosInBuffer + index;
            ObjectDataCD objectData = inventoryContainingItem.GetObjectData(index);

            var actionData = Create.RepairOrReinforce(
                inventoryContainingItem.inventoryEntity,
                slot,
                objectData.objectID,
                0,
                __instance.craftingEntity,
                entity,
                reinforce,
                craftFree
             );

            playerController.QueueInputAction(new UIInputActionData
            {
                action = UIInputAction.Craft,
                craftActionData = actionData
            });

            return false;
        }
    }
}