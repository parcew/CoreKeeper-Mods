using Unity.Collections;
using Unity.Entities;
using VeinMiner.Components;

namespace VeinMiner.Systems.Server
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class VeinHighlightToggleSystem : PugSimulationSystemBase
    {
        private EntityQuery _toggleQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            _toggleQuery = GetEntityQuery(ComponentType.ReadOnly<VeinHighlightToggleRpc>());
            RequireForUpdate(_toggleQuery);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            var ecb = CreateCommandBuffer();
            var entities = _toggleQuery.ToEntityArray(Allocator.Temp);
            var rpcs = _toggleQuery.ToComponentDataArray<VeinHighlightToggleRpc>(Allocator.Temp);

            for (int i = 0; i < entities.Length; i++)
            {
                var player = rpcs[i].playerEntity;
                if (EntityManager.HasComponent<PlayerGhost>(player))
                {
                    if (rpcs[i].enable)
                    {
                        if (EntityManager.HasComponent<VeinHighlightAppliedCD>(player))
                            ecb.RemoveComponent<VeinHighlightAppliedCD>(player);
                    }
                    else
                    {
                        if (EntityManager.HasComponent<ConditionsBuffer>(player))
                        {
                            var condBuffer = EntityManager.GetBuffer<ConditionsBuffer>(player);
                            for (int j = condBuffer.Length - 1; j >= 0; j--)
                            {
                                if (condBuffer[j].condition.conditionData.conditionID == ConditionID.VisibleOreDistanceIncrease)
                                {
                                    condBuffer.RemoveAtSwapBack(j);
                                    break;
                                }
                            }
                        }
                    }
                }
                ecb.DestroyEntity(entities[i]);
            }

            entities.Dispose();
            rpcs.Dispose();
        }
    }
}