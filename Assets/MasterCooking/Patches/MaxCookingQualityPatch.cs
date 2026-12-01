using HarmonyLib;
using Unity.Mathematics;
using MasterCooking.Helpers;

namespace MasterCooking.Patches
{
    [HarmonyPatch(typeof(InventorySlotUI), "IncreaseCookingSkillAndSpawnExtraFoodIfWeShould")]
    public static class MaxCookingQualityPatch
    {
        static bool Prefix(InventorySlotUI __instance, int amount, bool tryingToMoveToMouse, ItemSlotsUIType ___slotType)
        {
            if (!ConfigHelper.IsMaxCookingQualityEnabled()) 
                return true;

            PlayerController player = Manager.main.player;
            if (___slotType != ItemSlotsUIType.OutputSlot || !Manager.ui.cookingCraftingUI.isShowing || amount <= 0 || player == null)
                return false;

            ObjectDataCD objectData = __instance.GetObjectData();
            if (PugDatabase.GetObjectInfo(objectData.objectID, 0) == null || !PugDatabase.HasComponent<CookedFoodCD>(objectData))
                return false;

            if (tryingToMoveToMouse)
            {
                InventoryHandler mouseInventory = Manager.ui.mouse.mouseInventory;
                if (mouseInventory == null) return false;
                ObjectDataCD mouseData = mouseInventory.GetObjectData(0);
                if (mouseData.objectID != ObjectID.None && (objectData.objectID != mouseData.objectID || objectData.variation != mouseData.variation))
                    return false;
                amount = math.min(amount, 9999 - mouseData.amount);
            }

            player.playerCommandSystem.AddSkillValue(player.entity, SkillID.Cooking, amount);

            CookedFoodCD cookedFood = PugDatabase.GetComponent<CookedFoodCD>(objectData);
            ObjectID bestVersion = cookedFood.epicVersion;
            Rarity dropRarity = Rarity.Epic;

            if (bestVersion == ObjectID.None || !PugDatabase.HasComponent<CookedFoodCD>(bestVersion))
            {
                bestVersion = cookedFood.rareVersion;
                dropRarity = Rarity.Rare;
            }

            if (bestVersion != ObjectID.None && PugDatabase.HasComponent<CookedFoodCD>(bestVersion))
            {
                player.playerCommandSystem.CreateAndDropEntity(bestVersion, player.WorldPosition, amount, player.entity, objectData.variation);
                string[] msg = new string[]
                {
                    amount.ToString(),
                    PlayerController.GetObjectName(new ContainedObjectsBuffer { objectData = new ObjectDataCD { objectID = bestVersion, variation = objectData.variation } }, true).text
                };
                Manager.ui.chatWindow.AddInfoText(msg, dropRarity, ChatWindow.MessageTextType.AdditionalItemGained, true);
            }

            return false;
        }
    }
}