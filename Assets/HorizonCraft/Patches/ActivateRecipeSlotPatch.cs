using HarmonyLib;
using UnityEngine;
using Unity.Entities;
using PugTilemap;

namespace HorizonCraft.Patches
{
    [HarmonyPatch(typeof(CraftingUIBase), "ActivateRecipeSlot", new System.Type[] { typeof(int), typeof(bool), typeof(bool) })]
    public static class ActivateRecipeSlotPatch
    {
        public static bool Prefix(CraftingUIBase __instance, int visibleSlotIndex, bool mod1, bool mod2)
        {
            PlayerController player = Manager.main.player;
            if (player == null) return false;

            InventoryHandler mouseInventoryHandler = player.mouseInventoryHandler;
            var nearbyChests = player.activeCraftingHandler.GetNearbyChests();

            if (!Manager.ui.craftingMaterialsAreNotRequired &&
                !player.activeCraftingHandler.HasMaterialsInCraftingInventoryToCraftRecipe(visibleSlotIndex, true, nearbyChests, 1))
            {
                __instance.UpdateAllCraftingUI(false);
                return false;
            }

            CraftingHandler.RecipeInfo recipeInfo = player.activeCraftingHandler.GetRecipeInfo(visibleSlotIndex);
            ContainedObjectsBuffer containedObjectsBuffer = new ContainedObjectsBuffer
            {
                objectData = new ObjectDataCD { objectID = recipeInfo.objectID, amount = recipeInfo.amount }
            };

            if (!mouseInventoryHandler.HasRoomForObject(player, containedObjectsBuffer))
            {
                __instance.UpdateAllCraftingUI(false);
                return false;
            }

            int num = 1;
            ObjectInfo objectInfo = PugDatabase.GetObjectInfo(containedObjectsBuffer.objectID, 0);
            if (mod1 && objectInfo.isStackable)
            {
                for (int i = 10; i >= 2; i--)
                {
                    if (player.activeCraftingHandler.HasMaterialsInCraftingInventoryToCraftRecipe(visibleSlotIndex, true, nearbyChests, i))
                    {
                        num = i;
                        break;
                    }
                }
            }

            int num2 = num;
            int num3 = (containedObjectsBuffer.amount - 1) * num;
            ObjectID objectID = containedObjectsBuffer.objectID;

            DynamicBuffer<SummarizedConditionsBuffer> conditionValues = EntityUtility.GetConditionValues(player.entity, player.world);

            float num4 = (float)conditionValues[119].value / 100f;
            if (num4 > 0f && PugDatabase.HasComponent<TileCD>(containedObjectsBuffer.objectID, 0))
            {
                TileCD component = PugDatabase.GetComponent<TileCD>(containedObjectsBuffer.objectID, 0);
                if (component.tileType == TileType.wall || component.tileType == TileType.floor || 
                    component.tileType == TileType.fence || component.tileType == TileType.bridge || 
                    component.tileType == TileType.litFloor || component.tileType == TileType.thinWall || 
                    (component.tileType == TileType.ground && component.tileset == 31))
                {
                    int num5 = 0;
                    for (int j = 0; j < num; j++)
                        if (Random.value < num4) num5++;
                    num3 += num5;
                    if (objectInfo != null && num5 > 0)
                    {
                        string[] array = new string[] { num5.ToString(), PlayerController.GetObjectName(containedObjectsBuffer, true).text };
                        Manager.ui.chatWindow.AddInfoText(array, objectInfo.rarity, ChatWindow.MessageTextType.AdditionalItemGained, true);
                    }
                }
            }

            float num6 = (float)conditionValues[120].value / 100f;
            if (num6 > 0f && EntityUtility.HasComponentData<ObjectDataCD>(player.activeCraftingHandler.craftingEntity, player.world))
            {
                ObjectID objectID2 = EntityUtility.GetComponentData<ObjectDataCD>(player.activeCraftingHandler.craftingEntity, player.world).objectID;
                if (objectID2 == ObjectID.AlchemyTable || objectID2 == ObjectID.DistilleryTable || objectID2 == ObjectID.LaboratoryWorkbench)
                {
                    int num7 = 0;
                    for (int k = 0; k < num; k++)
                        if (Random.value < num6) num7++;
                    num3 += num7;
                    if (objectInfo != null && num7 > 0)
                    {
                        string[] array2 = new string[] { num7.ToString(), PlayerController.GetObjectName(containedObjectsBuffer, true).text };
                        Manager.ui.chatWindow.AddInfoText(array2, objectInfo.rarity, ChatWindow.MessageTextType.AdditionalItemGained, true);
                    }
                }
            }

            float num8 = (float)conditionValues[122].value / 100f;
            for (int l = 0; l < num; l++)
            {
                if (Random.value < num8 && PugDatabase.HasComponent<JewelryCanBePolishedCD>(containedObjectsBuffer.objectID, 0))
                {
                    objectID = PugDatabase.GetComponent<JewelryCanBePolishedCD>(containedObjectsBuffer.objectID, 0).polishedVersion;
                    ObjectInfo objectInfo2 = PugDatabase.GetObjectInfo(objectID, 0);
                    if (objectInfo2 != null)
                    {
                        string[] array3 = new string[] { PlayerController.GetObjectName(new ContainedObjectsBuffer { objectData = new ObjectDataCD { objectID = objectID } }, true).text };
                        Manager.ui.chatWindow.AddInfoText(array3, objectInfo2.rarity, ChatWindow.MessageTextType.GainedItem, true);
                    }
                }
            }

            int value = conditionValues[121].value;
            if (value > 0 && (containedObjectsBuffer.objectID == ObjectID.ConveyorBelt || containedObjectsBuffer.objectID == ObjectID.Rail || containedObjectsBuffer.objectID == ObjectID.ElectricalWire))
                num3 += value * num;

            mouseInventoryHandler.CraftItem(player, objectID, num2, num3);
            AudioManager.SfxUI(SfxID.uiPickup, 1.1f, true, 1f, 0.2f, false, true, 0f);
            __instance.UpdateAllCraftingUI(false);

            return false;
        }
    }
}