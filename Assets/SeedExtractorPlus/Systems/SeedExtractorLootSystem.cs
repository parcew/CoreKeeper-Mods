using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using SeedExtractorPlus.Blobs;
using SeedExtractorPlus.Components;
using SeedExtractorPlus.Loot;

namespace SeedExtractorPlus.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup), OrderFirst = true)]
    [UpdateBefore(typeof(PickUpItemSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [BurstCompile]
    public partial class SeedExtractorLootSystem : PugSimulationSystemBase
    {
        private struct MarkerLootDefinition
        {
            public BlobAssetReference<WeightedLootBlob> blob;
        }

        private NativeArray<MarkerLootDefinition> markerDefinitions;
        private NativeHashMap<int, int> markerIndexMap;
        private bool initialized;

        protected override void OnCreate()
        {
            NeedDatabase();
            RequireForUpdate(GetEntityQuery(
                ComponentType.ReadOnly<PickUpItemCD>(),
                ComponentType.ReadOnly<ContainedObjectsBuffer>()
            ));
            base.OnCreate();
        }

        protected override void OnStartRunning()
        {
            if (initialized) return;

            var em = World.EntityManager;
            EntityQuery dbQuery = em.CreateEntityQuery(ComponentType.ReadOnly<PugDatabase.DatabaseBankCD>());

            if (!dbQuery.TryGetSingleton<PugDatabase.DatabaseBankCD>(out var dbBank))
            {
                dbQuery.Dispose();
                return;
            }

            initialized = true;
            var definitions = DynamicLoot.Definitions;
            int count = definitions.Length;

            markerDefinitions = new NativeArray<MarkerLootDefinition>(count, Allocator.Persistent);
            markerIndexMap = new NativeHashMap<int, int>(count, Allocator.Persistent);

            for (int i = 0; i < count; i++)
            {
                var (markerID, weightedItems) = definitions[i];
                int totalWeight = 0;
                var cumulative = new NativeList<int>(weightedItems.Length, Allocator.Temp);

                for (int j = 0; j < weightedItems.Length; j++)
                {
                    totalWeight += weightedItems[j].weight;
                    cumulative.Add(totalWeight);
                }

                using var builder = new BlobBuilder(Allocator.Temp);
                ref var root = ref builder.ConstructRoot<WeightedLootBlob>();
                root.TotalWeight = totalWeight;
                var cumulArr = builder.Allocate(ref root.CumulativeWeights, cumulative.Length);
                var entriesArr = builder.Allocate(ref root.Entries, cumulative.Length);

                for (int j = 0; j < cumulative.Length; j++)
                {
                    cumulArr[j] = cumulative[j];
                    entriesArr[j] = new WeightedLootEntry
                    {
                        ObjectID = (int)weightedItems[j].id
                    };
                }

                var blob = builder.CreateBlobAssetReference<WeightedLootBlob>(Allocator.Persistent);
                cumulative.Dispose();

                markerDefinitions[i] = new MarkerLootDefinition
                {
                    blob = blob
                };
                markerIndexMap.Add((int)markerID, i);
            }

            dbQuery.Dispose();
        }

        protected override void OnDestroy()
        {
            if (markerDefinitions.IsCreated)
            {
                for (int i = 0; i < markerDefinitions.Length; i++)
                {
                    if (markerDefinitions[i].blob.IsCreated)
                        markerDefinitions[i].blob.Dispose();
                }
                markerDefinitions.Dispose();
            }

            if (markerIndexMap.IsCreated) markerIndexMap.Dispose();
            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            if (!initialized || !markerDefinitions.IsCreated) return;

            var ecb = new EntityCommandBuffer(Allocator.TempJob);
            var ecbWriter = ecb.AsParallelWriter();
            var definitionsRef = markerDefinitions;
            var indexMapRef = markerIndexMap;
            var baseSeed = (uint)System.Environment.TickCount;

            var jobHandle = Entities
                .WithAll<PickUpItemCD, ContainedObjectsBuffer>()
                .WithNone<LootReplacedTag>()
                .ForEach((Entity entity, int entityInQueryIndex, ref PickUpItemCD pickUpCD, ref DynamicBuffer<ContainedObjectsBuffer> container) =>
                {
                    if (container.Length == 0) return;
                    var item = container[0];

                    if (!indexMapRef.TryGetValue((int)item.objectID, out int idx)) return;

                    pickUpCD.state = PickUpItemState.None;
                    pickUpCD.targetEntity = Entity.Null;

                    var def = definitionsRef[idx];
                    ref var blob = ref def.blob.Value;

                    uint seed = math.hash(new uint2(baseSeed, (uint)entity.Index));
                    if (seed == 0) seed = 1;
                    int roll = (int)(seed % (uint)blob.TotalWeight);

                    ref var cumul = ref blob.CumulativeWeights;
                    int idxLoot = 0;
                    int low = 0, high = cumul.Length - 1;

                    while (low <= high)
                    {
                        int mid = (low + high) >> 1;
                        if (cumul[mid] <= roll)
                            low = mid + 1;
                        else
                        {
                            idxLoot = mid;
                            high = mid - 1;
                        }
                    }

                    var chosen = blob.Entries[idxLoot];

                    container[0] = new ContainedObjectsBuffer
                    {
                        objectData = new ObjectDataCD
                        {
                            objectID = (ObjectID)chosen.ObjectID,
                            amount = 1,
                            variation = 0
                        }
                    };

                    pickUpCD.state = PickUpItemState.None;
                    pickUpCD.targetEntity = Entity.Null;
                    ecbWriter.AddComponent<LootReplacedTag>(entityInQueryIndex, entity);
                })
                .WithName("SeedExtractorLoot_Replace")
                .WithBurst()
                .ScheduleParallel(Dependency);

            jobHandle.Complete();
            ecb.Playback(EntityManager);
            ecb.Dispose();
        }
    }
}