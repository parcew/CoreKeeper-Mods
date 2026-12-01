using Unity.Entities;
using Unity.NetCode;
using MasterFilter.Components;
using MasterFilter.UI;

namespace MasterFilter.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    public partial class MultiFilterResponseClientSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var ecb = CreateCommandBuffer();

            Entities
                .WithAll<ReceiveRpcCommandRequest>()
                .ForEach((Entity rpcEntity, in MultiFilterResponseRPC response) =>
                {
                    MasterFilterUI.Instance?.UpdateMultiFilterCache(response);
                    ecb.DestroyEntity(rpcEntity);
                })
                .WithoutBurst()
                .Run();
        }
    }
}