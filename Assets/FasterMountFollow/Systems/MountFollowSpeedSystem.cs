using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace FasterMountFollow.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation, WorldSystemFilterFlags.Default)]
    [UpdateInGroup(typeof(StateUpdateGroup))]
    [UpdateBefore(typeof(ChaseStateSystem))]
    [BurstCompile]
    public partial class MountFollowSpeedSystem : PugSimulationSystemBase
    {
        public const float FarMultiplier = 15.0f;
        public const float NearMultiplier = 2.0f;
        public const float FarDistanceSq = 64.0f;
        public const float NearDistanceSq = 4.0f;

        protected override void OnUpdate()
        {
            ComponentLookup<LocalTransform> transformLookup = GetComponentLookup<LocalTransform>(true);

            Entities
                .WithAll<MountCommandStateCD, MovementSpeedCD>()
                .WithBurst()
                .ForEach((ref MovementSpeedCD speed,
                          in MountCommandStateCD mountState,
                          in ChaseStateCD chaseState,
                          in LocalTransform mountTransform) =>
                {
                    if (mountState.commandedMountState != CommandedMountState.Follow)
                    {
                        return;
                    }

                    float multiplier = FarMultiplier;

                    if (chaseState.targetEntity != Entity.Null
                        && transformLookup.HasComponent(chaseState.targetEntity))
                    {
                        float3 delta = transformLookup[chaseState.targetEntity].Position - mountTransform.Position;
                        float distSq = math.lengthsq(delta);

                        float t = math.saturate(math.unlerp(FarDistanceSq, NearDistanceSq, distSq));
                        multiplier = math.lerp(FarMultiplier, NearMultiplier, t);
                    }

                    speed.speed *= multiplier;
                })
                .Schedule();
        }
    }
}