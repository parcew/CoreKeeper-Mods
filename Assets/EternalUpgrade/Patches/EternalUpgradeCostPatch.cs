using HarmonyLib;
using Unity.Collections;
using Unity.Entities;
using Inventory;

namespace EternalUpgrade.Patches
{
    [HarmonyPatch(typeof(InventoryUtility), "GetCraftingMaterialInfosForUpgrade",
        new System.Type[] {
            typeof(BufferLookup<ContainedObjectsBuffer>),
            typeof(BufferLookup<InventoryBuffer>),
            typeof(PugDatabase.DatabaseBankCD),
            typeof(UpgradeCostsTableCD),
            typeof(int),
            typeof(NativeList<Entity>),
            typeof(int),
            typeof(Allocator)
        })]
    public static class EternalUpgradeCostPatch
    {
        static void Postfix(
            int level,
            ref NativeList<PugDatabase.MaterialInfoData> __result,
            BufferLookup<ContainedObjectsBuffer> containedObjectsBufferLookup,
            NativeList<Entity> inventories,
            int chestsStartIndex)
        {
            if (level != EternalUpgradeMod.EternalLevel)
                return;

            for (int i = 0; i < __result.Length; i++)
            {
                var mat = __result[i];
                mat.amountNeeded *= 3;
                __result[i] = mat;
            }

            AddGemCost(ObjectID.NatureGemstone, 5, containedObjectsBufferLookup, inventories, chestsStartIndex, ref __result);
            AddGemCost(ObjectID.SeaGemstone, 5, containedObjectsBufferLookup, inventories, chestsStartIndex, ref __result);
            AddGemCost(ObjectID.DesertGemstone, 5, containedObjectsBufferLookup, inventories, chestsStartIndex, ref __result);
        }

        private static void AddGemCost(
            ObjectID gemID,
            int needed,
            BufferLookup<ContainedObjectsBuffer> containedLookup,
            NativeList<Entity> inventories,
            int chestStartIndex,
            ref NativeList<PugDatabase.MaterialInfoData> result)
        {
            int amountAvailable = 0;
            Entity closestChest = Entity.Null;

            for (int i = 0; i < inventories.Length; i++)
            {
                var invEntity = inventories[i];
                if (!containedLookup.HasBuffer(invEntity)) continue;

                var items = containedLookup[invEntity];
                for (int j = 0; j < items.Length; j++)
                {
                    var item = items[j];
                    if (item.objectID == gemID)
                    {
                        amountAvailable += item.objectData.amount;
                        if (closestChest == Entity.Null && i >= chestStartIndex)
                            closestChest = invEntity;
                    }
                }
            }

            result.Add(new PugDatabase.MaterialInfoData
            {
                objectID = gemID,
                amountNeeded = needed,
                amountAvailable = amountAvailable,
                nearbyChestWithMaterial = closestChest
            });
        }
    }
}