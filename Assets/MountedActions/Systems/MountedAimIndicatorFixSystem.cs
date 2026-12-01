using Unity.Collections;
using Unity.Entities;
using PlayerEquipment;
using PlayerState;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(EquipmentBeforeUpdateSystemGroup), OrderLast = true)]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedAimIndicatorFixSystem : SystemBase
    {
        private EntityQuery _query;

        protected override void OnCreate()
        {
            _query = GetEntityQuery(
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadWrite<AimIndicatorCachedStatesCD>(),
                ComponentType.ReadWrite<EquippedObjectCD>(),
                ComponentType.ReadOnly<Simulate>()
            );
        }

        protected override void OnUpdate()
        {
            if (_query.IsEmptyIgnoreFilter) return;

            var states = _query.ToComponentDataArray<PlayerStateCD>(Allocator.Temp);
            var slots = _query.ToComponentDataArray<EquipmentSlotCD>(Allocator.Temp);
            var equipped = _query.ToComponentDataArray<EquippedObjectCD>(Allocator.Temp);
            var aims = _query.ToComponentDataArray<AimIndicatorCachedStatesCD>(Allocator.Temp);

            var entities = _query.ToEntityArray(Allocator.Temp);

            for (int i = 0; i < entities.Length; i++)
            {
                var state = states[i];
                if (state.HasNoneState(PlayerStateEnum.MountRiding)) continue;

                var aim = aims[i];
                if (aim.hasAimValidStateAndIntactWeapon) continue;

                var equippedObj = equipped[i];
                if (equippedObj.isBroken) continue;

                var slotType = slots[i].slotType;
                if (slotType != EquipmentSlotType.RangeWeaponSlot
                    && slotType != EquipmentSlotType.BeamWeaponSlot
                    && slotType != EquipmentSlotType.SummoningWeaponSlot) continue;

                aim.hasAimValidStateAndIntactWeapon = true;
                EntityManager.SetComponentData(entities[i], aim);
            }

            entities.Dispose();
            states.Dispose();
            slots.Dispose();
            equipped.Dispose();
            aims.Dispose();
        }
    }
}