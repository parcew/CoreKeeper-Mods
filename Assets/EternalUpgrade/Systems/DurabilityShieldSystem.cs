using Unity.Entities;
using Unity.Burst;
using Unity.Collections;
using PlayerEquipment;

namespace EternalUpgrade.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(EndPredictedSimulationSystemGroup))]
    [UpdateBefore(typeof(ChangeDurabilitySystem))]
    public partial class DurabilityShieldSystem : PugSimulationSystemBase
    {
        private ComponentLookup<ReduceDurabilityOfEquippedTriggerCD> _equippedTriggerLookup;
        private ComponentLookup<ReduceDurabilityOfAllEquipmentTriggerCD> _allEquipmentTriggerLookup;

        protected override void OnCreate()
        {
            _equippedTriggerLookup = SystemAPI.GetComponentLookup<ReduceDurabilityOfEquippedTriggerCD>(false);
            _allEquipmentTriggerLookup = SystemAPI.GetComponentLookup<ReduceDurabilityOfAllEquipmentTriggerCD>(false);
            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            _equippedTriggerLookup.Update(this);
            _allEquipmentTriggerLookup.Update(this);

            Dependency = new EternalShieldJob
            {
                ReduceEquippedTrigger = _equippedTriggerLookup,
                ReduceAllEquipmentTrigger = _allEquipmentTriggerLookup
            }.Schedule(Dependency);

            base.OnUpdate();
        }
    }

    [BurstCompile]
    [WithAll(typeof(Simulate), typeof(PlayerGhost))]
    public partial struct EternalShieldJob : IJobEntity
    {
        [NativeDisableParallelForRestriction]
        public ComponentLookup<ReduceDurabilityOfEquippedTriggerCD> ReduceEquippedTrigger;

        [NativeDisableParallelForRestriction]
        public ComponentLookup<ReduceDurabilityOfAllEquipmentTriggerCD> ReduceAllEquipmentTrigger;

        void Execute(
            Entity entity,
            in EquippedObjectCD equippedObject,
            in DynamicBuffer<ContainedObjectsBuffer> inventory,
            in EquipmentCD equipment)
        {
            if (equippedObject.containedObject.objectData.variation >= 21)
            {
                if (ReduceEquippedTrigger.HasComponent(entity))
                    ReduceEquippedTrigger.SetComponentEnabled(entity, false);
            }

            bool eternalArmor =
                inventory[equipment.helmSlotIndex].objectData.variation >= 21 ||
                inventory[equipment.breastSlotIndex].objectData.variation >= 21 ||
                inventory[equipment.pantsSlotIndex].objectData.variation >= 21;

            if (eternalArmor && ReduceAllEquipmentTrigger.HasComponent(entity))
                ReduceAllEquipmentTrigger.SetComponentEnabled(entity, false);
        }
    }
}