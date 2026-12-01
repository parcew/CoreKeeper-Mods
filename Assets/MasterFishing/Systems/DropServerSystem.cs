using Unity.Entities;
using Unity.NetCode;
using PugMod;
using MasterFishing.Components;

namespace MasterFishing.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class DropServerSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var ecb = CreateCommandBuffer();

            foreach (var (rpc, entity) in
                SystemAPI.Query<RefRO<DropItemRPC>>()
                .WithAll<ReceiveRpcCommandRequest>()
                .WithEntityAccess())
            {
                var drop = rpc.ValueRO;
                API.Server.DropObject(drop.ObjectId, 0, drop.Amount, drop.Position);
                ecb.DestroyEntity(entity);
            }
        }
    }
}