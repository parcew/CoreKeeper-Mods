using Unity.Collections;
using Unity.Entities;
using BossHealthBar.Helpers;

namespace BossHealthBar.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(UpdateHealthSystemGroup))]
    [UpdateBefore(typeof(DamageTakenTriggerResetSystem))]
    public partial class DamageWatcherSystem : PugSimulationSystemBase
    {
        private EntityQuery _damageQuery;

        protected override void OnCreate()
        {
            base.OnCreate();

            _damageQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<Simulate>()
                .WithAll<DamageTakenTriggerCD>()
                .WithNone<EntityDestroyedCD>()
                .Build(ref CheckedStateRef);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            if (_damageQuery.IsEmptyIgnoreFilter)
                return;

            using NativeArray<Entity> entities = _damageQuery.ToEntityArray(Allocator.Temp);

            for (int i = 0; i < entities.Length; i++)
                BossHealthBarHelper.NotifyBossHit(entities[i]);
        }
    }
}