using Unity.Entities;
using Unity.NetCode;
using MasterFilter.Components;

namespace MasterFilter.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class MultiFilterRequestServerSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var ecb = CreateCommandBuffer();
            var multiFilterLookup = GetComponentLookup<MultiFilterCD>(true);

            Entities
                .WithAll<ReceiveRpcCommandRequest>()
                .ForEach((Entity rpcEntity, in RequestMultiFilterRPC request) =>
                {
                    if (request.buildingEntity != Entity.Null && multiFilterLookup.HasComponent(request.buildingEntity))
                    {
                        var data = multiFilterLookup[request.buildingEntity];

                        var responseEntity = ecb.CreateEntity();
                        ecb.AddComponent(responseEntity, new MultiFilterResponseRPC
                        {
                            buildingEntity = request.buildingEntity,
                            filterType0 = data.filterType0,
                            filterObject0 = data.filterObject0,
                            filterVariation0 = data.filterVariation0,
                            filterType1 = data.filterType1,
                            filterObject1 = data.filterObject1,
                            filterVariation1 = data.filterVariation1,
                            filterType2 = data.filterType2,
                            filterObject2 = data.filterObject2,
                            filterVariation2 = data.filterVariation2,
                            filterType3 = data.filterType3,
                            filterObject3 = data.filterObject3,
                            filterVariation3 = data.filterVariation3,
                            filterType4 = data.filterType4,
                            filterObject4 = data.filterObject4,
                            filterVariation4 = data.filterVariation4,
                            filterType5 = data.filterType5,
                            filterObject5 = data.filterObject5,
                            filterVariation5 = data.filterVariation5
                        });
                        ecb.AddComponent(responseEntity, new SendRpcCommandRequest
                        {
                            TargetConnection = EntityManager.GetComponentData<ReceiveRpcCommandRequest>(rpcEntity).SourceConnection
                        });
                    }

                    ecb.DestroyEntity(rpcEntity);
                })
                .WithoutBurst()
                .Run();
        }
    }
}