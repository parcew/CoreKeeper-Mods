using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Inventory;
using Pug.Automation;
using Pug.UnityExtensions;
using MasterFilter.Components;
using MasterFilter.Utilities;

namespace MasterFilter.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(PugAutomationSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class MultiFilterAutomationSystem : PugSimulationSystemBase
    {
        private EntityQuery _buildingsQuery;
        private EntityQuery _moveesQuery;
        private EntityQuery _automationStoragesQuery;

        protected override void OnCreate()
        {
            _buildingsQuery = GetEntityQuery(
                typeof(ObjectFilteringCD),
                typeof(MultiFilterCD),
                typeof(SmallEntityRefBuffer)
            );

            _moveesQuery = GetEntityQuery(
                typeof(MoveeCD),
                typeof(BigEntityRefCD)
            );

            _automationStoragesQuery = GetEntityQuery(
                typeof(PugAutomationCD),
                typeof(SmallEntityRefBuffer),
                typeof(ContainedObjectsBuffer)
            );
        }

        protected override void OnUpdate()
        {
            if (_buildingsQuery.IsEmptyIgnoreFilter) return;

            if (SystemAPI.Time.DeltaTime == 0f) return;
            var worldInfo = SystemAPI.GetSingleton<WorldInfoCD>();
            if (worldInfo.simulationDisabled) return;

            var buildings = _buildingsQuery.ToEntityArray(Allocator.Temp);
            var multiLookup = GetComponentLookup<MultiFilterCD>(true);
            var smallRefsLookup = GetBufferLookup<SmallEntityRefBuffer>(true);
            var moverLookup = GetComponentLookup<MoverCD>(true);
            var timerLookup = GetComponentLookup<MoverTimerCD>(false);
            var enabledLookup = GetComponentLookup<EnabledMoverFromSharedStateCD>(false);
            var containedLookup = GetBufferLookup<ContainedObjectsBuffer>(false);
            var tagLookup = GetComponentLookup<ObjectCategoryTagsCD>(true);
            var syncedMoverLookup = GetComponentLookup<PugAutomationEnabledMoverSyncedCD>(false);
            var databaseBank = SystemAPI.GetSingleton<PugDatabase.DatabaseBankCD>();
            var craftingLookup = GetComponentLookup<CraftingCD>(true);
            var automatedPlantableSeedLookup = GetComponentLookup<AutomatedPlantableSeedCD>(true);
            var inventorySlotRequirementBufferLookup = GetBufferLookup<InventorySlotRequirementBuffer>(true);
            var overrideLegendaryLookup = GetComponentLookup<OverrideLegendaryForSlotRequirementsCD>(true);
            var moversWithSharedStateLookup = GetBufferLookup<MoversWithSharedStateBuffer>(true);
            var moverOrchestratorLookup = GetComponentLookup<MoverOrchestratorCD>(false);

            bool hasAnyAdditionalFilter = false;
            for (int i = 0; i < buildings.Length; i++)
            {
                var multi = multiLookup[buildings[i]];
                if (MultiFilterLogic.HasAdditionalFilters(multi))
                {
                    hasAnyAdditionalFilter = true;
                    break;
                }
            }

            if (!hasAnyAdditionalFilter)
            {
                buildings.Dispose();
                return;
            }

            var moveeEntities = _moveesQuery.ToEntityArray(Allocator.Temp);
            var moveesAtPosition = new NativeParallelMultiHashMap<int2, Entity>(moveeEntities.Length, Allocator.Temp);

            for (int i = 0; i < moveeEntities.Length; i++)
            {
                Entity moveeEntity = moveeEntities[i];
                MoveeCD moveeCD = EntityManager.GetComponentData<MoveeCD>(moveeEntity);
                int2 tile = moveeCD.position.RoundToInt2();
                moveesAtPosition.Add(tile, moveeEntity);
            }

            var storageEntities = _automationStoragesQuery.ToEntityArray(Allocator.Temp);
            var storageAtPosition = new NativeParallelHashMap<int2, Entity>(storageEntities.Length, Allocator.Temp);
            var storageLookup = GetComponentLookup<StorageCD>(true);

            for (int i = 0; i < storageEntities.Length; i++)
            {
                Entity entity = storageEntities[i];
                PugAutomationCD automationCD = EntityManager.GetComponentData<PugAutomationCD>(entity);
                if ((automationCD.type & AutomationType.Storage) == AutomationType.None)
                    continue;

                DynamicBuffer<ContainedObjectsBuffer> containedBuffer = EntityManager.GetBuffer<ContainedObjectsBuffer>(entity);
                bool hasAnyItem = false;
                for (int j = 0; j < containedBuffer.Length; j++)
                {
                    if (containedBuffer[j].objectData.objectID != ObjectID.None)
                    {
                        hasAnyItem = true;
                        break;
                    }
                }
                if (!hasAnyItem)
                    continue;

                DynamicBuffer<SmallEntityRefBuffer> smallRefs = EntityManager.GetBuffer<SmallEntityRefBuffer>(entity);
                for (int j = 0; j < smallRefs.Length; j++)
                {
                    Entity childEntity = smallRefs[j].Value;
                    if (storageLookup.TryGetComponent(childEntity, out var storageCD))
                    {
                        storageAtPosition.TryAdd(storageCD.position, storageCD.inventoryEntity);
                    }
                }
            }

            foreach (var building in buildings)
            {
                var multi = multiLookup[building];
                if (!MultiFilterLogic.HasAdditionalFilters(multi))
                    continue;

                ObjectFilteringCD vanilla = new ObjectFilteringCD
                {
                    filterType = multi.filterType0,
                    filterObject = multi.filterObject0,
                    filterVariation = multi.filterVariation0
                };

                var smallRefs = smallRefsLookup[building];

                for (int m = 0; m < smallRefs.Length; m++)
                {
                    Entity moverEntity = smallRefs[m].Value;
                    if (!moverLookup.HasComponent(moverEntity))
                        continue;

                    if (!enabledLookup.HasComponent(moverEntity) || !enabledLookup.IsComponentEnabled(moverEntity))
                        continue;

                    if (!timerLookup.HasComponent(moverEntity))
                        continue;

                    var timer = timerLookup[moverEntity];
                    if (timer.timer >= 0)
                        continue;

                    var mover = moverLookup[moverEntity];
                    if (mover.inventoryEntity == Entity.Null)
                        continue;

                    if (!containedLookup.TryGetBuffer(mover.inventoryEntity, out var invBuffer) || invBuffer.Length == 0)
                        continue;

                    if (invBuffer[0].objectData.objectID != ObjectID.None)
                        continue;

                    int2 startPos = mover.start;

                    Entity sourceEntity = Entity.Null;
                    ContainedObjectsBuffer chosenObject = default;

                    NativeParallelMultiHashMapIterator<int2> iterator;
                    Entity candidateMovee;
                    if (moveesAtPosition.TryGetFirstValue(startPos, out candidateMovee, out iterator))
                    {
                        do
                        {
                            BigEntityRefCD bigRef = EntityManager.GetComponentData<BigEntityRefCD>(candidateMovee);
                            Entity bigEntity = bigRef.Value;

                            if (!containedLookup.TryGetBuffer(bigEntity, out var buffer) || buffer.Length == 0)
                                continue;

                            var obj = buffer[0];
                            if (obj.objectID == ObjectID.None)
                                continue;

                            if (!MultiFilterLogic.PassesAllFilters(obj.objectID, obj.variation, vanilla, multi, tagLookup, databaseBank))
                                continue;

                            sourceEntity = bigEntity;
                            chosenObject = obj;
                            break;
                        }
                        while (moveesAtPosition.TryGetNextValue(out candidateMovee, ref iterator));
                    }

                    if (sourceEntity == Entity.Null && mover.allowPickupFromInventories)
                    {
                        if (storageAtPosition.TryGetValue(startPos, out Entity storageInventoryEntity))
                        {
                            if (containedLookup.TryGetBuffer(storageInventoryEntity, out var buffer))
                            {
                                for (int i = 0; i < buffer.Length; i++)
                                {
                                    if (buffer[i].objectID != ObjectID.None &&
                                        MultiFilterLogic.PassesAllFilters(buffer[i].objectID, buffer[i].variation, vanilla, multi, tagLookup, databaseBank))
                                    {
                                        sourceEntity = storageInventoryEntity;
                                        chosenObject = buffer[i];
                                        break;
                                    }
                                }
                            }
                        }
                    }

                    if (sourceEntity == Entity.Null)
                        continue;

                    var tempFilter = new MoverFilterCD
                    {
                        filterType = FilterType.Whitelist,
                        filterObject = chosenObject.objectID,
                        filterVariation = chosenObject.variation,
                        filterCategory = ObjectCategoryTag.None
                    };

                    bool pickupSuccess = InventoryUtility.AutomatedPickup(
                        sourceEntity,
                        mover.inventoryEntity,
                        in mover,
                        in tempFilter,
                        false,
                        containedLookup,
                        craftingLookup,
                        tagLookup,
                        automatedPlantableSeedLookup,
                        inventorySlotRequirementBufferLookup,
                        overrideLegendaryLookup,
                        default,
                        databaseBank,
                        default
                    );

                    if (!pickupSuccess)
                        continue;

                    timer.timer = mover.moveTime;
                    timerLookup[moverEntity] = timer;

                    if (mover.moverOrchestratorEntity != Entity.Null &&
                        moversWithSharedStateLookup.HasBuffer(mover.moverOrchestratorEntity) &&
                        moverOrchestratorLookup.HasComponent(mover.moverOrchestratorEntity))
                    {
                        var sharedMovers = moversWithSharedStateLookup[mover.moverOrchestratorEntity];
                        for (int i = 0; i < sharedMovers.Length; i++)
                        {
                            Entity sharedMoverEntity = sharedMovers[i].moverEntity;
                            if (sharedMoverEntity != moverEntity &&
                                enabledLookup.HasComponent(sharedMoverEntity))
                            {
                                enabledLookup.SetComponentEnabled(sharedMoverEntity, false);
                            }
                        }

                        var orchestrator = moverOrchestratorLookup[mover.moverOrchestratorEntity];
                        orchestrator.enabledMoverIndex = mover.indexInOrchestrator;
                        orchestrator.nextMoverCycleIncrement = 1;
                        moverOrchestratorLookup[mover.moverOrchestratorEntity] = orchestrator;
                    }

                    if (syncedMoverLookup.HasComponent(building))
                    {
                        var synced = syncedMoverLookup[building];
                        synced.moveVector = mover.stop - mover.start;
                        synced.moverIndex = (sbyte)mover.indexInOrchestrator;
                        syncedMoverLookup[building] = synced;
                    }
                }
            }

            buildings.Dispose();
            moveeEntities.Dispose();
            moveesAtPosition.Dispose();
            storageEntities.Dispose();
            storageAtPosition.Dispose();
        }
    }
}