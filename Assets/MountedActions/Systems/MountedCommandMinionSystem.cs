using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.NetCode;
using CommandMinion;
using PlayerEquipment;
using PlayerState;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(BeforePredictedFixedStepSimulationSystemGroup))]
    [UpdateBefore(typeof(CommandMinion.SelectEnemyToAttackForMinionCommandSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedCommandMinionSystem : SystemBase
    {
        private EntityQuery _query;
        private NativeParallelHashSet<Entity> _wasHeld;

        protected override void OnCreate()
        {
            _query = GetEntityQuery(
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<ClientInput>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadOnly<EquippedObjectCD>(),
                ComponentType.ReadOnly<PlayerGhost>(),
                ComponentType.ReadOnly<Simulate>());

            _wasHeld = new NativeParallelHashSet<Entity>(16, Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            if (_wasHeld.IsCreated) _wasHeld.Dispose();
        }

        protected override void OnUpdate()
        {
            if (_query.IsEmptyIgnoreFilter) return;

            var stateHandle = GetComponentTypeHandle<PlayerStateCD>(true);
            var inputHandle = GetComponentTypeHandle<ClientInput>(true);
            var slotHandle = GetComponentTypeHandle<EquipmentSlotCD>(true);
            var equippedHandle = GetComponentTypeHandle<EquippedObjectCD>(true);
            var entityHandle = GetEntityTypeHandle();

            stateHandle.Update(ref CheckedStateRef);
            inputHandle.Update(ref CheckedStateRef);
            slotHandle.Update(ref CheckedStateRef);
            equippedHandle.Update(ref CheckedStateRef);
            entityHandle.Update(ref CheckedStateRef);

            var commandMinionLookup = GetComponentLookup<CommandMinionWeaponCD>(true);
            commandMinionLookup.Update(ref CheckedStateRef);

            var triggerLookup = GetComponentLookup<TriggerSelectEnemyToAttackForMinionCommandCD>(false);
            triggerLookup.Update(ref CheckedStateRef);

            Dependency = new CommandJob
            {
                StateHandle = stateHandle,
                InputHandle = inputHandle,
                SlotHandle = slotHandle,
                EquippedHandle = equippedHandle,
                EntityHandle = entityHandle,
                CommandMinionLookup = commandMinionLookup,
                TriggerLookup = triggerLookup,
                WasHeld = _wasHeld
            }.Schedule(_query, Dependency);
        }

        [BurstCompile]
        private struct CommandJob : IJobChunk
        {
            [ReadOnly] public ComponentTypeHandle<PlayerStateCD> StateHandle;
            [ReadOnly] public ComponentTypeHandle<ClientInput> InputHandle;
            [ReadOnly] public ComponentTypeHandle<EquipmentSlotCD> SlotHandle;
            [ReadOnly] public ComponentTypeHandle<EquippedObjectCD> EquippedHandle;
            [ReadOnly] public EntityTypeHandle EntityHandle;

            [ReadOnly] public ComponentLookup<CommandMinionWeaponCD> CommandMinionLookup;

            [NativeDisableParallelForRestriction]
            public ComponentLookup<TriggerSelectEnemyToAttackForMinionCommandCD> TriggerLookup;

            [NativeDisableParallelForRestriction]
            public NativeParallelHashSet<Entity> WasHeld;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in Unity.Burst.Intrinsics.v128 chunkEnabledMask)
            {
                var states = chunk.GetNativeArray(ref StateHandle);
                var inputs = chunk.GetNativeArray(ref InputHandle);
                var slots = chunk.GetNativeArray(ref SlotHandle);
                var equipped = chunk.GetNativeArray(ref EquippedHandle);
                var entities = chunk.GetNativeArray(EntityHandle);

                for (int i = 0; i < chunk.Count; i++)
                {
                    var entity = entities[i];

                    bool eligible =
                        states[i].HasAnyState(PlayerStateEnum.MountRiding) &&
                        states[i].HasNoneState(PlayerStateEnum.VehicleRiding) &&
                        slots[i].slotType == EquipmentSlotType.SummoningWeaponSlot &&
                        CommandMinionLookup.HasComponent(equipped[i].equipmentPrefab) &&
                        TriggerLookup.HasComponent(entity);

                    if (!eligible)
                    {
                        WasHeld.Remove(entity);
                        continue;
                    }

                    bool held = inputs[i].IsButtonStateSet(CommandInputButtonStateNames.Interact_HeldDown);
                    bool wasHeld = WasHeld.Contains(entity);

                    if (held && !wasHeld)
                    {
                        TriggerLookup.SetComponentEnabled(entity, true);
                    }

                    if (held)
                    {
                        WasHeld.Add(entity);
                    }
                    else
                    {
                        WasHeld.Remove(entity);
                    }
                }
            }
        }
    }
}