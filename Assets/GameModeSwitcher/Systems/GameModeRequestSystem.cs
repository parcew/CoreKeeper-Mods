using Unity.Entities;
using GameModeSwitcher.Components;

namespace GameModeSwitcher.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(WorldInfoSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class GameModeRequestSystem : PugSimulationSystemBase
    {
        protected override void OnCreate()
        {
            base.OnCreate();

            RequireForUpdate<GameModeChangeRequest>();
            RequireForUpdate<WorldInfoCD>();
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            EntityQuery requestQuery = GetEntityQuery(typeof(GameModeChangeRequest));
            Entity requestEntity = requestQuery.GetSingletonEntity();

            if (requestEntity == Entity.Null) return;

            GameModeChangeRequest request = EntityManager.GetComponentData<GameModeChangeRequest>(requestEntity);

            RefRW<WorldInfoCD> worldInfoRW = SystemAPI.GetSingletonRW<WorldInfoCD>();
            WorldInfoCD worldInfo = worldInfoRW.ValueRW;

            if (worldInfo.worldModeMask != request.NewMode)
            {
                worldInfo.worldModeMask = request.NewMode;
                worldInfoRW.ValueRW = worldInfo;
            }

            EntityCommandBuffer ecb = CreateCommandBuffer();
            ecb.DestroyEntity(requestEntity);
        }
    }
}