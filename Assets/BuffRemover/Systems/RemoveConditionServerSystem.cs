using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

namespace BuffRemover.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class RemoveConditionServerSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var ecb = CreateCommandBuffer();

            Entities
                .WithAll<ReceiveRpcCommandRequest>()
                .ForEach((Entity rpcEntity, in BuffRemover.Components.RemoveConditionRpc rpc, in ReceiveRpcCommandRequest req) =>
                {
                    Entity playerEntity = GetPlayerEntityByNetworkId(rpc.networkId);
                    if (playerEntity != Entity.Null)
                    {
                        EntityUtility.RemoveCondition(rpc.conditionId, playerEntity, World);
                    }

                    ecb.DestroyEntity(rpcEntity);
                })
                .WithoutBurst()
                .Run();

            base.OnUpdate();
        }

        private Entity GetPlayerEntityByNetworkId(int networkId)
        {
            var query = EntityManager.CreateEntityQuery(
                ComponentType.ReadOnly<PlayerGhost>(),
                ComponentType.ReadOnly<GhostOwner>());

            using (var entities = query.ToEntityArray(Allocator.Temp))
            {
                foreach (var entity in entities)
                {
                    if (EntityManager.HasComponent<GhostOwner>(entity))
                    {
                        var ghostOwner = EntityManager.GetComponentData<GhostOwner>(entity);
                        if (ghostOwner.NetworkId == networkId)
                            return entity;
                    }
                }
            }

            return Entity.Null;
        }
    }
}