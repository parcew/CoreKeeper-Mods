using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using VeinMiner.Components;

namespace VeinMiner.Systems.Server
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class VeinHighlightConditionSystem : PugSimulationSystemBase
    {
        private EntityQuery _newPlayerQuery;
        private EntityQuery _conditionsTableQuery;
        private EntityQuery _networkTimeQuery;
        private EntityQuery _tickRateQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            _newPlayerQuery = GetEntityQuery(
                ComponentType.ReadOnly<PlayerGhost>(),
                ComponentType.ReadWrite<ConditionsBuffer>(),
                ComponentType.ReadOnly<SummarizedConditionsBuffer>(),
                ComponentType.Exclude<VeinHighlightAppliedCD>()
            );
            _conditionsTableQuery = GetEntityQuery(ComponentType.ReadOnly<ConditionsTableCD>());
            _networkTimeQuery = GetEntityQuery(ComponentType.ReadOnly<NetworkTime>());
            _tickRateQuery = GetEntityQuery(ComponentType.ReadOnly<ClientServerTickRate>());

            RequireForUpdate(_newPlayerQuery);
            RequireForUpdate(_conditionsTableQuery);
            RequireForUpdate(_networkTimeQuery);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (!isServer) return;

            var conditionsTable = _conditionsTableQuery.GetSingleton<ConditionsTableCD>();
            var networkTime = _networkTimeQuery.GetSingleton<NetworkTime>();
            var tick = networkTime.ServerTick;
            uint simTickRate = 1;
            if (_tickRateQuery.TryGetSingleton<ClientServerTickRate>(out var tickRate))
                simTickRate = (uint)tickRate.SimulationTickRate;

            var condition = new ConditionData
            {
                conditionID = ConditionID.VisibleOreDistanceIncrease,
                duration = float.PositiveInfinity,
                value = 50,
                valueMultiplier = 1f
            };

            var ecb = CreateCommandBuffer();
            var entities = _newPlayerQuery.ToEntityArray(Allocator.Temp);

            for (int i = 0; i < entities.Length; i++)
            {
                Entity entity = entities[i];
                var condBuffer = EntityManager.GetBuffer<ConditionsBuffer>(entity);
                var summaryBuffer = EntityManager.GetBuffer<SummarizedConditionsBuffer>(entity);

                EntityUtility.AddOrRefreshCondition(
                    condition,
                    condBuffer,
                    conditionsTable,
                    tick,
                    simTickRate,
                    summaryBuffer
                );
                ecb.AddComponent<VeinHighlightAppliedCD>(entity);
            }

            entities.Dispose();
        }
    }
}