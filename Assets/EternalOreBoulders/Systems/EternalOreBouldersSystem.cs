using Unity.Entities;
using Unity.Burst;
using Unity.NetCode;

namespace EternalOreBoulders.Systems
{
    [UpdateInGroup(typeof(UpdateHealthSystemGroup), OrderLast = true)]
    [UpdateAfter(typeof(UpdateHealthFromBufferSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [BurstCompile]
    public partial class EternalOreBouldersSystem : PugSimulationSystemBase
    {
        private const float HealThreshold = 0.1f;
        private const uint HealTickInterval = 30;
        private NetworkTick nextHealTick = NetworkTick.Invalid;

        [BurstCompile]
        protected override void OnUpdate()
        {
            var currentTick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;

            if (nextHealTick.IsValid && !currentTick.IsNewerThan(nextHealTick)) return;
            if (!nextHealTick.IsValid) nextHealTick = currentTick;
            nextHealTick.Add(HealTickInterval);

            Entities
                .WithAll<RequiresDrillCD>()
                .WithAll<DontDropSelfCD>()
                .WithEntityQueryOptions(EntityQueryOptions.IncludeDisabledEntities)
                .ForEach((ref HealthCD health) =>
                {
                    if (health.health <= 0 || health.health >= health.maxHealth * HealThreshold) return;
                    health.health = health.maxHealth;
                })
                .WithName("EternalOreBouldersHeal")
                .WithBurst()
                .Schedule();
        }
    }
}