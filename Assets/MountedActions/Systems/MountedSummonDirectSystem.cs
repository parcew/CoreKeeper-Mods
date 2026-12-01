using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using PlayerEquipment;
using PlayerState;
using Pug.UnityExtensions;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(MinionSummonAndDismissSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedSummonDirectSystem : SystemBase
    {
        private EntityQuery _playerQuery;
        private NativeHashSet<Entity> _wasHolding;

        protected override void OnCreate()
        {
            _playerQuery = GetEntityQuery(
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<ClientInput>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadOnly<EquippedObjectCD>(),
                ComponentType.ReadOnly<LocalTransform>(),
                ComponentType.ReadOnly<PlayerGhost>(),
                ComponentType.ReadOnly<Simulate>());

            _wasHolding = new NativeHashSet<Entity>(16, Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            if (_wasHolding.IsCreated) _wasHolding.Dispose();
        }

        protected override void OnUpdate()
        {
            if (_playerQuery.IsEmptyIgnoreFilter) return;

            var states = _playerQuery.ToComponentDataArray<PlayerStateCD>(Allocator.Temp);
            var inputs = _playerQuery.ToComponentDataArray<ClientInput>(Allocator.Temp);
            var slots = _playerQuery.ToComponentDataArray<EquipmentSlotCD>(Allocator.Temp);
            var equipped = _playerQuery.ToComponentDataArray<EquippedObjectCD>(Allocator.Temp);
            var transforms = _playerQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp);
            var entities = _playerQuery.ToEntityArray(Allocator.Temp);

            var secondaryUseLookup = GetComponentLookup<SecondaryUseCD>(true);
            var levelLookup = GetComponentLookup<LevelCD>(true);
            var requestLookup = GetComponentLookup<SummonOrDismissRequestCD>(false);

            secondaryUseLookup.Update(ref CheckedStateRef);
            levelLookup.Update(ref CheckedStateRef);
            requestLookup.Update(ref CheckedStateRef);

            for (int i = 0; i < entities.Length; i++)
            {
                var entity = entities[i];

                if (states[i].HasNoneState(PlayerStateEnum.MountRiding))
                {
                    _wasHolding.Remove(entity);
                    continue;
                }
                if (states[i].HasAnyState(PlayerStateEnum.VehicleRiding))
                {
                    _wasHolding.Remove(entity);
                    continue;
                }
                if (slots[i].slotType != EquipmentSlotType.SummoningWeaponSlot)
                {
                    _wasHolding.Remove(entity);
                    continue;
                }

                bool held = inputs[i].IsButtonStateSet(CommandInputButtonStateNames.SecondInteract_HeldDown);
                bool wasHeld = _wasHolding.Contains(entity);

                if (!held && wasHeld)
                {
                    TrySummon(entity, equipped[i], inputs[i], transforms[i],
                        secondaryUseLookup, levelLookup, requestLookup);
                }

                if (held) _wasHolding.Add(entity);
                else _wasHolding.Remove(entity);
            }

            states.Dispose();
            inputs.Dispose();
            slots.Dispose();
            equipped.Dispose();
            transforms.Dispose();
            entities.Dispose();
        }

        private static void TrySummon(
            Entity playerEntity,
            in EquippedObjectCD equippedObjectCD,
            in ClientInput clientInput,
            in LocalTransform localTransform,
            ComponentLookup<SecondaryUseCD> secondaryUseLookup,
            ComponentLookup<LevelCD> levelLookup,
            ComponentLookup<SummonOrDismissRequestCD> requestLookup)
        {
            var prefab = equippedObjectCD.equipmentPrefab;
            if (!secondaryUseLookup.TryGetComponent(prefab, out var secondaryUse)) return;
            if (!secondaryUse.hasSecondaryUse) return;

            var minionID = secondaryUse.minionToSpawn;
            if (minionID == ObjectID.None) return;
            if (!requestLookup.HasComponent(playerEntity)) return;

            float3 position = localTransform.Position + clientInput.aimDirection.ToFloat3();

            MinionSummonAndDismissSystem.SpawnMinion(
                playerEntity,
                equippedObjectCD,
                position,
                levelLookup,
                secondaryUseLookup,
                requestLookup);
        }
    }
}