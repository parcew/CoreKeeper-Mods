using Unity.Entities;
using Unity.Collections;
using Unity.NetCode;
using Unity.Transforms;
using Unity.Physics;
using Unity.Mathematics;
using Inventory;

namespace EternalUpgrade
{
    [UpdateInGroup(typeof(InventorySystemGroup))]
    [UpdateBefore(typeof(InventoryUpdateSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class EternalUpgradeServerSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var craftBuffer = SystemAPI.GetSingletonBuffer<CraftBuffer>();
            if (craftBuffer.Length == 0) return;

            var containedLookup = GetBufferLookup<ContainedObjectsBuffer>();
            var ghostBufferLookup = GetBufferLookup<GhostEffectEventBuffer>();
            var ghostPointerLookup = GetComponentLookup<GhostEffectEventBufferPointerCD>();
            var databaseBankCD = SystemAPI.GetSingleton<PugDatabase.DatabaseBankCD>();
            var durabilityLookup = SystemAPI.GetComponentLookup<DurabilityCD>(true);
            var localTransformLookup = SystemAPI.GetComponentLookup<LocalTransform>(true);
            var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;
            var autoTransferLookup = SystemAPI.GetComponentLookup<InventoryAutoTransferEnabledCD>(true);

            for (int i = craftBuffer.Length - 1; i >= 0; i--)
            {
                CraftBuffer action = craftBuffer[i];
                if (action.craftActionData.craftAction != CraftAction.Upgrade) continue;

                var inventoryEntity = action.craftActionData.targetInventoryEntity;
                var slotIndex = action.craftActionData.int0;
                var playerEntity = action.playerEntity;

                if (!containedLookup.HasBuffer(inventoryEntity)) continue;
                var containedBuffer = containedLookup[inventoryEntity];
                if (slotIndex >= containedBuffer.Length) continue;

                var item = containedBuffer[slotIndex];

                int currentVariation;
                if (item.objectData.variation > 0)
                {
                    currentVariation = item.objectData.variation;
                }
                else if (PugDatabase.HasComponent<LevelCD>(item.objectData))
                {
                    currentVariation = PugDatabase.GetComponent<LevelCD>(item.objectData).level;
                }
                else
                {
                    continue;
                }

                if (currentVariation != 20) continue;

                for (int j = i - 1; j >= 0; j--)
                {
                    CraftBuffer other = craftBuffer[j];
                    if (other.craftActionData.craftAction == CraftAction.Upgrade &&
                        other.craftActionData.targetInventoryEntity == inventoryEntity &&
                        other.craftActionData.int0 == slotIndex)
                    {
                        craftBuffer.RemoveAt(j);
                        i--;
                    }
                }

                var nearbyChests = new NativeList<Entity>(Allocator.Temp);
                InventoryUtility.GetNearbyChestsForCraftingByDistance(
                    localTransformLookup[inventoryEntity].Position,
                    physicsWorld,
                    autoTransferLookup,
                    localTransformLookup,
                    ref nearbyChests);

                var inventories = new NativeList<Entity>(Allocator.Temp);
                inventories.Add(inventoryEntity);
                for (int j = 0; j < nearbyChests.Length; j++)
                    inventories.Add(nearbyChests[j]);

                var materialInfos = InventoryUtility.GetCraftingMaterialInfosForUpgrade(
                    containedLookup,
                    GetBufferLookup<InventoryBuffer>(true),
                    databaseBankCD,
                    SystemAPI.GetSingleton<UpgradeCostsTableCD>(),
                    21,
                    inventories,
                    0,
                    Allocator.Temp);

                bool canAfford = true;
                for (int m = 0; m < materialInfos.Length; m++)
                {
                    if (materialInfos[m].amountAvailable < materialInfos[m].amountNeeded)
                    {
                        canAfford = false;
                        break;
                    }
                }

                if (!canAfford)
                {
                    materialInfos.Dispose();
                    nearbyChests.Dispose();
                    inventories.Dispose();
                    continue;
                }

                for (int m = 0; m < materialInfos.Length; m++)
                {
                    int needed = materialInfos[m].amountNeeded;
                    var objectID = materialInfos[m].objectID;
                    for (int inv = 0; inv < inventories.Length && needed > 0; inv++)
                    {
                        var invBuffer = containedLookup[inventories[inv]];
                        for (int slot = 0; slot < invBuffer.Length && needed > 0; slot++)
                        {
                            var invItem = invBuffer[slot];
                            if (invItem.objectID == objectID && invItem.objectData.amount > 0)
                            {
                                int take = math.min(needed, invItem.objectData.amount);
                                invItem.objectData.amount -= take;
                                needed -= take;
                                invBuffer[slot] = invItem;
                            }
                        }
                    }
                }

                item.objectData.variation = 21;
                var prefabEntity = PugDatabase.GetPrimaryPrefabEntity(item.objectID, databaseBankCD.databaseBankBlob, 0);
                if (durabilityLookup.TryGetComponent(prefabEntity, out var durabilityCD))
                {
                    item.objectData.amount = durabilityCD.maxDurability * 2;
                }
                containedBuffer[slotIndex] = item;

                if (playerEntity != Entity.Null && ghostBufferLookup.HasBuffer(playerEntity))
                {
                    var ghostBuffer = ghostBufferLookup[playerEntity];
                    ref var pointer = ref ghostPointerLookup.GetRefRW(playerEntity).ValueRW;
                    ghostBuffer.Add(new GhostEffectEventBuffer
                    {
                        Tick = SystemAPI.GetSingleton<NetworkTime>().ServerTick,
                        value = new EffectEventCD
                        {
                            effectID = EffectID.UpgradeSFX,
                            entity = playerEntity,
                            localOnlyEffect = 1,
                            value1 = currentVariation
                        }
                    });
                    ghostPointerLookup.GetRefRW(playerEntity).ValueRW = pointer;
                }

                craftBuffer.RemoveAt(i);

                materialInfos.Dispose();
                nearbyChests.Dispose();
                inventories.Dispose();
            }
        }
    }
}