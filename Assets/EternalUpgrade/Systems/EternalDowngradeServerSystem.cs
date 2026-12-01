using Unity.Entities;
using Unity.NetCode;
using EternalUpgrade.Components;

namespace EternalUpgrade
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class EternalDowngradeServerSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var ecb = CreateCommandBuffer();

            foreach (var (rpc, receiveRequest, entity) in SystemAPI.Query<DowngradeRPC, ReceiveRpcCommandRequest>().WithEntityAccess())
            {
                var senderEntity = receiveRequest.SourceConnection;
                var commandTarget = SystemAPI.GetComponent<CommandTarget>(senderEntity);
                var playerEntity = commandTarget.targetEntity;

                if (SystemAPI.HasBuffer<ContainedObjectsBuffer>(playerEntity))
                {
                    var inventory = SystemAPI.GetBuffer<ContainedObjectsBuffer>(playerEntity);
                    for (int i = 0; i < inventory.Length; i++)
                    {
                        var item = inventory[i];
                        if (item.objectData.variation == EternalUpgradeMod.EternalLevel)
                        {
                            item.objectData.variation = 20;
                            inventory[i] = item;
                        }
                    }
                }

                ecb.DestroyEntity(entity);
            }

            base.OnUpdate();
        }
    }
}