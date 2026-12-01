using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Pug.Automation;

namespace QuickIncubation.Systems
{
    [UpdateInGroup(typeof(PugAutomationStartCraftSystemGroup))]
    [UpdateAfter(typeof(PugAutomationStartCraftSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class QuickIncubationSystem : PugSimulationSystemBase
    {
        private EntityQuery _query;
        private ComponentTypeHandle<BigEntityRefCD> _bigRefHandle;
        private ComponentTypeHandle<CrafterForSlotCD> _crafterHandle;
        private BufferLookup<CraftingTimerSlotBuffer> _timerLookup;
        private ComponentLookup<ObjectDataCD> _objectLookup;

        protected override void OnCreate()
        {
            base.OnCreate();

            _query = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<
                    SmallCrafterCD,
                    BigEntityRefCD,
                    CrafterForSlotCD,
                    BigEntityCraftingDataChangedTriggerCD>()
                .Build(ref CheckedStateRef);

            _query.SetChangedVersionFilter(ComponentType.ReadOnly<BigEntityCraftingDataChangedTriggerCD>());

            _bigRefHandle = GetComponentTypeHandle<BigEntityRefCD>(true);
            _crafterHandle = GetComponentTypeHandle<CrafterForSlotCD>(true);
            _timerLookup = GetBufferLookup<CraftingTimerSlotBuffer>(false);
            _objectLookup = GetComponentLookup<ObjectDataCD>(true);

            RequireForUpdate(_query);
        }

        protected override void OnUpdate()
        {
            _bigRefHandle.Update(ref CheckedStateRef);
            _crafterHandle.Update(ref CheckedStateRef);
            _timerLookup.Update(ref CheckedStateRef);
            _objectLookup.Update(ref CheckedStateRef);

            Dependency = new QuickIncubationJob
            {
                BigRefHandle = _bigRefHandle,
                CrafterHandle = _crafterHandle,
                TimerLookup = _timerLookup,
                ObjectLookup = _objectLookup,
                EggIncubatorId = ObjectID.EggIncubator,
                MaxIncubationTime = QuickIncubationMod.MaxIncubationTime
            }.Schedule(_query, Dependency);
        }
    }

    [BurstCompile]
    public struct QuickIncubationJob : IJobChunk
    {
        [ReadOnly] public ComponentTypeHandle<BigEntityRefCD> BigRefHandle;
        [ReadOnly] public ComponentTypeHandle<CrafterForSlotCD> CrafterHandle;
        public BufferLookup<CraftingTimerSlotBuffer> TimerLookup;
        [ReadOnly] public ComponentLookup<ObjectDataCD> ObjectLookup;
        public ObjectID EggIncubatorId;
        public float MaxIncubationTime;

        [BurstCompile]
        public void Execute(
            in ArchetypeChunk chunk,
            int unfilteredChunkIndex,
            bool useEnabledMask,
            in Unity.Burst.Intrinsics.v128 chunkEnabledMask)
        {
            NativeArray<BigEntityRefCD> bigRefs = chunk.GetNativeArray(ref BigRefHandle);
            NativeArray<CrafterForSlotCD> crafters = chunk.GetNativeArray(ref CrafterHandle);

            Entity cachedBigEntity = Entity.Null;
            bool cachedIsIncubator = false;
            bool cachedHasBuffer = false;
            DynamicBuffer<CraftingTimerSlotBuffer> cachedBuffer = default;

            var enumerator = new ChunkEntityEnumerator(useEnabledMask, chunkEnabledMask, chunk.Count);
            while (enumerator.NextEntityIndex(out int i))
            {
                Entity bigEntity = bigRefs[i].Value;

                if (bigEntity != cachedBigEntity)
                {
                    cachedBigEntity = bigEntity;

                    cachedIsIncubator = ObjectLookup.TryGetComponent(bigEntity, out ObjectDataCD objectData) 
                        && objectData.objectID == EggIncubatorId;

                    cachedHasBuffer = cachedIsIncubator && TimerLookup.TryGetBuffer(bigEntity, out cachedBuffer);
                }

                if (!cachedHasBuffer) continue;

                int slotIndex = crafters[i].slotIndex;
                if ((uint)slotIndex >= (uint)cachedBuffer.Length) continue;

                CraftingTimerSlotBuffer slot = cachedBuffer[slotIndex];
                if (slot.timeLeftToCraft <= MaxIncubationTime) continue;

                slot.timeLeftToCraft = MaxIncubationTime;
                cachedBuffer[slotIndex] = slot;
            }
        }
    }
}