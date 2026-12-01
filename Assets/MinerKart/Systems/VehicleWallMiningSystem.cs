using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using PlayerState;
using Pug.UnityExtensions;

namespace MinerKart.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(TileDamageSystem))]
    public partial class VehicleWallMiningSystem : PugSimulationSystemBase
    {
        private EntityQuery vehicleAttackQuery;

        protected override void OnCreate()
        {
            vehicleAttackQuery = GetEntityQuery(
                ComponentType.ReadOnly<VehicleRidingStateCD>(),
                ComponentType.ReadOnly<PlayerMovementCD>(),
                ComponentType.ReadOnly<LocalTransform>(),
                ComponentType.ReadOnly<EffectiveVelocityCD>(),
                ComponentType.ReadOnly<ControllingOtherEntityCD>()
            );
            RequireForUpdate(vehicleAttackQuery);
        }

        protected override void OnUpdate()
        {
            Entity tileDamageBufferEntity = SystemAPI.GetSingletonEntity<TileDamageBuffer>();
            BufferLookup<TileDamageBuffer> tileDamageBufferLookup = SystemAPI.GetBufferLookup<TileDamageBuffer>(false);
            ComponentLookup<VehicleCD> vehicleLookup = SystemAPI.GetComponentLookup<VehicleCD>(true);
            NetworkTick serverTick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;

            Dependency = new VehicleMineJob
            {
                tileDamageBufferEntity = tileDamageBufferEntity,
                tileDamageBufferLookup = tileDamageBufferLookup,
                vehicleLookup = vehicleLookup,
                serverTick = serverTick
            }.Schedule(vehicleAttackQuery, Dependency);
        }

        [BurstCompile]
        private partial struct VehicleMineJob : IJobEntity
        {
            [ReadOnly] public Entity tileDamageBufferEntity;
            [NativeDisableParallelForRestriction]
            public BufferLookup<TileDamageBuffer> tileDamageBufferLookup;
            [ReadOnly] public ComponentLookup<VehicleCD> vehicleLookup;
            [ReadOnly] public NetworkTick serverTick;

            public void Execute(in VehicleRidingStateCD ridingState,
                                in PlayerMovementCD movement,
                                in LocalTransform transform,
                                in EffectiveVelocityCD effectiveVelocity,
                                in ControllingOtherEntityCD controllingOtherEntity,
                                Entity entity)
            {
                Entity controlledEntity = controllingOtherEntity.controlledEntity;
                if (controlledEntity == Entity.Null || !vehicleLookup.HasComponent(controlledEntity))
                    return;

                bool attackReady = !ridingState.attackDestructiblesTimer.isRunning ||
                                   ridingState.attackDestructiblesTimer.IsTimerElapsed(serverTick);
                bool movingFast = math.length(effectiveVelocity.Value) > 1f;

                if (attackReady && movingFast)
                {
                    float3 direction = math.normalizesafe(movement.targetMovementVelocity.ToFloat3(), new float3(0, 0, 1));
                    float3 hitPoint = transform.Position + direction * 0.7f;
                    int2 centerTile = new int2((int)math.round(hitPoint.x), (int)math.round(hitPoint.z));

                    DynamicBuffer<TileDamageBuffer> buffer = tileDamageBufferLookup[tileDamageBufferEntity];

                    for (int dx = -1; dx <= 1; dx++)
                    {
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            int2 tilePos = centerTile + new int2(dx, dy);
                            buffer.Add(new TileDamageBuffer
                            {
                                position = tilePos,
                                damage = 99999999,
                                causedByEntity = entity,
                                skipWallAndRootsLootDropOnDestroy = false,
                                canHitGround = false,
                                canHitLowColliders = true,
                                dontHitWalkableTiles = true,
                                dontHitBridges = true,
                                dontHitGroundSlime = false,
                                dontPlayDamageTileEffect = false,
                                bypassDamageReduction = true,
                                bypassMaxDamagePerHit = true,
                                pullAnyLootToPlayer = true,
                                damagedByExplosion = false
                            });
                        }
                    }
                }
            }
        }
    }
}