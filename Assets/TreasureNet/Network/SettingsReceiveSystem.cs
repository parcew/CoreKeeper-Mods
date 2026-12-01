using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using TreasureNet.Systems;

namespace TreasureNet.Network
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class SettingsReceiveSystem : PugSimulationSystemBase
    {
        private EntityQuery _rpcQuery;

        protected override void OnCreate()
        {
            _rpcQuery = GetEntityQuery(
                ComponentType.ReadOnly<SettingsRpc>(),
                ComponentType.ReadOnly<ReceiveRpcCommandRequest>()
            );

            RequireForUpdate(_rpcQuery);
            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            var entities = _rpcQuery.ToEntityArray(Allocator.Temp);
            var rpcs = _rpcQuery.ToComponentDataArray<SettingsRpc>(Allocator.Temp);

            try
            {
                if (!TreasureNetMod.IsHost)
                    ApplyLatestRpc(rpcs);

                DestroyProcessedEntities(entities);
            }
            finally
            {
                rpcs.Dispose();
                entities.Dispose();
            }

            base.OnUpdate();
        }

        private void ApplyLatestRpc(NativeArray<SettingsRpc> rpcs)
        {
            if (rpcs.Length == 0) return;

            var rpc = rpcs[rpcs.Length - 1];

            SettingsSyncSystem.EnableFish = rpc.EnableFish;
            SettingsSyncSystem.EnableNormalLoot = rpc.EnableNormalLoot;
            SettingsSyncSystem.EnableKelp = rpc.EnableKelp;
            SettingsSyncSystem.EnableTreasure = rpc.EnableTreasure;

            Menu.Options.Instance?.SetFromRpc(
                rpc.EnableFish,
                rpc.EnableNormalLoot,
                rpc.EnableKelp,
                rpc.EnableTreasure
            );
        }

        private void DestroyProcessedEntities(NativeArray<Entity> entities)
        {
            if (entities.Length == 0) return;
            var ecb = CreateCommandBuffer();
            for (int i = 0; i < entities.Length; i++)
                ecb.DestroyEntity(entities[i]);
        }
    }
}