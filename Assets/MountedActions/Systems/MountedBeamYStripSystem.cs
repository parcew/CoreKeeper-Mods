using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using PlayerEquipment;
using PlayerState;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(UpdateControllableSystem))]
    [UpdateBefore(typeof(ChainBeamTargetsSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedBeamYStripSystem : SystemBase
    {
        private const float TargetGroundY = 0f;

        private EntityQuery _query;
        private ComponentTypeHandle<LocalTransform> _transformHandle;
        private ComponentTypeHandle<PlayerStateCD> _stateHandle;
        private ComponentTypeHandle<EquipmentSlotCD> _slotHandle;
        private EntityTypeHandle _entityHandle;

        public NativeList<MountedBeamYSavedState> Saved;

        protected override void OnCreate()
        {
            _query = GetEntityQuery(
                ComponentType.ReadWrite<LocalTransform>(),
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadOnly<Simulate>(),
                ComponentType.ReadOnly<PlayerGhost>());

            _transformHandle = GetComponentTypeHandle<LocalTransform>(false);
            _stateHandle = GetComponentTypeHandle<PlayerStateCD>(true);
            _slotHandle = GetComponentTypeHandle<EquipmentSlotCD>(true);
            _entityHandle = GetEntityTypeHandle();

            Saved = new NativeList<MountedBeamYSavedState>(8, Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            Dependency.Complete();
            if (Saved.IsCreated) Saved.Dispose();
        }

        protected override void OnUpdate()
        {
            Saved.Clear();
            if (_query.IsEmptyIgnoreFilter) return;

            _transformHandle.Update(ref CheckedStateRef);
            _stateHandle.Update(ref CheckedStateRef);
            _slotHandle.Update(ref CheckedStateRef);
            _entityHandle.Update(ref CheckedStateRef);

            Dependency = new StripJob
            {
                TransformHandle = _transformHandle,
                StateHandle = _stateHandle,
                SlotHandle = _slotHandle,
                EntityHandle = _entityHandle,
                TargetY = TargetGroundY,
                Saved = Saved
            }.Schedule(_query, Dependency);
        }

        [BurstCompile]
        private struct StripJob : IJobChunk
        {
            public ComponentTypeHandle<LocalTransform> TransformHandle;
            [ReadOnly] public ComponentTypeHandle<PlayerStateCD> StateHandle;
            [ReadOnly] public ComponentTypeHandle<EquipmentSlotCD> SlotHandle;
            [ReadOnly] public EntityTypeHandle EntityHandle;
            public float TargetY;
            public NativeList<MountedBeamYSavedState> Saved;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex,
                bool useEnabledMask, in Unity.Burst.Intrinsics.v128 chunkEnabledMask)
            {
                var transforms = chunk.GetNativeArray(ref TransformHandle);
                var states = chunk.GetNativeArray(ref StateHandle);
                var slots = chunk.GetNativeArray(ref SlotHandle);
                var entities = chunk.GetNativeArray(EntityHandle);

                for (int i = 0; i < chunk.Count; i++)
                {
                    if (states[i].HasNoneState(PlayerStateEnum.MountRiding)) continue;
                    if (states[i].HasAnyState(PlayerStateEnum.VehicleRiding)) continue;
                    if (slots[i].slotType != EquipmentSlotType.BeamWeaponSlot) continue;

                    var t = transforms[i];
                    Saved.Add(new MountedBeamYSavedState
                    {
                        Entity = entities[i],
                        OriginalY = t.Position.y
                    });

                    t.Position = new float3(t.Position.x, TargetY, t.Position.z);
                    transforms[i] = t;
                }
            }
        }
    }

    public struct MountedBeamYSavedState
    {
        public Entity Entity;
        public float OriginalY;
    }
}