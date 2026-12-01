using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.NetCode;
using PlayerEquipment;
using PlayerState;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(ChainBeamTargetsSystem))]
    [UpdateBefore(typeof(PlayerAttackSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedBeamRestoreSystem : SystemBase
    {
        private MountedBeamStripSystem _stripSystem;

        protected override void OnCreate()
        {
            _stripSystem = World.GetOrCreateSystemManaged<MountedBeamStripSystem>();
        }

        protected override void OnUpdate()
        {
            var stateLookup = GetComponentLookup<PlayerStateCD>(false);
            stateLookup.Update(ref CheckedStateRef);

            Dependency = new RestoreJob
            {
                StateLookup = stateLookup,
                SavedStates = _stripSystem.SavedStates
            }.Schedule(Dependency);
        }

        [BurstCompile]
        private struct RestoreJob : IJob
        {
            public ComponentLookup<PlayerStateCD> StateLookup;
            public NativeList<MountedBeamSavedState> SavedStates;

            public void Execute()
            {
                for (int i = 0; i < SavedStates.Length; i++)
                {
                    var saved = SavedStates[i];
                    if (!StateLookup.HasComponent(saved.Entity)) continue;

                    var state = StateLookup[saved.Entity];
                    state.level1State = saved.Level1State;
                    state.level2State = saved.Level2State;
                    state.level3State = saved.Level3State;
                    StateLookup[saved.Entity] = state;
                }

                SavedStates.Clear();
            }
        }
    }
}