using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace BossHealthBar.Utilities
{
    public static class BossHealthBarUtils
    {
        private static readonly Dictionary<Entity, Entity> _bossEntityCache = new Dictionary<Entity, Entity>();
        private static EntityQuery _robotBossLegQuery;

        public static void ClearCache()
        {
            _bossEntityCache.Clear();
            _robotBossLegQuery = default;
        }

        public static bool IsCoreBossOrb(EntityMonoBehaviour owner)
        {
            if (owner == null) return false;
            if (!EntityUtility.HasComponentData<ObjectDataCD>(owner.entity, owner.world)) return false;
            ObjectDataCD od = EntityUtility.GetComponentData<ObjectDataCD>(owner.entity, owner.world);
            return od.objectID == ObjectID.CoreBossOrb;
        }

        public static bool IsWallBossBulb(EntityMonoBehaviour owner)
        {
            if (owner == null) return false;
            if (!EntityUtility.HasComponentData<ObjectDataCD>(owner.entity, owner.world)) return false;
            ObjectDataCD od = EntityUtility.GetComponentData<ObjectDataCD>(owner.entity, owner.world);
            return od.objectID == ObjectID.WallBossBulb;
        }

        public static Entity GetBossEntity(EntityMonoBehaviour owner)
        {
            Entity ownerEntity = owner.entity;

            if (_bossEntityCache.TryGetValue(ownerEntity, out Entity cachedBoss))
            {
                EntityManager em = Manager.ecs.ClientWorld.EntityManager;
                if (em.Exists(cachedBoss))
                    return cachedBoss;

                _bossEntityCache.Remove(ownerEntity);
            }

            Entity boss = CalculateBossEntity(owner);

            if (boss != Entity.Null)
                _bossEntityCache[ownerEntity] = boss;

            return boss;
        }

        private static Entity CalculateBossEntity(EntityMonoBehaviour owner)
        {
            if (EntityUtility.HasComponentData<SnakeBossCD>(owner.entity, owner.world))
                return owner.entity;

            if (EntityUtility.HasComponentData<BossCD>(owner.entity, owner.world))
                return owner.entity;

            if (EntityUtility.HasComponentData<HydraBossCD>(owner.entity, owner.world))
                return owner.entity;

            if (EntityUtility.HasComponentData<WallBossCD>(owner.entity, owner.world))
                return owner.entity;

            if (EntityUtility.HasComponentData<CoreBossCD>(owner.entity, owner.world))
                return owner.entity;

            if (EntityUtility.HasComponentData<GiantCicadaBossCD>(owner.entity, owner.world))
                return owner.entity;

            if (EntityUtility.HasComponentData<OctopusBossCD>(owner.entity, owner.world))
                return owner.entity;

            foreach (EntityMonoBehaviour mono in owner.GetComponentsInParent<EntityMonoBehaviour>())
            {
                if (mono == null) continue;
                if (EntityUtility.HasComponentData<BossCD>(mono.entity, mono.world) ||
                    EntityUtility.HasComponentData<HydraBossCD>(mono.entity, mono.world) ||
                    EntityUtility.HasComponentData<SnakeBossCD>(mono.entity, mono.world) ||
                    EntityUtility.HasComponentData<WallBossCD>(mono.entity, mono.world) ||
                    EntityUtility.HasComponentData<CoreBossCD>(mono.entity, mono.world) ||
                    EntityUtility.HasComponentData<GiantCicadaBossCD>(mono.entity, mono.world) ||
                    EntityUtility.HasComponentData<OctopusBossCD>(mono.entity, mono.world))
                {
                    return mono.entity;
                }
            }

            if (owner is WallBossHead wallHead)
            {
                if (EntityUtility.TryGetComponentData<WallBossHeadCD>(wallHead.entity, wallHead.world, out WallBossHeadCD headCD))
                    return headCD.mainEntity;
            }

            if (owner is RobotBossLeg leg)
            {
                if (_robotBossLegQuery == default)
                    _robotBossLegQuery = Manager.ecs.GetClientEntityQuery(typeof(RobotBossLegsBuffer));

                using NativeArray<Entity> entities = _robotBossLegQuery.ToEntityArray(Allocator.Temp);
                for (int i = 0; i < entities.Length; i++)
                {
                    if (!EntityUtility.TryGetBuffer<RobotBossLegsBuffer>(entities[i], owner.world, out DynamicBuffer<RobotBossLegsBuffer> buffer))
                        continue;

                    for (int j = 0; j < buffer.Length; j++)
                    {
                        if (buffer[j].leg == leg.entity)
                            return entities[i];
                    }
                }
            }

            if (EntityUtility.TryGetComponentData<EntityPartCD>(owner.entity, owner.world, out EntityPartCD partCD) && partCD.mainEntity != owner.entity)
            {
                if (EntityUtility.HasComponentData<BossCD>(partCD.mainEntity, owner.world) ||
                    EntityUtility.HasComponentData<HydraBossCD>(partCD.mainEntity, owner.world) ||
                    EntityUtility.HasComponentData<SnakeBossCD>(partCD.mainEntity, owner.world) ||
                    EntityUtility.HasComponentData<WallBossCD>(partCD.mainEntity, owner.world) ||
                    EntityUtility.HasComponentData<CoreBossCD>(partCD.mainEntity, owner.world) ||
                    EntityUtility.HasComponentData<GiantCicadaBossCD>(partCD.mainEntity, owner.world) ||
                    EntityUtility.HasComponentData<OctopusBossCD>(partCD.mainEntity, owner.world))
                {
                    return partCD.mainEntity;
                }
            }

            return Entity.Null;
        }
    }
}