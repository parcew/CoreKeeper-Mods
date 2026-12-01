using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using Pug.Automation;
using MasterFilter.Components;
using MasterFilter.Persistence;
using MasterFilter.Utilities;

namespace MasterFilter.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(MultiFilterRPCServerSystem))]
    [UpdateBefore(typeof(PugAutomationSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class MultiFilterBlockNativePickupSystem : PugSimulationSystemBase
    {
        private EntityQuery _query;

        protected override void OnCreate()
        {
            _query = GetEntityQuery(typeof(ObjectFilteringCD), typeof(MultiFilterCD));
        }

        protected override void OnUpdate()
        {
            var worldInfo = SystemAPI.GetSingleton<WorldInfoCD>();
            if (worldInfo.simulationDisabled) return;

            if (_query.IsEmptyIgnoreFilter) return;

            var entities = _query.ToEntityArray(Allocator.Temp);
            var vanillaLookup = GetComponentLookup<ObjectFilteringCD>(false);
            var multiLookup = GetComponentLookup<MultiFilterCD>(false);
            var descriptionBufferLookup = GetBufferLookup<DescriptionBuffer>(false);
            var ecb = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(World.Unmanaged);

            foreach (var entity in entities)
            {
                var multi = multiLookup[entity];
                var current = vanillaLookup[entity];
                bool hasAdditional = MultiFilterLogic.HasAdditionalFilters(multi);

                if (hasAdditional)
                {
                    if (current.filterType != FilterType.Whitelist || current.filterObject != ObjectID.None)
                    {
                        multi.filterType0 = current.filterType;
                        multi.filterObject0 = current.filterObject;
                        multi.filterVariation0 = current.filterVariation;
                        multiLookup[entity] = multi;

                        if (descriptionBufferLookup.HasBuffer(entity))
                        {
                            var buffer = descriptionBufferLookup[entity];
                            buffer.Clear();
                            var encoded = MultiFilterCodec.Encode(multi);
                            for (int i = 0; i < encoded.Length; i++)
                                buffer.Add(new DescriptionBuffer { Value = encoded[i] });
                        }

                        var responseEntity = ecb.CreateEntity();
                        ecb.AddComponent(responseEntity, new MultiFilterResponseRPC
                        {
                            buildingEntity = entity,
                            filterType0 = multi.filterType0,
                            filterObject0 = multi.filterObject0,
                            filterVariation0 = multi.filterVariation0,
                            filterType1 = multi.filterType1,
                            filterObject1 = multi.filterObject1,
                            filterVariation1 = multi.filterVariation1,
                            filterType2 = multi.filterType2,
                            filterObject2 = multi.filterObject2,
                            filterVariation2 = multi.filterVariation2,
                            filterType3 = multi.filterType3,
                            filterObject3 = multi.filterObject3,
                            filterVariation3 = multi.filterVariation3,
                            filterType4 = multi.filterType4,
                            filterObject4 = multi.filterObject4,
                            filterVariation4 = multi.filterVariation4,
                            filterType5 = multi.filterType5,
                            filterObject5 = multi.filterObject5,
                            filterVariation5 = multi.filterVariation5
                        });
                        ecb.AddComponent<SendRpcCommandRequest>(responseEntity);
                    }

                    vanillaLookup[entity] = new ObjectFilteringCD
                    {
                        filterType = FilterType.Whitelist,
                        filterObject = ObjectID.None,
                        filterVariation = 0
                    };
                }
                else
                {
                    vanillaLookup[entity] = new ObjectFilteringCD
                    {
                        filterType = multi.filterType0,
                        filterObject = multi.filterObject0,
                        filterVariation = multi.filterVariation0
                    };
                }
            }

            entities.Dispose();
        }
    }
}