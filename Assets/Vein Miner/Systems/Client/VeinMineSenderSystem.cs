using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using PugTilemap;
using VeinMiner.Components;

namespace VeinMiner.Systems.Client
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(EndPredictedSimulationSystemGroup))]
    [UpdateBefore(typeof(UpdateSubMapClientSystem))]
    public partial class VeinMineSenderSystem : PugSimulationSystemBase
    {
        private EntityArchetype _rpcArchetype;
        private EntityQuery _localPlayerQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            NeedTileUpdateBuffer();
            _rpcArchetype = EntityManager.CreateArchetype(
                ComponentType.ReadWrite<VeinChainRpc>(),
                ComponentType.ReadWrite<SendRpcCommandRequest>()
            );

            _localPlayerQuery = GetEntityQuery(
                ComponentType.ReadOnly<PlayerGhost>(),
                ComponentType.ReadOnly<GhostOwnerIsLocal>()
            );
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            NetworkTime networkTime = SystemAPI.GetSingleton<NetworkTime>();
            if (!networkTime.IsFirstTimeFullyPredictingTick) return;

            DynamicBuffer<TileUpdateBuffer> tileUpdates =
                EntityManager.GetBuffer<TileUpdateBuffer>(tileUpdateBufferSingletonEntity);

            if (tileUpdates.Length == 0) return;

            int oreCount = 0;
            for (int i = 0; i < tileUpdates.Length; i++)
            {
                TileUpdateBuffer update = tileUpdates[i];
                if (update.command == TileUpdateBuffer.Command.Remove &&
                    (update.tile.tileType == TileType.ore || update.tile.tileType == TileType.ancientCrystal))
                    oreCount++;
            }

            if (oreCount == 0) return;

            if (_localPlayerQuery.CalculateEntityCount() != 1) return;
            Entity localPlayer = _localPlayerQuery.GetSingletonEntity();

            var rpcData = new NativeList<VeinChainRpc>(oreCount, Allocator.Temp);

            for (int i = 0; i < tileUpdates.Length; i++)
            {
                TileUpdateBuffer update = tileUpdates[i];
                if (update.command != TileUpdateBuffer.Command.Remove) continue;
                if (update.tile.tileType != TileType.ore &&
                    update.tile.tileType != TileType.ancientCrystal) continue;

                rpcData.Add(new VeinChainRpc
                {
                    position = update.position,
                    tileset = update.tile.tileset,
                    tileType = (int)update.tile.tileType,
                    playerEntity = localPlayer
                });
            }

            var rpcEntities = EntityManager.CreateEntity(_rpcArchetype, rpcData.Length, Allocator.Temp);
            for (int i = 0; i < rpcEntities.Length; i++)
                EntityManager.SetComponentData(rpcEntities[i], rpcData[i]);

            rpcEntities.Dispose();
            rpcData.Dispose();
        }
    }
}