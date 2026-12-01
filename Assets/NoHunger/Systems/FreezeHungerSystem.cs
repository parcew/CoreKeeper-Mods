using Unity.Burst;
using Unity.Entities;

namespace NoHunger.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
    public partial class FreezeHungerSystem : PugSimulationSystemBase
    {
        protected override void OnCreate()
        {
            base.OnCreate();
            RequireForUpdate<HungerCD>();
        }

        protected override void OnUpdate()
        {
            Entities
                .WithBurst(FloatMode.Default, FloatPrecision.Standard, true)
                .WithName("NoHunger_FreezeHunger")
                .ForEach((ref HungerCD hunger) =>
                {
                    if (hunger.hunger == HungerCD.MAX_HUNGER && hunger.accumulatedMovement == 0f) return;

                    hunger.hunger = HungerCD.MAX_HUNGER;
                    hunger.accumulatedMovement = 0f;
                })
                .ScheduleParallel();

            base.OnUpdate();
        }
    }
}