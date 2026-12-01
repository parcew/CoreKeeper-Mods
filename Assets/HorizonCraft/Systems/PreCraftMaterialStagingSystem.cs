using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using Inventory;
using PlayerState;
using HorizonCraft.Components;

namespace HorizonCraft.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(BeforeChangeStateSystemGroup))]
    [UpdateAfter(typeof(TriggerUIActionsSystem))]
    public partial class PreCraftMaterialStagingSystem : PugSimulationSystemBase
    {
        private const float SearchRadiusSq = 11664f;

        private EntityQuery chestQuery;

        protected override void OnCreate()
        {
            chestQuery = SystemAPI.QueryBuilder()
                .WithAll<InventoryAutoTransferEnabledCD, LocalTransform, ContainedObjectsBuffer>()
                .Build();
            NeedDatabase();
            RequireForUpdate<CraftBuffer>();
            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            if (!isServer) return;
            if (WorldInfo.guestMode) return;
            if (!SystemAPI.TryGetSingletonEntity<CraftBuffer>(out Entity craftBufferEntity)) return;

            var em = EntityManager;
            var craftBuffer = em.GetBuffer<CraftBuffer>(craftBufferEntity);
            if (craftBuffer.Length == 0) return;

            var databaseCD = SystemAPI.GetSingleton<PugDatabase.DatabaseBankCD>();
            var skillTalents = SystemAPI.GetSingleton<SkillTalentsTableCD>();
            var upgradeCosts = SystemAPI.GetSingleton<UpgradeCostsTableCD>();
            var inventoryAuxData = SystemAPI.GetSingleton<InventoryAuxDataSystemDataCD>();

            var shared = new InventoryHandlerShared(ref this.CheckedStateRef, databaseCD, skillTalents, upgradeCosts, inventoryAuxData);
            var ecb = CreateCommandBuffer();
            shared.Update(ref this.CheckedStateRef, ecb, SystemAPI.GetSingleton<NetworkTime>());

            var chestEntities = chestQuery.ToEntityArray(Allocator.Temp);
            var chestTransforms = chestQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp);

            for (int i = 0; i < craftBuffer.Length; i++)
            {
                var craftData = craftBuffer[i].craftActionData;
                CraftAction action = craftData.craftAction;
                if (action != CraftAction.Craft &&
                    action != CraftAction.SetupCookBookRecipe &&
                    action != CraftAction.RepairOrReinforce &&
                    action != CraftAction.Upgrade &&
                    action != CraftAction.ActivateRecipeSlot) continue;

                Entity mainInventory = craftData.mainInventoryEntity;
                float3 stationPos = em.GetComponentData<LocalTransform>(craftData.craftingEntity).Position;

                if (action != CraftAction.ActivateRecipeSlot &&
                    em.HasComponent<CraftingCD>(craftData.craftingEntity) &&
                    em.HasComponent<ContainedObjectsBuffer>(craftData.craftingEntity))
                {
                    var craftingCD = em.GetComponentData<CraftingCD>(craftData.craftingEntity);
                    var stationBuffer = em.GetBuffer<ContainedObjectsBuffer>(craftData.craftingEntity);
                    if (craftingCD.outputSlotIndex >= 0 && craftingCD.outputSlotIndex < stationBuffer.Length)
                    {
                        if (stationBuffer[craftingCD.outputSlotIndex].objectID != ObjectID.None) continue;
                    }
                }

                var requiredList = new NativeList<ObjectWithAmount>(Allocator.Temp);
                int multiplier = craftData.amount;

                switch (action)
                {
                    case CraftAction.SetupCookBookRecipe:
                        {
                            multiplier = craftData.bool0 ? 10 : 1;
                            int variation = craftData.int0;
                            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(variation);
                            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(variation);
                            if (primary != ObjectID.None)
                                requiredList.Add(new ObjectWithAmount { objectID = primary, amount = 1 });
                            if (secondary != ObjectID.None)
                                requiredList.Add(new ObjectWithAmount { objectID = secondary, amount = 1 });
                            break;
                        }

                    case CraftAction.RepairOrReinforce:
                        {
                            bool reinforce = craftData.bool0;
                            Entity targetInventoryEntity = craftData.targetInventoryEntity;
                            int index = craftData.int0;
                            var buffer = shared.containedObjectsBufferLookup[targetInventoryEntity];
                            var contained = buffer[index];
                            int currentAmount = contained.amount;
                            var recipeInfo = new ObjectWithAmount { objectID = craftData.objectId, amount = currentAmount };
                            using var materialInfos = InventoryUtility.GetCraftingMaterialInfosForRecipe(
                                in shared, recipeInfo, new NativeList<Entity>(Allocator.Temp), 0, true, reinforce,
                                craftData.craftingEntity, craftData.playerEntity, Allocator.Temp);
                            foreach (var info in materialInfos)
                                requiredList.Add(new ObjectWithAmount { objectID = info.objectID, amount = info.amountNeeded });
                            multiplier = 1;
                            break;
                        }

                    case CraftAction.Upgrade:
                        {
                            Entity targetInventoryEntity = craftData.targetInventoryEntity;
                            int index = craftData.int0;
                            var buffer = shared.containedObjectsBufferLookup[targetInventoryEntity];
                            var contained = buffer[index];
                            ObjectID itemObjectId = contained.objectID;
                            int currentLevel = contained.variation;
                            if (currentLevel <= 0)
                            {
                                Entity prefab = PugDatabase.GetPrimaryPrefabEntity(itemObjectId, database, 0);
                                if (shared.levelLookup.HasComponent(prefab)) currentLevel = shared.levelLookup[prefab].level;
                            }
                            int nextLevel = currentLevel + 1;
                            using var upgradeInfos = InventoryUtility.GetCraftingMaterialInfosForUpgrade(
                                in shared, nextLevel, new NativeList<Entity>(Allocator.Temp), 0, Allocator.Temp);
                            foreach (var info in upgradeInfos)
                                requiredList.Add(new ObjectWithAmount { objectID = info.objectID, amount = info.amountNeeded });
                            multiplier = 1;
                            break;
                        }

                    case CraftAction.ActivateRecipeSlot:
                        {
                            int recipeIndex = craftData.int1;
                            if (em.HasBuffer<CanCraftObjectsBuffer>(craftData.craftingEntity))
                            {
                                var canCraftBuffer = em.GetBuffer<CanCraftObjectsBuffer>(craftData.craftingEntity);
                                if (recipeIndex < canCraftBuffer.Length)
                                {
                                    ObjectID recipeObjectId = canCraftBuffer[recipeIndex].objectID;
                                    ref var requiredObjects = ref PugDatabase.GetRequiredObjectsToCraft(recipeObjectId, database);
                                    for (int j = 0; j < requiredObjects.Length; j++)
                                        requiredList.Add(new ObjectWithAmount { objectID = requiredObjects[j].objectID, amount = requiredObjects[j].amount });
                                }
                            }
                            multiplier = craftData.bool0 ? 10 : 1;
                            break;
                        }

                    default:
                        {
                            ref var requiredObjects = ref PugDatabase.GetRequiredObjectsToCraft(craftData.objectId, database);
                            for (int j = 0; j < requiredObjects.Length; j++)
                                requiredList.Add(new ObjectWithAmount { objectID = requiredObjects[j].objectID, amount = requiredObjects[j].amount });
                            break;
                        }
                }

                if (requiredList.Length == 0)
                {
                    requiredList.Dispose();
                    continue;
                }

                var neededSet = new NativeHashSet<int>(requiredList.Length, Allocator.Temp);
                for (int j = 0; j < requiredList.Length; j++)
                    neededSet.Add((int)requiredList[j].objectID);

                var materialTotals = new NativeHashMap<int, int>(requiredList.Length, Allocator.Temp);
                var materialSlots = new NativeHashMap<int, NativeList<ChestSlot>>(requiredList.Length, Allocator.Temp);
                for (int j = 0; j < requiredList.Length; j++)
                {
                    materialTotals[(int)requiredList[j].objectID] = 0;
                    materialSlots[(int)requiredList[j].objectID] = new NativeList<ChestSlot>(Allocator.Temp);
                }

                for (int k = 0; k < chestEntities.Length; k++)
                {
                    if (math.distancesq(chestTransforms[k].Position, stationPos) > SearchRadiusSq) continue;
                    if (!shared.containedObjectsBufferLookup.HasBuffer(chestEntities[k])) continue;
                    var chestBuffer = shared.containedObjectsBufferLookup[chestEntities[k]];

                    for (int slot = 0; slot < chestBuffer.Length; slot++)
                    {
                        var contained = chestBuffer[slot];
                        if (contained.objectID == ObjectID.None || contained.variation != 0) continue;
                        if (!neededSet.Contains((int)contained.objectID)) continue;

                        int current = materialTotals[(int)contained.objectID];
                        materialTotals[(int)contained.objectID] = current + contained.amount;
                        materialSlots[(int)contained.objectID].Add(new ChestSlot { ChestEntity = chestEntities[k], SlotIndex = slot });
                    }
                }

                neededSet.Dispose();

                bool feasible = true;
                for (int j = 0; j < requiredList.Length; j++)
                {
                    var needed = requiredList[j];
                    int amountNeeded = needed.amount * multiplier;
                    int amountInPlayer = InventoryUtility.GetTotalAmount(
                        shared.containedObjectsBufferLookup, shared.inventoryLookup, databaseCD,
                        mainInventory, needed.objectID);
                    int totalAvailable = amountInPlayer + materialTotals[(int)needed.objectID];
                    if (totalAvailable < amountNeeded)
                    {
                        feasible = false;
                        break;
                    }
                }

                if (!feasible)
                {
                    foreach (var list in materialSlots)
                        list.Value.Dispose();
                    materialSlots.Dispose();
                    materialTotals.Dispose();
                    requiredList.Dispose();
                    continue;
                }

                if (em.HasComponent<TemporaryCraftSlotsCD>(mainInventory))
                {
                    var oldSlots = em.GetComponentData<TemporaryCraftSlotsCD>(mainInventory);
                    var playerInv = em.GetBuffer<InventoryBuffer>(mainInventory);
                    var playerCont = em.GetBuffer<ContainedObjectsBuffer>(mainInventory);
                    for (int s = oldSlots.StartIndex + oldSlots.Count - 1; s >= oldSlots.StartIndex; s--)
                    {
                        if (s < playerCont.Length)
                        {
                            var oldContent = playerCont[s];
                            if (oldContent.objectID != ObjectID.None)
                            {
                                bool returned = false;
                                if (materialSlots.TryGetValue((int)oldContent.objectID, out var chestsWithItem))
                                {
                                    for (int c = 0; c < chestsWithItem.Length && !returned; c++)
                                    {
                                        var slotInfo = chestsWithItem[c];
                                        if (InventoryUtility.TryMove(in shared, mainInventory, s, slotInfo.ChestEntity, slotInfo.SlotIndex, -1, oldContent.amount, false, false))
                                            returned = true;
                                    }
                                }
                                if (!returned && em.HasComponent<LocalTransform>(mainInventory))
                                    EntityUtility.DropNewEntity(ecb, new ContainedObjectsBuffer { objectData = oldContent.objectData, auxDataIndex = oldContent.auxDataIndex },
                                        em.GetComponentData<LocalTransform>(mainInventory).Position, databaseCD.databaseBankBlob, Entity.Null, false);
                            }
                            playerCont.RemoveAt(s);
                        }
                    }
                    for (int b = playerInv.Length - 1; b >= 0; b--)
                    {
                        if (playerInv[b].startIndex >= oldSlots.StartIndex && playerInv[b].startIndex < oldSlots.StartIndex + oldSlots.Count)
                            playerInv.RemoveAt(b);
                    }
                    em.RemoveComponent<TemporaryCraftSlotsCD>(mainInventory);
                }

                var playerInventoryBuffer = em.GetBuffer<InventoryBuffer>(mainInventory);
                var playerContainedBuffer = em.GetBuffer<ContainedObjectsBuffer>(mainInventory);

                int slotsToAdd = requiredList.Length;
                int firstSlotIndex = playerContainedBuffer.Length;
                for (int s = 0; s < slotsToAdd; s++)
                {
                    playerInventoryBuffer.Add(new InventoryBuffer
                    {
                        sizeX = 1,
                        sizeY = 1,
                        extraSize = 0,
                        maxSize = 1,
                        startIndex = firstSlotIndex + s,
                        canOnlyContainOneItemPerSlot = false,
                        objectsGetLockedInPlace = false,
                        cantAddObjectsToInventory = false,
                        extraInventoryCategoryTagsMask = 0,
                        extraInventorySizeSlot = -1
                    });
                    playerContainedBuffer.Add(new ContainedObjectsBuffer());
                }
                em.AddComponentData(mainInventory, new TemporaryCraftSlotsCD { StartIndex = firstSlotIndex, Count = slotsToAdd });

                int currentSlot = firstSlotIndex;
                for (int j = 0; j < requiredList.Length; j++)
                {
                    var needed = requiredList[j];
                    int amountToMove = needed.amount * multiplier;
                    int amountInPlayer = InventoryUtility.GetTotalAmount(
                        shared.containedObjectsBufferLookup, shared.inventoryLookup, databaseCD,
                        mainInventory, needed.objectID);
                    amountToMove -= amountInPlayer;
                    if (amountToMove <= 0) { currentSlot++; continue; }

                    if (materialSlots.TryGetValue((int)needed.objectID, out var chestsWithItem))
                    {
                        for (int c = 0; c < chestsWithItem.Length && amountToMove > 0; c++)
                        {
                            var slotInfo = chestsWithItem[c];
                            var chestBuffer = shared.containedObjectsBufferLookup[slotInfo.ChestEntity];
                            var contained = chestBuffer[slotInfo.SlotIndex];
                            if (contained.objectID != needed.objectID || contained.variation != 0) continue;
                            int moveAmount = math.min(contained.amount, amountToMove);
                            if (InventoryUtility.TryMove(in shared, slotInfo.ChestEntity, slotInfo.SlotIndex, mainInventory, currentSlot, -1, moveAmount, false, false))
                                amountToMove -= moveAmount;
                        }
                    }
                    currentSlot++;
                }

                foreach (var list in materialSlots)
                    list.Value.Dispose();
                materialSlots.Dispose();
                materialTotals.Dispose();
                requiredList.Dispose();
            }

            chestEntities.Dispose();
            chestTransforms.Dispose();
            base.OnUpdate();
        }

        private struct ChestSlot
        {
            public Entity ChestEntity;
            public int SlotIndex;
        }
    }
}