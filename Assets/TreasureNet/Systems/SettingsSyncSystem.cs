using Unity.Entities;
using Unity.NetCode;
using TreasureNet.Network;

namespace TreasureNet.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class SettingsSyncSystem : PugSimulationSystemBase
    {
        public static bool EnableFish = true;
        public static bool EnableKelp = true;
        public static bool EnableTreasure = true;
        public static bool EnableNormalLoot = true;

        private static bool s_LastSentEnableFish = true;
        private static bool s_LastSentEnableKelp = true;
        private static bool s_LastSentEnableTreasure = true;
        private static bool s_LastSentEnableNormalLoot = true;
        private int _lastConnectionCount;
        private EntityQuery _connectionQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            _connectionQuery = GetEntityQuery(ComponentType.ReadOnly<NetworkStreamConnection>());
        }

        protected override void OnStartRunning()
        {
            if (TreasureNetMod.IsDedicatedServer)
            {
                EnableFish = true;
                EnableKelp = true;
                EnableTreasure = true;
                EnableNormalLoot = true;
            }

            s_LastSentEnableFish = EnableFish;
            s_LastSentEnableKelp = EnableKelp;
            s_LastSentEnableTreasure = EnableTreasure;
            s_LastSentEnableNormalLoot = EnableNormalLoot;
            _lastConnectionCount = 0;
        }

        protected override void OnUpdate()
        {
            if (!TreasureNetMod.IsHost) return;

            int connections = _connectionQuery.CalculateEntityCount();
            bool connChanged = connections != _lastConnectionCount;
            bool settingsChanged = EnableFish != s_LastSentEnableFish ||
                                   EnableKelp != s_LastSentEnableKelp ||
                                   EnableTreasure != s_LastSentEnableTreasure ||
                                   EnableNormalLoot != s_LastSentEnableNormalLoot;

            if (connChanged || settingsChanged)
            {
                s_LastSentEnableFish = EnableFish;
                s_LastSentEnableKelp = EnableKelp;
                s_LastSentEnableTreasure = EnableTreasure;
                s_LastSentEnableNormalLoot = EnableNormalLoot;
                _lastConnectionCount = connections;

                var ecb = CreateCommandBuffer();
                var rpcEntity = ecb.CreateEntity();
                ecb.AddComponent(rpcEntity, new SettingsRpc
                {
                    EnableFish = EnableFish,
                    EnableNormalLoot = EnableNormalLoot,
                    EnableKelp = EnableKelp,
                    EnableTreasure = EnableTreasure
                });
                ecb.AddComponent<SendRpcCommandRequest>(rpcEntity);
            }
        }
    }
}