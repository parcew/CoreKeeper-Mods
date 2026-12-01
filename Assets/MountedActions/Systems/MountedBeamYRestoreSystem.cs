using PlayerEquipment;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(ChainBeamTargetsSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedBeamYRestoreSystem : SystemBase
    {
        private MountedBeamYStripSystem _strip;

        protected override void OnCreate()
        {
            _strip = World.GetOrCreateSystemManaged<MountedBeamYStripSystem>();
        }

        protected override void OnUpdate()
        {
            var lookup = GetComponentLookup<LocalTransform>(false);
            lookup.Update(ref CheckedStateRef);

            Dependency = new RestoreJob
            {
                Lookup = lookup,
                Saved = _strip.Saved
            }.Schedule(Dependency);
        }

        [BurstCompile]
        private struct RestoreJob : IJob
        {
            public ComponentLookup<LocalTransform> Lookup;
            public NativeList<MountedBeamYSavedState> Saved;

            public void Execute()
            {
                for (int i = 0; i < Saved.Length; i++)
                {
                    var s = Saved[i];
                    if (!Lookup.HasComponent(s.Entity)) continue;

                    var t = Lookup[s.Entity];
                    t.Position = new float3(t.Position.x, s.OriginalY, t.Position.z);
                    Lookup[s.Entity] = t;
                }
                Saved.Clear();
            }
        }
    }
}