using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.NetCode;
using PlayerEquipment;
using PlayerState;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(EquipmentSystemGroup))]
    [UpdateBefore(typeof(PlayerAttackSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedMeleeSpecialSystem : SystemBase
    {
        private EntityQuery _query;
        private EntityQuery _tickRateQuery;
        private EntityQuery _networkTimeQuery;

        protected override void OnCreate()
        {
            _query = GetEntityQuery(
                ComponentType.ReadWrite<EquipmentSlotCD>(),
                ComponentType.ReadWrite<PlayerAttackCooldownCD>(),
                ComponentType.ReadWrite<PlayerRoutineCD>(),
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<ClientInput>(),
                ComponentType.ReadOnly<EquippedObjectCD>(),
                ComponentType.ReadOnly<PlayerGhost>(),
                ComponentType.ReadOnly<Simulate>());

            _tickRateQuery = GetEntityQuery(ComponentType.ReadOnly<ClientServerTickRate>());
            _networkTimeQuery = GetEntityQuery(ComponentType.ReadOnly<NetworkTime>());
        }

        protected override void OnUpdate()
        {
            if (_query.IsEmptyIgnoreFilter) return;
            if (_tickRateQuery.IsEmptyIgnoreFilter) return;
            if (_networkTimeQuery.IsEmptyIgnoreFilter) return;

            var networkTime = _networkTimeQuery.GetSingleton<NetworkTime>();
            var tickRate = _tickRateQuery.GetSingleton<ClientServerTickRate>().SimulationTickRate;

            var slotHandle = GetComponentTypeHandle<EquipmentSlotCD>(false);
            var cooldownHandle = GetComponentTypeHandle<PlayerAttackCooldownCD>(false);
            var routineHandle = GetComponentTypeHandle<PlayerRoutineCD>(false);
            var stateHandle = GetComponentTypeHandle<PlayerStateCD>(true);
            var inputHandle = GetComponentTypeHandle<ClientInput>(true);
            var equippedHandle = GetComponentTypeHandle<EquippedObjectCD>(true);
            var entityHandle = GetEntityTypeHandle();

            slotHandle.Update(ref CheckedStateRef);
            cooldownHandle.Update(ref CheckedStateRef);
            routineHandle.Update(ref CheckedStateRef);
            stateHandle.Update(ref CheckedStateRef);
            inputHandle.Update(ref CheckedStateRef);
            equippedHandle.Update(ref CheckedStateRef);
            entityHandle.Update(ref CheckedStateRef);

            var tagLookup = GetComponentLookup<AttackWithEquipmentTag>(false);
            tagLookup.Update(ref CheckedStateRef);

            var secondaryUseLookup = GetComponentLookup<SecondaryUseCD>(true);
            secondaryUseLookup.Update(ref CheckedStateRef);

            Dependency = new WindupJob
            {
                SlotHandle = slotHandle,
                CooldownHandle = cooldownHandle,
                RoutineHandle = routineHandle,
                StateHandle = stateHandle,
                InputHandle = inputHandle,
                EquippedHandle = equippedHandle,
                EntityHandle = entityHandle,
                TagLookup = tagLookup,
                SecondaryUseLookup = secondaryUseLookup,
                CurrentTick = networkTime.ServerTick,
                TickRate = (uint)tickRate
            }.Schedule(_query, Dependency);
        }

        [BurstCompile]
        private struct WindupJob : IJobChunk
        {
            public ComponentTypeHandle<EquipmentSlotCD> SlotHandle;
            public ComponentTypeHandle<PlayerAttackCooldownCD> CooldownHandle;
            public ComponentTypeHandle<PlayerRoutineCD> RoutineHandle;
            [ReadOnly] public ComponentTypeHandle<PlayerStateCD> StateHandle;
            [ReadOnly] public ComponentTypeHandle<ClientInput> InputHandle;
            [ReadOnly] public ComponentTypeHandle<EquippedObjectCD> EquippedHandle;
            [ReadOnly] public EntityTypeHandle EntityHandle;

            [NativeDisableParallelForRestriction]
            public ComponentLookup<AttackWithEquipmentTag> TagLookup;

            [ReadOnly] public ComponentLookup<SecondaryUseCD> SecondaryUseLookup;

            public NetworkTick CurrentTick;
            public uint TickRate;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex,
                bool useEnabledMask, in Unity.Burst.Intrinsics.v128 chunkEnabledMask)
            {
                var slots = chunk.GetNativeArray(ref SlotHandle);
                var cooldowns = chunk.GetNativeArray(ref CooldownHandle);
                var routines = chunk.GetNativeArray(ref RoutineHandle);
                var states = chunk.GetNativeArray(ref StateHandle);
                var inputs = chunk.GetNativeArray(ref InputHandle);
                var equipped = chunk.GetNativeArray(ref EquippedHandle);
                var entities = chunk.GetNativeArray(EntityHandle);

                for (int i = 0; i < chunk.Count; i++)
                {
                    if (states[i].HasNoneState(PlayerStateEnum.MountRiding)) continue;
                    if (states[i].HasAnyState(PlayerStateEnum.VehicleRiding)) continue;
                    if (slots[i].slotType != EquipmentSlotType.MeleeWeaponSlot) continue;

                    var entity = entities[i];
                    if (!TagLookup.HasComponent(entity)) continue;

                    bool interactHeld = inputs[i].IsButtonStateSet(CommandInputButtonStateNames.Interact_HeldDown);
                    bool secondHeld = inputs[i].IsButtonStateSet(CommandInputButtonStateNames.SecondInteract_HeldDown);

                    bool tagEnabled = TagLookup.IsComponentEnabled(entity);
                    if (tagEnabled) continue;

                    var slot = slots[i];
                    var cd = cooldowns[i];
                    bool onCooldown = cd.cooldown.isRunning && !cd.cooldown.IsTimerElapsed(CurrentTick);
                    bool timerRunning = slot.windupTimer.isRunning;

                    if (secondHeld && !interactHeld && !onCooldown)
                    {
                        if (!SecondaryUseLookup.TryGetComponent(equipped[i].equipmentPrefab, out var secondaryUse)) continue;
                        if (!secondaryUse.hasSecondaryUse || !secondaryUse.hasWindup) continue;
                        if (secondaryUse.windupTiers <= 0) continue;

                        if (!timerRunning)
                        {
                            slot.windupTimer.Start(CurrentTick, secondaryUse.windupTime, TickRate);
                            slot.windupMovementSpeedMultiplier = secondaryUse.movementSpeedMultiplier;
                        }

                        slot.currentWindup = slot.windupTimer.GetPercentageFinished(CurrentTick);
                        slot.currentWindupMultiplier = 1f + slot.currentWindup;

                        int targetTicks = (int)slot.windupTimer.targetTicks;
                        int elapsed = math.min(targetTicks, slot.windupTimer.GetElapsedTicks(CurrentTick));
                        if (elapsed >= targetTicks) slot.atMaxWindup = true;
                        if (elapsed >= targetTicks / secondaryUse.windupTiers * (slot.currentWindupTier + 1))
                        {
                            slot.currentWindupTier++;
                        }

                        slots[i] = slot;
                        continue;
                    }

                    if (!secondHeld && timerRunning)
                    {
                        slot.windupTimer.Stop(CurrentTick);
                        slots[i] = slot;

                        TagLookup.SetComponentEnabled(entity, true);

                        var routine = routines[i];
                        routine.activeRoutine = PlayerRoutines.Inactive;
                        routines[i] = routine;
                        continue;
                    }

                    if (timerRunning)
                    {
                        slot.windupTimer.Stop(CurrentTick);
                        slots[i] = slot;
                    }

                    if (slot.currentWindup > 0f
                        || slot.atMaxWindup
                        || slot.currentWindupTier > 0
                        || slot.currentWindupMultiplier != 1f)
                    {
                        slot.currentWindup = 0f;
                        slot.currentWindupMultiplier = 1f;
                        slot.currentWindupTier = 0;
                        slot.atMaxWindup = false;
                        slots[i] = slot;
                    }
                }
            }
        }
    }
}