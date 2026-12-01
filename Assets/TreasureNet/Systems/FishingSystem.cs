using System;
using Unity.Entities;
using Unity.Collections;
using Pug.Automation;
using TreasureNet.Loot;
using TreasureNet.Blobs;
using TreasureNet.Data;
using TreasureNet.Components;

namespace TreasureNet.Systems
{
    [UpdateInGroup(typeof(PugAutomationFinishCraftingSystemGroup))]
    [UpdateAfter(typeof(PugAutomationFishingSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class FishingSystem : PugSimulationSystemBase
    {
        private NativeArray<int> _fishExclusionList;
        private BlobAssetReference<LootTableBlob> _valuableBlob;
        private BlobAssetReference<LootTableBlob> _seasonBlob;
        private Season _lastSeason;

        private BufferLookup<CraftingTimerSlotBuffer> _craftingTimerLookup;
        private BufferLookup<ContainedObjectsBuffer> _containerLookup;
        private ComponentLookup<RandomCD> _randomLookup;

        protected override void OnCreate()
        {
            base.OnCreate();
            NeedDatabase();
            NeedLootBank();
            RequireForUpdate<FisherCD>();
            AllowToRunBeforeInit();

            _craftingTimerLookup = GetBufferLookup<CraftingTimerSlotBuffer>(false);
            _containerLookup = GetBufferLookup<ContainedObjectsBuffer>(false);
            _randomLookup = GetComponentLookup<RandomCD>(false);

            _seasonBlob = BlobAssetReference<LootTableBlob>.Null;
        }

        protected override void OnStartRunning()
        {
            base.OnStartRunning();
            _fishExclusionList = FishingDataBuilder.BuildFishExclusionList(this.database, EntityManager);
            _valuableBlob = FishingDataBuilder.BuildValuableBlob(this.database, EntityManager);
            UpdateSeasonBlob();
        }

        protected override void OnDestroy()
        {
            if (_fishExclusionList.IsCreated) _fishExclusionList.Dispose();
            if (_valuableBlob.IsCreated) _valuableBlob.Dispose();
            if (_seasonBlob.IsCreated) _seasonBlob.Dispose();
            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            if (!this.database.IsCreated || !this.lootBank.IsCreated) return;

            var currentSeason = Manager.prefs.season;
            if (currentSeason != _lastSeason)
            {
                _lastSeason = currentSeason;
                if (_seasonBlob.IsCreated) _seasonBlob.Dispose();
                _seasonBlob = FishingDataBuilder.BuildSeasonBlob(currentSeason);
            }

            var removalEcb = new EntityCommandBuffer(Allocator.Temp);
            foreach (var (_, bigRef, slotRef, entity) in
                     SystemAPI.Query<RefRO<TreasureNetProcessedTag>, RefRO<BigEntityRefCD>, RefRO<CrafterForSlotCD>>()
                         .WithAll<FisherCD>()
                         .WithEntityAccess())
            {
                var fishEntity = bigRef.ValueRO.Value;
                if (!_craftingTimerLookup.HasBuffer(fishEntity)) continue;

                var timerBuf = _craftingTimerLookup[fishEntity];
                if (slotRef.ValueRO.slotIndex < timerBuf.Length && timerBuf[slotRef.ValueRO.slotIndex].timeLeftToCraft > 0f)
                    removalEcb.RemoveComponent<TreasureNetProcessedTag>(entity);
            }
            removalEcb.Playback(EntityManager);
            removalEcb.Dispose();

            _craftingTimerLookup.Update(ref CheckedStateRef);
            _containerLookup.Update(ref CheckedStateRef);
            _randomLookup.Update(ref CheckedStateRef);

            var fishIds = _fishExclusionList;
            var valBlob = _valuableBlob;
            var seasBlob = _seasonBlob;
            var treasureBlob = LootTableTreasure.CurrentBlob;
            var bankBlob = this.lootBank;
            var dbBank = this.database;
            var enableFish = SettingsSyncSystem.EnableFish;
            var enableKelp = SettingsSyncSystem.EnableKelp;
            var enableTreasure = SettingsSyncSystem.EnableTreasure;
            var enableNormal = SettingsSyncSystem.EnableNormalLoot;

            var cacheSystem = World.GetExistingSystemManaged<FishingSpotCacheSystem>();
            var lootMapRO = cacheSystem.LootTableMap.AsReadOnly();

            var ecb = CreateCommandBuffer().AsParallelWriter();
            var craftingLookup = _craftingTimerLookup;
            var containerLookup = _containerLookup;
            var randomLookup = _randomLookup;

            Entities
                .WithAll<FisherCD, BigEntityRefCD, CrafterForSlotCD>()
                .WithNone<TreasureNetProcessedTag>()
                .WithReadOnly(fishIds)
                .WithReadOnly(lootMapRO)
                .ForEach((Entity entity, int entityInQueryIndex,
                    in BigEntityRefCD bigRef, in CrafterForSlotCD slotRef) =>
                {
                    Entity fishEntity = bigRef.Value;
                    int slotIndex = slotRef.slotIndex;

                    if (!craftingLookup.HasBuffer(fishEntity)) return;
                    var timerBuf = craftingLookup[fishEntity];
                    if (slotIndex >= timerBuf.Length) return;

                    if (!containerLookup.HasBuffer(fishEntity)) return;
                    var containerBuf = containerLookup[fishEntity];
                    if (slotIndex >= containerBuf.Length) return;

                    var slot = containerBuf[slotIndex];
                    if (slot.objectID == ObjectID.None) return;

                    if (fishIds.BinarySearch((int)slot.objectID) < 0) return;

                    var randomRef = randomLookup.GetRefRWOptional(fishEntity);
                    if (!randomRef.IsValid) return;
                    ref var random = ref randomRef.ValueRW.Value;

                    float roll = random.NextFloat();
                    int lootType = LootResolver.RollLootType(roll, enableFish, enableNormal, enableKelp, enableTreasure);

                    switch (lootType)
                    {
                        case 1:
                            if (lootMapRO.TryGetValue(fishEntity, out LootTableID rawTableId))
                            {
                                LootTableID tableId = (LootTableID)((int)rawTableId & 0x7FFFFFFF);
                                bool forceNoFilter = ((int)rawTableId & 0x80000000) != 0;

                                if (LootResolver.TryPickNormalLoot(bankBlob, tableId, ref random, fishIds, out ObjectID normalId, out int amt) && normalId != ObjectID.None)
                                {
                                    slot.objectData.objectID = normalId;
                                    slot.objectData.amount = forceNoFilter ? amt : LootResolver.GetAmountForLoot(normalId, amt, dbBank);
                                    slot.objectData.variation = 0;
                                }
                                else
                                {
                                    slot.objectData.objectID = ObjectID.AncientCoin;
                                    slot.objectData.amount = 1;
                                    slot.objectData.variation = 0;
                                }
                            }
                            break;
                        case 2:
                            slot.objectData.objectID = ObjectID.WaterKelp;
                            slot.objectData.amount = random.NextInt(1, 3);
                            slot.objectData.variation = 0;
                            break;
                        case 3:
                            {
                                bool useSeason = seasBlob.IsCreated && random.NextFloat() < 0.5f;
                                var blob = useSeason ? seasBlob : treasureBlob;
                                if (LootResolver.TryPickFromBlob(blob, ref random, out LootItem item))
                                {
                                    slot.objectData.objectID = item.id;
                                    slot.objectData.amount = random.NextInt(item.minAmount, item.maxAmount + 1);
                                    slot.objectData.variation = 0;
                                }
                                break;
                            }
                        case 4:
                            if (valBlob.IsCreated)
                            {
                                ref var b = ref valBlob.Value;
                                int idx = random.NextInt(b.items.Length);
                                var chosen = b.items[idx];
                                slot.objectData.objectID = chosen.id;
                                slot.objectData.amount = 1;
                                slot.objectData.variation = 0;
                            }
                            break;
                    }

                    containerBuf[slotIndex] = slot;
                    ecb.AddComponent<TreasureNetProcessedTag>(entityInQueryIndex, entity);
                })
                .WithBurst()
                .Schedule();
        }

        private void UpdateSeasonBlob()
        {
            _lastSeason = Manager.prefs.season;
            if (_seasonBlob.IsCreated) _seasonBlob.Dispose();
            _seasonBlob = FishingDataBuilder.BuildSeasonBlob(_lastSeason);
        }
    }
}