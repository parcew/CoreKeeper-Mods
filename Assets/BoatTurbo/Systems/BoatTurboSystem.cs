using Unity.Entities;
using Unity.Mathematics;
using PlayerState;
using BoatTurbo.Commands;

namespace BoatTurbo.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(BeforeUpdateStateSystemGroup))]
    public partial class BoatTurboSystem : PugSimulationSystemBase
    {
        private EntityQuery _boatQuery;
        private float _lastMultiplier = -1f;

        protected override void OnCreate()
        {
            _boatQuery = GetEntityQuery(ComponentType.ReadWrite<BoatCD>());
            RequireForUpdate(_boatQuery);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            float multiplier = BoatTurboConfig.GlobalMultiplier;

            if (math.abs(multiplier - _lastMultiplier) < 0.0001f) return;

            _lastMultiplier = multiplier;

            Dependency = Entities
                .WithAll<BoatCD>()
                .WithName("UpdateBoatSpeedMultiplier")
                .WithBurst()
                .ForEach((ref BoatCD boat) =>
                {
                    boat.speedMultiplier = multiplier;
                })
                .ScheduleParallel(Dependency);
        }
    }
}