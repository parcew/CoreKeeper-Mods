using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using QuickReplace.Components;

namespace QuickReplace.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(RunSimulationSystemGroup))]
    public partial class QuickReplaceModeClientSystem : PugSimulationSystemBase
    {
        private int _lastMode = -1;

        protected override void OnUpdate()
        {
            int currentMode = QuickReplaceMod.Mode;

            if (_lastMode != currentMode)
            {
                _lastMode = currentMode;
                SendRPC(currentMode);
            }

            base.OnUpdate();
        }

        private void SendRPC(int mode)
        {
            var ecb = CreateCommandBuffer();
            var rpcEntity = ecb.CreateEntity();
            ecb.AddComponent(rpcEntity, new QuickReplaceModeRPC { Mode = mode });
            ecb.AddComponent<SendRpcCommandRequest>(rpcEntity);
        }
    }

    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class QuickReplaceModeServerSystem : PugSimulationSystemBase
    {
        private EntityQuery _playersQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            _playersQuery = GetEntityQuery(typeof(PlayerGhost));
        }

        protected override void OnUpdate()
        {
            var ecb = CreateCommandBuffer();

            Entities.WithAll<ReceiveRpcCommandRequest>().ForEach((Entity entity, in QuickReplaceModeRPC rpc, in ReceiveRpcCommandRequest receiveRpc) =>
            {
                Entity playerEntity = FindPlayerByConnection(receiveRpc.SourceConnection);
                if (playerEntity != Entity.Null)
                {
                    QuickReplaceModeMap.SetMode(playerEntity, rpc.Mode);
                }
                ecb.DestroyEntity(entity);
            }).WithoutBurst().Run();

            base.OnUpdate();
        }

        private Entity FindPlayerByConnection(Entity connection)
        {
            using var players = _playersQuery.ToEntityArray(Allocator.Temp);
            foreach (var entity in players)
            {
                PlayerGhost playerGhost = EntityManager.GetComponentData<PlayerGhost>(entity);
                if (playerGhost.connection == connection)
                    return entity;
            }
            return Entity.Null;
        }
    }
}