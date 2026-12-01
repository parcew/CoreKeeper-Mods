using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Pug.Automation;
using MasterCooking.Helpers;

namespace MasterCooking.Systems
{
    [UpdateBefore(typeof(PugTimerSystem))]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class InstantCookingSystem : PugSimulationSystemBase
    {
        private ComponentLookup<BigEntityRefCD> _ownerLookup;
        private ComponentLookup<CrafterForSlotCD> _slotIndexLookup;
        private ComponentLookup<CraftingCD> _craftingLookup;
        private BufferLookup<CraftingTimerSlotBuffer> _timerBufferLookup;

        protected override void OnCreate()
        {
            base.OnCreate();
            _ownerLookup = GetComponentLookup<BigEntityRefCD>(true);
            _slotIndexLookup = GetComponentLookup<CrafterForSlotCD>(true);
            _craftingLookup = GetComponentLookup<CraftingCD>(true);
            _timerBufferLookup = GetBufferLookup<CraftingTimerSlotBuffer>();
        }

        protected override void OnUpdate()
        {
            if (!ConfigHelper.IsInstantCookingEnabled())
            {
                base.OnUpdate();
                return;
            }

            _ownerLookup.Update(this);
            _slotIndexLookup.Update(this);
            _craftingLookup.Update(this);
            _timerBufferLookup.Update(this);

            new FinishCookingInstantlyJob
            {
                OwnerLookup = _ownerLookup,
                SlotIndexLookup = _slotIndexLookup,
                CraftingLookup = _craftingLookup,
                TimerBufferLookup = _timerBufferLookup
            }.ScheduleParallel();

            base.OnUpdate();
        }

        [BurstCompile]
        [WithOptions(EntityQueryOptions.IncludeDisabledEntities)]
        private partial struct FinishCookingInstantlyJob : IJobEntity
        {
            [ReadOnly] public ComponentLookup<BigEntityRefCD> OwnerLookup;
            [ReadOnly] public ComponentLookup<CrafterForSlotCD> SlotIndexLookup;
            [ReadOnly] public ComponentLookup<CraftingCD> CraftingLookup;
            public BufferLookup<CraftingTimerSlotBuffer> TimerBufferLookup;

            private void Execute(Entity timerEntity, ref PugTimerCD timer, in PugTimerRefCD timerRef)
            {
                Entity ownerCandidate = timerRef.entity;
                if (ownerCandidate == Entity.Null) return;

                if (!OwnerLookup.TryGetComponent(ownerCandidate, out BigEntityRefCD ownerRef)) return;

                Entity stationEntity = ownerRef.Value;

                if (!CraftingLookup.TryGetComponent(stationEntity, out CraftingCD crafting)) return;

                if (crafting.craftingType != CraftingType.Cooking) return;

                if (!SlotIndexLookup.TryGetComponent(ownerCandidate, out CrafterForSlotCD slotInfo)) return;

                if (!TimerBufferLookup.TryGetBuffer(stationEntity, out DynamicBuffer<CraftingTimerSlotBuffer> slots)) return;

                int index = slotInfo.slotIndex;
                if ((uint)index >= (uint)slots.Length) return;

                CraftingTimerSlotBuffer slotData = slots[index];
                slotData.timeLeftToCraft = 0f;
                slots[index] = slotData;

                timer.timer = 0;
            }
        }
    }
}