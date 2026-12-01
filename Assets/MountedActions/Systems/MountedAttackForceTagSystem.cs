using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.NetCode;
using PlayerEquipment;
using PlayerState;
using Pug.Properties;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(EquipmentAfterUpdateSystemGroup), OrderFirst = true)]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountedAttackForceTagSystem : SystemBase
    {
        private EntityQuery _playerQuery;
        private EntityQuery _networkTimeQuery;
        private EntityQuery _databaseBankQuery;

        private ComponentTypeHandle<PlayerStateCD> _stateHandle;
        private ComponentTypeHandle<ClientInput> _inputHandle;
        private ComponentTypeHandle<EquipmentSlotCD> _slotHandle;
        private ComponentTypeHandle<EquippedObjectCD> _equippedHandle;
        private ComponentTypeHandle<PlayerAttackCooldownCD> _cooldownHandle;
        private ComponentTypeHandle<PlayerRoutineCD> _routineHandle;
        private ComponentTypeHandle<ManaCD> _manaHandle;
        private BufferTypeHandle<SyncedPlayerSharedCooldownTimersCD> _syncedHandle;
        private EntityTypeHandle _entityHandle;

        protected override void OnCreate()
        {
            _playerQuery = GetEntityQuery(
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<ClientInput>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadOnly<EquippedObjectCD>(),
                ComponentType.ReadOnly<PlayerAttackCooldownCD>(),
                ComponentType.ReadOnly<PlayerRoutineCD>(),
                ComponentType.ReadOnly<ManaCD>(),
                ComponentType.ReadOnly<SyncedPlayerSharedCooldownTimersCD>(),
                ComponentType.ReadOnly<PlayerGhost>(),
                ComponentType.ReadOnly<Simulate>()
            );

            _networkTimeQuery = GetEntityQuery(ComponentType.ReadOnly<NetworkTime>());
            _databaseBankQuery = GetEntityQuery(ComponentType.ReadOnly<PugDatabase.DatabaseBankCD>());

            _stateHandle = GetComponentTypeHandle<PlayerStateCD>(true);
            _inputHandle = GetComponentTypeHandle<ClientInput>(true);
            _slotHandle = GetComponentTypeHandle<EquipmentSlotCD>(true);
            _equippedHandle = GetComponentTypeHandle<EquippedObjectCD>(true);
            _cooldownHandle = GetComponentTypeHandle<PlayerAttackCooldownCD>(true);
            _routineHandle = GetComponentTypeHandle<PlayerRoutineCD>(true);
            _manaHandle = GetComponentTypeHandle<ManaCD>(true);
            _syncedHandle = GetBufferTypeHandle<SyncedPlayerSharedCooldownTimersCD>(true);
            _entityHandle = GetEntityTypeHandle();
        }

        protected override void OnUpdate()
        {
            if (_playerQuery.IsEmptyIgnoreFilter) return;
            if (_networkTimeQuery.IsEmptyIgnoreFilter) return;
            if (_databaseBankQuery.IsEmptyIgnoreFilter) return;

            var networkTime = _networkTimeQuery.GetSingleton<NetworkTime>();
            var databaseBank = _databaseBankQuery.GetSingleton<PugDatabase.DatabaseBankCD>();

            _stateHandle.Update(ref CheckedStateRef);
            _inputHandle.Update(ref CheckedStateRef);
            _slotHandle.Update(ref CheckedStateRef);
            _equippedHandle.Update(ref CheckedStateRef);
            _cooldownHandle.Update(ref CheckedStateRef);
            _routineHandle.Update(ref CheckedStateRef);
            _manaHandle.Update(ref CheckedStateRef);
            _syncedHandle.Update(ref CheckedStateRef);
            _entityHandle.Update(ref CheckedStateRef);

            var tagLookup = GetComponentLookup<AttackWithEquipmentTag>(false);
            tagLookup.Update(ref CheckedStateRef);

            var weaponCooldownLookup = GetComponentLookup<CooldownCD>(true);
            weaponCooldownLookup.Update(ref CheckedStateRef);

            var consumesManaLookup = GetComponentLookup<ConsumesManaCD>(true);
            consumesManaLookup.Update(ref CheckedStateRef);

            var levelEntitiesLookup = GetBufferLookup<LevelEntitiesBuffer>(true);
            levelEntitiesLookup.Update(ref CheckedStateRef);

            var levelLookup = GetComponentLookup<LevelCD>(true);
            levelLookup.Update(ref CheckedStateRef);

            var objectPropertiesLookup = GetComponentLookup<ObjectPropertiesCD>(true);
            objectPropertiesLookup.Update(ref CheckedStateRef);

            var summarizedConditionsLookup = GetBufferLookup<SummarizedConditionsBuffer>(true);
            summarizedConditionsLookup.Update(ref CheckedStateRef);

            var secondaryUseLookup = GetComponentLookup<SecondaryUseCD>(true);
            secondaryUseLookup.Update(ref CheckedStateRef);

            Dependency = new ForceTagJob
            {
                StateHandle = _stateHandle,
                InputHandle = _inputHandle,
                SlotHandle = _slotHandle,
                EquippedHandle = _equippedHandle,
                CooldownHandle = _cooldownHandle,
                RoutineHandle = _routineHandle,
                ManaHandle = _manaHandle,
                SyncedHandle = _syncedHandle,
                EntityHandle = _entityHandle,
                TagLookup = tagLookup,
                WeaponCooldownLookup = weaponCooldownLookup,
                ConsumesManaLookup = consumesManaLookup,
                LevelEntitiesLookup = levelEntitiesLookup,
                LevelLookup = levelLookup,
                ObjectPropertiesLookup = objectPropertiesLookup,
                SummarizedConditionsLookup = summarizedConditionsLookup,
                SecondaryUseLookup = secondaryUseLookup,
                DatabaseBank = databaseBank,
                CurrentTick = networkTime.ServerTick
            }.Schedule(_playerQuery, Dependency);
        }

        [BurstCompile]
        private struct ForceTagJob : IJobChunk
        {
            [ReadOnly] public ComponentTypeHandle<PlayerStateCD> StateHandle;
            [ReadOnly] public ComponentTypeHandle<ClientInput> InputHandle;
            [ReadOnly] public ComponentTypeHandle<EquipmentSlotCD> SlotHandle;
            [ReadOnly] public ComponentTypeHandle<EquippedObjectCD> EquippedHandle;
            [ReadOnly] public ComponentTypeHandle<PlayerAttackCooldownCD> CooldownHandle;
            [ReadOnly] public ComponentTypeHandle<PlayerRoutineCD> RoutineHandle;
            [ReadOnly] public ComponentTypeHandle<ManaCD> ManaHandle;
            [ReadOnly] public BufferTypeHandle<SyncedPlayerSharedCooldownTimersCD> SyncedHandle;
            [ReadOnly] public EntityTypeHandle EntityHandle;

            [NativeDisableParallelForRestriction]
            public ComponentLookup<AttackWithEquipmentTag> TagLookup;

            [ReadOnly] public ComponentLookup<CooldownCD> WeaponCooldownLookup;
            [ReadOnly] public ComponentLookup<ConsumesManaCD> ConsumesManaLookup;
            [ReadOnly] public BufferLookup<LevelEntitiesBuffer> LevelEntitiesLookup;
            [ReadOnly] public ComponentLookup<LevelCD> LevelLookup;
            [ReadOnly] public ComponentLookup<ObjectPropertiesCD> ObjectPropertiesLookup;
            [ReadOnly] public BufferLookup<SummarizedConditionsBuffer> SummarizedConditionsLookup;
            [ReadOnly] public ComponentLookup<SecondaryUseCD> SecondaryUseLookup;
            [ReadOnly] public PugDatabase.DatabaseBankCD DatabaseBank;

            public NetworkTick CurrentTick;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex,
                                bool useEnabledMask, in Unity.Burst.Intrinsics.v128 chunkEnabledMask)
            {
                var states = chunk.GetNativeArray(ref StateHandle);
                var inputs = chunk.GetNativeArray(ref InputHandle);
                var slots = chunk.GetNativeArray(ref SlotHandle);
                var equipped = chunk.GetNativeArray(ref EquippedHandle);
                var cooldowns = chunk.GetNativeArray(ref CooldownHandle);
                var routines = chunk.GetNativeArray(ref RoutineHandle);
                var manas = chunk.GetNativeArray(ref ManaHandle);
                var synced = chunk.GetBufferAccessor(ref SyncedHandle);
                var entities = chunk.GetNativeArray(EntityHandle);

                for (int i = 0; i < chunk.Count; i++)
                {
                    if (states[i].HasNoneState(PlayerStateEnum.MountRiding)) continue;

                    var slotType = slots[i].slotType;
                    if (slotType != EquipmentSlotType.MeleeWeaponSlot
                        && slotType != EquipmentSlotType.RangeWeaponSlot
                        && slotType != EquipmentSlotType.BeamWeaponSlot) continue;

                    if (!inputs[i].IsButtonStateSet(CommandInputButtonStateNames.Interact_HeldDown)) continue;

                    var entity = entities[i];
                    if (!TagLookup.HasComponent(entity)) continue;

                    var routine = routines[i];
                    if (routine.activeRoutine != PlayerRoutines.Inactive
                        && routine.activeRoutine != PlayerRoutines.Shielding) continue;

                    var cd = cooldowns[i];
                    if (EquipmentSlot.IsAttackOnCooldown(ref cd, in CurrentTick)) continue;

                    if (EquipmentSlot.IsItemOnCooldown(
                            equipped[i],
                            in DatabaseBank,
                            in WeaponCooldownLookup,
                            synced[i],
                            in CurrentTick)) continue;

                    var equippedObj = equipped[i];
                    SecondaryUseCD secondaryUse;
                    if (!SecondaryUseLookup.TryGetComponent(equippedObj.equipmentPrefab, out secondaryUse))
                        secondaryUse = default;

                    int manaCost = EquipmentSlot.GetManaCost(
                        entity,
                        equippedObj.equipmentPrefab,
                        equippedObj,
                        slots[i],
                        secondaryUse,
                        ConsumesManaLookup,
                        LevelEntitiesLookup,
                        LevelLookup,
                        ObjectPropertiesLookup,
                        SummarizedConditionsLookup,
                        false);

                    if (manaCost > manas[i].mana) continue;

                    TagLookup.SetComponentEnabled(entity, true);
                }
            }
        }
    }
}