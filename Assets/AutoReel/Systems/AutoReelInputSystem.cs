using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using PlayerState;
using PlayerEquipment;

namespace AutoReel
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(RunSimulationSystemGroup), OrderLast = true)]
    [UpdateAfter(typeof(SendClientInputSystem))]
    public partial class AutoReelInputSystem : PugSimulationSystemBase
    {
        private EntityQuery _playerQuery;
        private NativeReference<bool> _sessionActive;

        protected override void OnCreate()
        {
            _playerQuery = GetEntityQuery(
                ComponentType.ReadWrite<ClientInputData>(),
                ComponentType.ReadOnly<GhostOwnerIsLocal>(),
                ComponentType.ReadOnly<FishingStateCD>(),
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadOnly<PlayerMovementCD>()
            );

            _sessionActive = new NativeReference<bool>(Allocator.Persistent);
            _queryRequiredForUpdate = _playerQuery;
            base.OnCreate();
        }

        protected override void OnDestroy()
        {
            if (_sessionActive.IsCreated)
                _sessionActive.Dispose();
            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            Dependency = new AutoReelJob
            {
                SessionActive = _sessionActive
            }.Schedule(Dependency);
        }
    }

    [BurstCompile]
    [WithAll(typeof(GhostOwnerIsLocal))]
    public partial struct AutoReelJob : IJobEntity
    {
        public NativeReference<bool> SessionActive;

        private void Execute(
            ref ClientInputData input,
            in FishingStateCD fishState,
            in PlayerStateCD playerState,
            in EquipmentSlotCD slot,
            in PlayerMovementCD movement)
        {
            if (slot.slotType != EquipmentSlotType.FishingRodSlot)
            {
                SessionActive.Value = false;
                return;
            }

            if (SessionActive.Value && math.lengthsq(movement.targetMovementVelocity) > 0.01f)
                SessionActive.Value = false;

            bool isFishing = playerState.HasAnyState(PlayerStateEnum.Fishing);
            ClientInput commandInput = UnsafeUtility.As<ClientInputData, ClientInput>(ref input);

            if (isFishing)
            {
                if (fishState.fishIsNibbling && !fishState.isFishingAtOctopusBoss)
                {
                    SessionActive.Value = true;
                    commandInput.SetButtonState(CommandInputButtonStateNames.SecondInteract_HeldDown, true);
                }
            }
            else if (SessionActive.Value)
            {
                commandInput.SetButtonState(CommandInputButtonStateNames.SecondInteract_Pressed, true);
                commandInput.SetButtonState(CommandInputButtonStateNames.SecondInteract_HeldDown, true);
            }

            input = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
        }
    }
}