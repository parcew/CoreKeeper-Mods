using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.NetCode;
using LootFilter.UI;

namespace LootFilter.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(RunSimulationSystemGroup), OrderLast = true)]
    [UpdateAfter(typeof(SendClientInputSystem))]
    public partial class LootFilterUIInputSystem : PugSimulationSystemBase
    {
        private EntityQuery _playerQuery;

        protected override void OnCreate()
        {
            _playerQuery = GetEntityQuery(
                ComponentType.ReadWrite<ClientInputData>(),
                ComponentType.ReadOnly<GhostOwnerIsLocal>()
            );
            RequireForUpdate(_playerQuery);
        }

        protected override void OnUpdate()
        {
            if (!LootFilterUI.IsUIOpen || !LootFilterUI.IsMouseOverUI) return;

            if (_playerQuery.IsEmpty) return;
            Entity playerEntity = _playerQuery.GetSingletonEntity();

            var inputRefRW = SystemAPI.GetComponentRW<ClientInputData>(playerEntity);
            ref ClientInputData inputData = ref inputRefRW.ValueRW;
            ClientInput commandInput = UnsafeUtility.As<ClientInputData, ClientInput>(ref inputData);

            commandInput.SetButtonState(CommandInputButtonStateNames.Interact_Pressed, false);
            commandInput.SetButtonState(CommandInputButtonStateNames.Interact_HeldDown, false);
            commandInput.SetButtonState(CommandInputButtonStateNames.InteractWithObject_Pressed, false);
            commandInput.SetButtonState(CommandInputButtonStateNames.SecondInteract_Pressed, false);

            inputData = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
        }
    }
}