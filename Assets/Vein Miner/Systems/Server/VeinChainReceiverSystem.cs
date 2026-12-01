using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using PugTilemap;
using VeinMiner.Components;

namespace VeinMiner.Systems.Server
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class VeinChainReceiverSystem : PugSimulationSystemBase
    {
        private static readonly int2[] Offsets = { new int2(1, 0), new int2(-1, 0), new int2(0, 1), new int2(0, -1) };
        private const float MaxDistanceSq = 100f;

        private EntityQuery _rpcQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            NeedTileDamageBuffer();
            _rpcQuery = GetEntityQuery(ComponentType.ReadOnly<VeinChainRpc>());
            RequireForUpdate(_rpcQuery);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            var tileDamageBuffer = EntityManager.GetBuffer<TileDamageBuffer>(tileDamageBufferSingletonEntity);
            var tileAccessor = CreateTileAccessor(true);
            var ecb = CreateCommandBuffer();
            var transformLookup = SystemAPI.GetComponentLookup<LocalTransform>(true);

            var entities = _rpcQuery.ToEntityArray(Allocator.Temp);
            var rpcs = _rpcQuery.ToComponentDataArray<VeinChainRpc>(Allocator.Temp);

            for (int i = 0; i < entities.Length; i++)
            {
                var rpc = rpcs[i];
                int2 startPos = rpc.position;
                int tileset = rpc.tileset;
                TileType tileType = (TileType)rpc.tileType;

                if (rpc.playerEntity != Entity.Null && transformLookup.TryGetComponent(rpc.playerEntity, out var playerTransform))
                {
                    float3 playerPos = playerTransform.Position;
                    float3 tileCenter = new float3(startPos.x + 0.5f, 0f, startPos.y + 0.5f);
                    if (math.distancesq(playerPos, tileCenter) > MaxDistanceSq)
                    {
                        ecb.DestroyEntity(entities[i]);
                        continue;
                    }
                }
                else
                {
                    ecb.DestroyEntity(entities[i]);
                    continue;
                }

                var queue = new NativeQueue<int2>(Allocator.Temp);
                var visited = new NativeHashSet<int2>(64, Allocator.Temp);

                queue.Enqueue(startPos);
                visited.Add(startPos);

                while (queue.TryDequeue(out int2 current))
                {
                    foreach (var offset in Offsets)
                    {
                        int2 neighbor = current + offset;
                        if (!visited.Contains(neighbor) && tileAccessor.HasTypeAndTileset(neighbor, tileType, tileset))
                        {
                            visited.Add(neighbor);
                            queue.Enqueue(neighbor);

                            tileDamageBuffer.Add(new TileDamageBuffer
                            {
                                position = neighbor,
                                damage = 9999,
                                causedByEntity = rpc.playerEntity
                            });
                        }
                    }
                }

                queue.Dispose();
                visited.Dispose();
                ecb.DestroyEntity(entities[i]);
            }

            entities.Dispose();
            rpcs.Dispose();
        }
    }
}