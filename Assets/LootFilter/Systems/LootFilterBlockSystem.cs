using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using Unity.Mathematics;
using LootFilter.Config;

namespace LootFilter.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation | WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(DropLootSystem))]
    [UpdateBefore(typeof(PickUpItemSystem))]
    public partial class LootFilterBlockSystem : PugSimulationSystemBase
    {
        private NativeParallelHashSet<int> _blockedIDs;
        private EntityQuery _playerQuery;
        private Entity _cachedLocalPlayer = Entity.Null;
        private bool _autoPickupApplied;
        private const float BlockRadiusSq = 9f;
        private const int VariationMultiplier = 100000;
        private int _lastKnownVersion = -1;

        public static bool FilterActive { get; set; } = true;
        public static bool BlockAll { get; set; } = false;

        protected override void OnCreate()
        {
            _blockedIDs = new NativeParallelHashSet<int>(5120, Allocator.Persistent);
            _playerQuery = GetEntityQuery(
                ComponentType.ReadOnly<GhostOwner>(),
                ComponentType.ReadOnly<PlayerGhost>()
            );
        }

        protected override void OnDestroy()
        {
            _blockedIDs.Dispose();
        }

        protected override void OnUpdate()
        {
            if (FilterListConfig.Version != _lastKnownVersion)
            {
                _blockedIDs.Clear();
                foreach (int key in FilterListConfig.BlockedIDs)
                    _blockedIDs.Add(key);
                _lastKnownVersion = FilterListConfig.Version;
            }

            if (SystemAPI.TryGetSingleton<NetworkTime>(out var networkTime) && networkTime.IsPartialTick)
                return;

            if (_cachedLocalPlayer == Entity.Null || !EntityManager.Exists(_cachedLocalPlayer))
            {
                _cachedLocalPlayer = FindLocalPlayer();
                _autoPickupApplied = false;
            }

            if (_cachedLocalPlayer == Entity.Null) return;

            if (!_autoPickupApplied)
            {
                if (!EntityManager.HasComponent<AutoPickUpItemCD>(_cachedLocalPlayer))
                {
                    EntityManager.AddComponent<AutoPickUpItemCD>(_cachedLocalPlayer);
                    EntityManager.SetComponentData(_cachedLocalPlayer, new AutoPickUpItemCD { pickupDistance = 1.4f });
                }
                _autoPickupApplied = true;
            }

            if (!EntityManager.HasComponent<LocalTransform>(_cachedLocalPlayer)) return;

            float3 playerPos = EntityManager.GetComponentData<LocalTransform>(_cachedLocalPlayer).Position;

            var blockedIDs = _blockedIDs;
            Entity player = _cachedLocalPlayer;
            bool filterActive = FilterActive;
            bool blockAll = BlockAll;
            const int variationMultiplier = VariationMultiplier;

            Dependency = Entities
                .WithName("LootFilterBlock")
                .WithAll<Simulate>()
                .WithNone<EntityDestroyedCD>()
                .WithReadOnly(blockedIDs)
                .WithBurst()
                .ForEach((ref PickUpItemCD pickUpItem, in DynamicBuffer<ContainedObjectsBuffer> containedObjects, in LocalTransform transform) =>
                {
                    bool shouldBlock = false;
                    if (filterActive)
                    {
                        if (pickUpItem.state != PickUpItemState.None && pickUpItem.state != PickUpItemState.ForcePickUp)
                            return;

                        if (containedObjects.Length == 0) return;
                        if (math.distancesq(playerPos, transform.Position) > BlockRadiusSq) return;

                        int id = (int)containedObjects[0].objectData.objectID;
                        int variation = containedObjects[0].objectData.variation;
                        int key = id * variationMultiplier + variation;
                        if (blockAll || blockedIDs.Contains(key))
                            shouldBlock = true;
                    }

                    if (shouldBlock)
                    {
                        pickUpItem.state = PickUpItemState.BlockPickupUntilReEnterStart;
                        pickUpItem.targetEntity = player;
                        pickUpItem.ignoreRayChecksForPickup = false;
                    }
                    else
                    {
                        if (pickUpItem.state == PickUpItemState.BlockPickupUntilReEnterStart &&
                            pickUpItem.targetEntity == player)
                        {
                            pickUpItem.state = PickUpItemState.None;
                            pickUpItem.targetEntity = Entity.Null;
                            pickUpItem.ignoreRayChecksForPickup = false;
                        }
                    }
                }).ScheduleParallel(Dependency);
        }

        private Entity FindLocalPlayer()
        {
            if (!SystemAPI.TryGetSingleton<NetworkId>(out var networkId)) return Entity.Null;

            var entities = _playerQuery.ToEntityArray(Allocator.Temp);
            var ghostOwners = _playerQuery.ToComponentDataArray<GhostOwner>(Allocator.Temp);
            Entity result = Entity.Null;
            for (int i = 0; i < entities.Length; i++)
            {
                if (ghostOwners[i].NetworkId == networkId.Value)
                {
                    result = entities[i];
                    break;
                }
            }
            entities.Dispose();
            ghostOwners.Dispose();
            return result;
        }
    }
}