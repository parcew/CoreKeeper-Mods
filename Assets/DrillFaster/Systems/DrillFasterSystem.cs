using Unity.Entities;
using Unity.Mathematics;
using DrillFaster.Config;

namespace DrillFaster.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(Pug.Automation.PugAutomationSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class DrillFasterSystem : PugSimulationSystemBase
    {
        private ComponentLookup<RequiresDrillCD> requiresDrillLookup;

        protected override void OnCreate()
        {
            requiresDrillLookup = SystemAPI.GetComponentLookup<RequiresDrillCD>(true);
            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            float multiplier = math.clamp(
                DrillFasterConfig.Instance.SpeedMultiplier,
                DrillFasterMod.MinMultiplier,
                DrillFasterMod.MaxMultiplier);

            if (math.abs(multiplier - 1f) < 0.0001f) return;

            requiresDrillLookup.Update(ref this.CheckedStateRef);
            var lookup = requiresDrillLookup;

            Dependency = Entities
                .WithReadOnly(lookup)
                .WithEntityQueryOptions(EntityQueryOptions.IncludeDisabledEntities)
                .ForEach((DynamicBuffer<HealthChangeBuffer> buffer) =>
                {
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        var entry = buffer[i];
                        var hc = entry.healthChange;

                        if (hc.amount >= 0) continue;
                        if (!hc.bypassDamageReduction || !hc.bypassMaxDamagePerHit) continue;
                        if (!lookup.HasComponent(hc.entity)) continue;

                        int newAmount = (int)math.round(hc.amount * multiplier);
                        if (hc.amount != newAmount)
                        {
                            hc.amount = newAmount;
                            entry.healthChange = hc;
                            buffer[i] = entry;
                        }
                    }
                })
                .WithName("DrillFaster_ModifyHealthChanges")
                .WithBurst()
                .Schedule(Dependency);
        }
    }
}