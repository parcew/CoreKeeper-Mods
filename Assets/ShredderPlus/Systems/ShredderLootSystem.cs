using ShredderPlus.Components;
using ShredderPlus.Loot;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

namespace ShredderPlus.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup), OrderFirst = true)]
    [UpdateBefore(typeof(PickUpItemSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [BurstCompile]
    public partial class ShredderFinalSystem : PugSimulationSystemBase
    {
        private NativeHashMap<int, BlobAssetReference<BlobArray<LootOptionBlittable>>> _markerOptions;
        private NativeHashMap<int, float> _markerTotalWeight;
        private NativeHashMap<int, int> _maxDurabilityCache;
        private bool _initialized;

        protected override void OnCreate()
        {
            RequireForUpdate<PickUpItemCD>();
            base.OnCreate();
        }

        protected override void OnStartRunning()
        {
            if (_initialized) return;
            _initialized = true;

            var em = World.EntityManager;
            EntityQuery dbQuery = em.CreateEntityQuery(ComponentType.ReadOnly<PugDatabase.DatabaseBankCD>());
            if (!dbQuery.TryGetSingleton<PugDatabase.DatabaseBankCD>(out var dbBank))
            {
                dbQuery.Dispose();
                _initialized = false;
                return;
            }
            var bankBlob = dbBank.databaseBankBlob;
            var definitions = DynamicLoot.Definitions;
            int count = definitions.Length;

            _markerOptions = new NativeHashMap<int, BlobAssetReference<BlobArray<LootOptionBlittable>>>(count, Allocator.Persistent);
            _markerTotalWeight = new NativeHashMap<int, float>(count, Allocator.Persistent);
            _maxDurabilityCache = new NativeHashMap<int, int>(count * 4, Allocator.Persistent);

            for (int i = 0; i < count; i++)
            {
                var (markerID, options) = definitions[i];
                float totalWeight = 0f;
                var blittableOptions = new LootOptionBlittable[options.Length];

                for (int j = 0; j < options.Length; j++)
                {
                    var opt = options[j];
                    totalWeight += opt.weight;
                    blittableOptions[j] = new LootOptionBlittable
                    {
                        objectID = (int)opt.objectID,
                        minAmount = opt.minAmount,
                        maxAmount = opt.maxAmount,
                        variation = opt.variation ?? -1,
                        useMaxDurability = opt.useMaxDurability ? 1 : 0,
                        weight = opt.weight
                    };

                    if (opt.useMaxDurability && !_maxDurabilityCache.ContainsKey((int)opt.objectID))
                    {
                        Entity prefab = PugDatabase.GetPrimaryPrefabEntity(opt.objectID, bankBlob, 0);
                        if (prefab != Entity.Null && em.HasComponent<DurabilityCD>(prefab))
                            _maxDurabilityCache.TryAdd((int)opt.objectID, em.GetComponentData<DurabilityCD>(prefab).maxDurability);
                        else
                            _maxDurabilityCache.TryAdd((int)opt.objectID, opt.maxAmount);
                    }
                }

                var builder = new BlobBuilder(Allocator.Temp);
                ref var root = ref builder.ConstructRoot<BlobArray<LootOptionBlittable>>();
                var arr = builder.Allocate(ref root, blittableOptions.Length);
                for (int j = 0; j < blittableOptions.Length; j++)
                    arr[j] = blittableOptions[j];
                var blob = builder.CreateBlobAssetReference<BlobArray<LootOptionBlittable>>(Allocator.Persistent);
                builder.Dispose();

                _markerOptions.TryAdd((int)markerID, blob);
                _markerTotalWeight.TryAdd((int)markerID, totalWeight);
            }
            dbQuery.Dispose();
        }

        protected override void OnDestroy()
        {
            if (_markerOptions.IsCreated)
            {
                foreach (var kv in _markerOptions)
                    if (kv.Value.IsCreated) kv.Value.Dispose();
                _markerOptions.Dispose();
            }
            if (_markerTotalWeight.IsCreated) _markerTotalWeight.Dispose();
            if (_maxDurabilityCache.IsCreated) _maxDurabilityCache.Dispose();
        }

        protected override void OnUpdate()
        {
            if (!_initialized) return;

            var ecb = new EntityCommandBuffer(Allocator.TempJob);
            var ecbWriter = ecb.AsParallelWriter();
            var markerOptions = _markerOptions;
            var markerWeights = _markerTotalWeight;
            var durabilityCache = _maxDurabilityCache;
            var baseSeed = (uint)System.Environment.TickCount;

            var jobHandle = Entities
                .WithAll<PickUpItemCD>()
                .WithNone<LootReplacedTag>()
                .ForEach((Entity entity, int entityInQueryIndex, ref PickUpItemCD pickUpCD, ref DynamicBuffer<ContainedObjectsBuffer> container) =>
                {
                    if (container.Length == 0) return;
                    int markerId = (int)container[0].objectID;
                    if (!markerOptions.TryGetValue(markerId, out var blobRef)) return;
                    if (!markerWeights.TryGetValue(markerId, out float totalWeight)) return;

                    ref var options = ref blobRef.Value;
                    if (options.Length == 0) return;

                    uint seed = math.hash(new uint2(baseSeed, (uint)entity.Index));
                    if (seed == 0) seed = 1;
                    var chosen = SelectLootOption(ref options, totalWeight, ref seed);
                    if (chosen.objectID == 0) return;

                    int amount;
                    if (chosen.useMaxDurability != 0)
                        amount = durabilityCache.TryGetValue(chosen.objectID, out var dur) ? dur : chosen.maxAmount;
                    else
                    {
                        int range = chosen.maxAmount - chosen.minAmount + 1;
                        amount = (int)(seed % (uint)range) + chosen.minAmount;
                    }

                    container[0] = new ContainedObjectsBuffer
                    {
                        objectData = new ObjectDataCD
                        {
                            objectID = (ObjectID)chosen.objectID,
                            amount = (short)amount,
                            variation = chosen.variation >= 0 ? chosen.variation : 0
                        }
                    };

                    pickUpCD.state = PickUpItemState.None;
                    pickUpCD.targetEntity = Entity.Null;
                    ecbWriter.AddComponent<LootReplacedTag>(entityInQueryIndex, entity);
                })
                .WithName("ShredderFinal_Replace")
                .WithBurst()
                .ScheduleParallel(Dependency);

            jobHandle.Complete();
            ecb.Playback(EntityManager);
            ecb.Dispose();
        }

        private static LootOptionBlittable SelectLootOption(ref BlobArray<LootOptionBlittable> options, float totalWeight, ref uint seed)
        {
            if (options.Length == 0) return default;
            if (totalWeight <= 0f)
            {
                int idx = (int)(seed % (uint)options.Length);
                seed = (seed * 1103515245 + 12345) & 0x7FFFFFFF;
                return options[idx];
            }

            var rng = new Random(seed);
            float roll = rng.NextFloat(0f, totalWeight);
            float accum = 0f;
            for (int i = 0; i < options.Length; i++)
            {
                accum += options[i].weight;
                if (roll <= accum)
                {
                    seed = rng.state;
                    return options[i];
                }
            }
            return options[options.Length - 1];
        }
    }
}