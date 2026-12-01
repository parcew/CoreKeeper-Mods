using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using PlayerEquipment;
using PlayerState;

namespace MountedActions.Systems
{
    public struct MountedBeamSavedState
    {
        public Entity Entity;
        public PlayerStateEnum Level1State;
        public PlayerStateEnum Level2State;
        public PlayerStateEnum Level3State;
    }

    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateBefore(typeof(ChainBeamTargetsSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedBeamStripSystem : SystemBase
    {
        private EntityQuery _playerQuery;
        private ComponentTypeHandle<PlayerStateCD> _stateHandle;
        private ComponentTypeHandle<ClientInput> _inputHandle;
        private ComponentTypeHandle<EquipmentSlotCD> _slotHandle;
        private EntityTypeHandle _entityHandle;

        public NativeList<MountedBeamSavedState> SavedStates;

        protected override void OnCreate()
        {
            _playerQuery = GetEntityQuery(
                ComponentType.ReadWrite<PlayerStateCD>(),
                ComponentType.ReadOnly<ClientInput>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadOnly<Simulate>(),
                ComponentType.ReadOnly<PlayerGhost>()
            );

            _stateHandle = GetComponentTypeHandle<PlayerStateCD>(false);
            _inputHandle = GetComponentTypeHandle<ClientInput>(true);
            _slotHandle = GetComponentTypeHandle<EquipmentSlotCD>(true);
            _entityHandle = GetEntityTypeHandle();

            SavedStates = new NativeList<MountedBeamSavedState>(8, Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            Dependency.Complete();
            if (SavedStates.IsCreated)
            {
                SavedStates.Dispose();
            }
        }

        protected override void OnUpdate()
        {
            if (_playerQuery.IsEmptyIgnoreFilter) return;

            _stateHandle.Update(ref CheckedStateRef);
            _inputHandle.Update(ref CheckedStateRef);
            _slotHandle.Update(ref CheckedStateRef);
            _entityHandle.Update(ref CheckedStateRef);

            Dependency = new StripJob
            {
                StateHandle = _stateHandle,
                InputHandle = _inputHandle,
                SlotHandle = _slotHandle,
                EntityHandle = _entityHandle,
                SavedStates = SavedStates
            }.Schedule(_playerQuery, Dependency);
        }

        [BurstCompile]
        private struct StripJob : IJobChunk
        {
            public ComponentTypeHandle<PlayerStateCD> StateHandle;
            [ReadOnly] public ComponentTypeHandle<ClientInput> InputHandle;
            [ReadOnly] public ComponentTypeHandle<EquipmentSlotCD> SlotHandle;
            [ReadOnly] public EntityTypeHandle EntityHandle;
            public NativeList<MountedBeamSavedState> SavedStates;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in Unity.Burst.Intrinsics.v128 chunkEnabledMask)
            {
                var states = chunk.GetNativeArray(ref StateHandle);
                var inputs = chunk.GetNativeArray(ref InputHandle);
                var slots = chunk.GetNativeArray(ref SlotHandle);
                var entities = chunk.GetNativeArray(EntityHandle);

                for (int i = 0; i < chunk.Count; i++)
                {
                    var state = states[i];
                    if (!state.HasAnyState(PlayerStateEnum.MountRiding)) continue;
                    if (!inputs[i].IsButtonStateSet(CommandInputButtonStateNames.Interact_HeldDown)) continue;
                    if (slots[i].slotType != EquipmentSlotType.BeamWeaponSlot) continue;

                    SavedStates.Add(new MountedBeamSavedState
                    {
                        Entity = entities[i],
                        Level1State = state.level1State,
                        Level2State = state.level2State,
                        Level3State = state.level3State
                    });

                    state.level1State &= ~PlayerStateEnum.MountRiding;
                    state.level2State &= ~PlayerStateEnum.MountRiding;
                    state.level3State &= ~PlayerStateEnum.MountRiding;
                    states[i] = state;
                }
            }
        }
    }
}