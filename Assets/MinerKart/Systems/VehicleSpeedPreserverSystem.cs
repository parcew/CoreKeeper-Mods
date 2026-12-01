using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using PlayerState;
using Pug.UnityExtensions;

namespace MinerKart.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(BeforePredictedFixedStepSimulationSystemGroup))]
    [UpdateAfter(typeof(PlayerStateSystemGroup))]
    public partial class VehicleSpeedPreserverSystem : PugSimulationSystemBase
    {
        private EntityQuery query;

        protected override void OnCreate()
        {
            query = GetEntityQuery(
                ComponentType.ReadWrite<PlayerMovementForceCD>(),
                ComponentType.ReadWrite<VehicleRidingStateCD>(),
                ComponentType.ReadOnly<PlayerMovementCD>(),
                ComponentType.ReadOnly<ControllingOtherEntityCD>(),
                ComponentType.ReadOnly<EffectiveVelocityCD>()
            );
            RequireForUpdate(query);
        }

        protected override void OnUpdate()
        {
            ComponentLookup<VehicleCD> vehicleLookup = SystemAPI.GetComponentLookup<VehicleCD>(true);

            Dependency = new PreserveSpeedJob
            {
                vehicleLookup = vehicleLookup,
            }.Schedule(query, Dependency);
        }

        [BurstCompile]
        private partial struct PreserveSpeedJob : IJobEntity
        {
            [ReadOnly] public ComponentLookup<VehicleCD> vehicleLookup;

            public void Execute(
                ref PlayerMovementForceCD force,
                ref VehicleRidingStateCD riding,
                in PlayerMovementCD movement,
                in ControllingOtherEntityCD controlling,
                in EffectiveVelocityCD effective)
            {
                Entity controlled = controlling.controlledEntity;
                if (controlled == Entity.Null || !vehicleLookup.HasComponent(controlled))
                    return;

                float3 target = movement.targetMovementVelocity.ToFloat3();
                float targetSq = math.lengthsq(target);
                if (targetSq < 0.25f)
                    return;

                float currentSq = math.lengthsq(effective.Value);
                if (currentSq >= targetSq * 0.64f)
                    return;

                riding.previousVelocity = target;

                float3 affector = movement.anyVelocityAffectorForce.ToFloat3();
                force.Value = (target + affector) * movement.movementSpeed;
            }
        }
    }
}