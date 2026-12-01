using Unity.Collections;
using Unity.Entities;
using MasterFilter.Components;
using MasterFilter.Persistence;
using MasterFilter.Utilities;

namespace MasterFilter.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(MultiFilterRPCServerSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class MultiFilterInitializationSystem : PugSimulationSystemBase
    {
        private EntityQuery _query;

        protected override void OnCreate()
        {
            _query = GetEntityQuery(typeof(ObjectFilteringCD), ComponentType.Exclude<MultiFilterCD>());
            RequireForUpdate(_query);
        }

        protected override void OnUpdate()
        {
            var entities = _query.ToEntityArray(Allocator.Temp);
            if (entities.Length == 0)
            {
                entities.Dispose();
                return;
            }

            var ecb = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(World.Unmanaged);
            var descriptionBufferLookup = GetBufferLookup<DescriptionBuffer>(true);
            var vanillaLookup = GetComponentLookup<ObjectFilteringCD>(true);

            foreach (var entity in entities)
            {
                MultiFilterCD data = default;
                bool hasBuffer = descriptionBufferLookup.HasBuffer(entity);
                bool decoded = false;
                bool hasPersistedFilter0 = false;

                if (hasBuffer)
                {
                    var buffer = descriptionBufferLookup[entity];
                    if (buffer.Length > 0)
                    {
                        var bytes = new byte[buffer.Length];
                        for (int i = 0; i < buffer.Length; i++)
                            bytes[i] = buffer[i].Value;
                        decoded = MultiFilterCodec.TryDecode(bytes, out data, out hasPersistedFilter0);
                    }
                }

                bool trustPersistedFilter0 = decoded && hasPersistedFilter0 && MultiFilterLogic.HasAdditionalFilters(data);

                if (!trustPersistedFilter0 && vanillaLookup.HasComponent(entity))
                {
                    var vanilla = vanillaLookup[entity];
                    data.filterType0 = vanilla.filterType;
                    data.filterObject0 = vanilla.filterObject;
                    data.filterVariation0 = vanilla.filterVariation;
                }

                ecb.AddComponent(entity, data);

                if (!hasBuffer)
                {
                    var newBuffer = ecb.AddBuffer<DescriptionBuffer>(entity);
                    var encoded = MultiFilterCodec.Encode(data);
                    for (int i = 0; i < encoded.Length; i++)
                        newBuffer.Add(new DescriptionBuffer { Value = encoded[i] });
                }
            }

            entities.Dispose();
        }
    }
}