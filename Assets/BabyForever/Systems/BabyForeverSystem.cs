using Unity.Entities;

namespace BabyForever.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation, WorldSystemFilterFlags.Default)]
    [UpdateInGroup(typeof(RunSimulationSystemGroup))]
    [UpdateBefore(typeof(EatStateSystem))]
    public partial class BabyForeverSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            Entities
                .WithAll<CattleCD, EvolveStateCD>()
                .WithEntityQueryOptions(EntityQueryOptions.IncludeDisabledEntities)
                .ForEach((ref EvolveStateCD evolve) =>
                {
                    evolve.toEvolveInto = ObjectID.None;
                })
                .WithName("BabyForeverJob")
                .WithBurst()
                .Schedule();
        }
    }
}