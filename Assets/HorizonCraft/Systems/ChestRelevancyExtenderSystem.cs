using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace HorizonCraft.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class ChestRelevancyExtenderSystem : PugSimulationSystemBase
    {
        private const float TargetSyncDistance = 108f;
        private static readonly float2 ExtendedSyncDistance = new float2(TargetSyncDistance, TargetSyncDistance);
        private static readonly float2 DefaultCenterOffset = new float2(0.5f, 0.5f);

        private EntityQuery _queryNoOverride;
        private EntityQuery _queryHasOverride;

        protected override void OnCreate()
        {
            _queryNoOverride = SystemAPI.QueryBuilder()
                .WithAll<InventoryAutoTransferEnabledCD>()
                .WithNone<OverrideClientSyncDistanceCD>()
                .Build();

            _queryHasOverride = SystemAPI.QueryBuilder()
                .WithAll<InventoryAutoTransferEnabledCD, OverrideClientSyncDistanceCD>()
                .Build();

            _queryRequiredForUpdate = SystemAPI.QueryBuilder()
                .WithAll<InventoryAutoTransferEnabledCD>()
                .Build();

            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            if (!isServer) return;

            var em = EntityManager;

            var toAdd = _queryNoOverride.ToEntityArray(Allocator.Temp);
            for (int i = 0; i < toAdd.Length; i++)
            {
                em.AddComponentData(toAdd[i], new OverrideClientSyncDistanceCD
                {
                    SyncAtDistanceToScreenEdge = ExtendedSyncDistance,
                    CenterOffsetFromPosition = DefaultCenterOffset
                });
            }
            toAdd.Dispose();

            var toUpdate = _queryHasOverride.ToEntityArray(Allocator.Temp);
            for (int i = 0; i < toUpdate.Length; i++)
            {
                var ov = em.GetComponentData<OverrideClientSyncDistanceCD>(toUpdate[i]);
                float cur = ov.SyncAtDistanceToScreenEdge.x;

                if (float.IsNaN(cur)) continue;
                if (cur < 0f) continue;
                if (cur >= TargetSyncDistance) continue;

                ov.SyncAtDistanceToScreenEdge = ExtendedSyncDistance;
                em.SetComponentData(toUpdate[i], ov);
            }
            toUpdate.Dispose();

            base.OnUpdate();
        }
    }
}