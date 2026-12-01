using Unity.Entities;
using Unity.NetCode;
using MasterFilter.Components;
using MasterFilter.Persistence;

namespace MasterFilter.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(MultiFilterBlockNativePickupSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class MultiFilterRPCServerSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            Entities
                .WithAll<ReceiveRpcCommandRequest>()
                .ForEach((Entity rpcEntity, in MultiFilterUpdateRPC rpc) =>
                {
                    if (rpc.buildingEntity != Entity.Null)
                    {
                        MultiFilterCD data = default;
                        if (EntityManager.HasComponent<MultiFilterCD>(rpc.buildingEntity))
                        {
                            data = EntityManager.GetComponentData<MultiFilterCD>(rpc.buildingEntity);
                        }
                        else
                        {
                            EntityManager.AddComponentData(rpc.buildingEntity, data);
                        }

                        if (EntityManager.HasComponent<ObjectFilteringCD>(rpc.buildingEntity))
                        {
                            EntityManager.SetComponentData(rpc.buildingEntity, new ObjectFilteringCD
                            {
                                filterType = rpc.filterType0,
                                filterObject = rpc.filterObject0,
                                filterVariation = rpc.filterVariation0
                            });
                        }
                        data.filterType0 = rpc.filterType0;
                        data.filterObject0 = rpc.filterObject0;
                        data.filterVariation0 = rpc.filterVariation0;
                        data.filterType1 = rpc.filterType1;
                        data.filterObject1 = rpc.filterObject1;
                        data.filterVariation1 = rpc.filterVariation1;
                        data.filterType2 = rpc.filterType2;
                        data.filterObject2 = rpc.filterObject2;
                        data.filterVariation2 = rpc.filterVariation2;
                        data.filterType3 = rpc.filterType3;
                        data.filterObject3 = rpc.filterObject3;
                        data.filterVariation3 = rpc.filterVariation3;
                        data.filterType4 = rpc.filterType4;
                        data.filterObject4 = rpc.filterObject4;
                        data.filterVariation4 = rpc.filterVariation4;
                        data.filterType5 = rpc.filterType5;
                        data.filterObject5 = rpc.filterObject5;
                        data.filterVariation5 = rpc.filterVariation5;

                        EntityManager.SetComponentData(rpc.buildingEntity, data);

                        if (!EntityManager.HasBuffer<DescriptionBuffer>(rpc.buildingEntity))
                        {
                            EntityManager.AddBuffer<DescriptionBuffer>(rpc.buildingEntity);
                        }

                        var buffer = EntityManager.GetBuffer<DescriptionBuffer>(rpc.buildingEntity);
                        buffer.Clear();
                        var bytes = MultiFilterCodec.Encode(data);
                        for (int i = 0; i < bytes.Length; i++)
                            buffer.Add(new DescriptionBuffer { Value = bytes[i] });

                        var responseEntity = EntityManager.CreateEntity();
                        EntityManager.AddComponentData(responseEntity, new MultiFilterResponseRPC
                        {
                            buildingEntity = rpc.buildingEntity,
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
                        EntityManager.AddComponent<SendRpcCommandRequest>(responseEntity);
                    }

                    EntityManager.DestroyEntity(rpcEntity);
                })
                .WithStructuralChanges()
                .Run();
        }
    }
}