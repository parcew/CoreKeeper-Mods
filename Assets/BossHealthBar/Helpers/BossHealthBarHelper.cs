using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using PugMod;
using BossHealthBar.Patches;
using BossHealthBar.Utilities;

namespace BossHealthBar.Helpers
{
    public static class BossHealthBarHelper
    {
        private const float ProximityThreshold = 20f;
        private const float MaxDistanceSq = ProximityThreshold * ProximityThreshold;
        private const float RecentDamageWindow = 2f;
        private const float SnakeRecentDamageWindow = 8f;
        private const float PurgeInterval = 3f;
        private const float AimRange = 8f;
        private const float AimDotThreshold = 0.5f;
        private const float RiseBlockWindow = 0.3f;

        private static EntityQuery _bossQuery;
        private static EntityQuery _hydraBossQuery;
        private static EntityQuery _snakeBossQuery;
        private static bool _queriesCreated;

        private static readonly Dictionary<Entity, float> _lastVisibleTime =
            new Dictionary<Entity, float>();

        private static readonly Dictionary<Entity, int> _lastShownHp =
            new Dictionary<Entity, int>();

        private static readonly List<Entity> _deadBuffer = new List<Entity>();

        private static float _nextPurgeTime;
        private static Entity _currentTarget = Entity.Null;

        private static Entity _lastHitEntity = Entity.Null;
        private static Entity _lastHitBossEntity = Entity.Null;
        private static float _lastHitTime = float.NegativeInfinity;

        public static Entity CurrentTarget => _currentTarget;

        public static void Reset()
        {
            _lastVisibleTime.Clear();
            _lastShownHp.Clear();
            _bossQuery = default;
            _hydraBossQuery = default;
            _snakeBossQuery = default;
            _queriesCreated = false;
            _currentTarget = Entity.Null;
            _nextPurgeTime = 0f;
            _lastHitEntity = Entity.Null;
            _lastHitBossEntity = Entity.Null;
            _lastHitTime = float.NegativeInfinity;

            BossHealthBarUtils.ClearCache();
            BossHealthBarOwnerMap.ClearCache();
            BossHealthBarPatch.ClearCache();
        }

        public static void NotifyBossHit(Entity hitEntity)
        {
            if (hitEntity == Entity.Null) return;
            if (Manager.main == null || Manager.main.player == null) return;
            if (Manager.ecs?.ClientWorld == null) return;

            if (!Manager.memory.TryGetEntityMono<EntityMonoBehaviour>(hitEntity, out EntityMonoBehaviour mono) || mono == null)
                return;

            Entity bossEntity = BossHealthBarUtils.GetBossEntity(mono);
            if (bossEntity == Entity.Null) return;

            _lastVisibleTime[bossEntity] = Time.time;
            _lastHitEntity = hitEntity;
            _lastHitBossEntity = bossEntity;
            _lastHitTime = Time.time;
        }

        public static void Update()
        {
            if (BossHealthBarMod.UIController == null || BossHealthBarMod.UIInstance == null)
                return;

            if (Manager.main == null || Manager.main.player == null || Manager.ecs?.ClientWorld == null)
            {
                HideUI();
                return;
            }

            if ((Manager.ui != null && Manager.ui.isAnyInventoryShowing) ||
                (Manager.menu != null && Manager.menu.IsAnyMenuActive()))
            {
                HideUI();
                return;
            }

            EntityManager entityManager = Manager.ecs.ClientWorld.EntityManager;

            if (Time.time >= _nextPurgeTime)
            {
                PurgeDeadEntities(entityManager);
                BossHealthBarPatch.PurgeStaleEntries();
                _nextPurgeTime = Time.time + PurgeInterval;
            }

            Entity target = Entity.Null;

            bool lastHitIsSnake = _lastHitBossEntity != Entity.Null && IsSnakeEntity(_lastHitBossEntity);
            float window = lastHitIsSnake ? SnakeRecentDamageWindow : RecentDamageWindow;

            bool recentHit = Time.time - _lastHitTime <= window
                             && _lastHitBossEntity != Entity.Null
                             && entityManager.Exists(_lastHitBossEntity);

            if (recentHit)
            {
                target = _lastHitBossEntity;
            }
            else
            {
                if (_lastHitBossEntity != Entity.Null && !entityManager.Exists(_lastHitBossEntity))
                    _lastHitBossEntity = Entity.Null;

                Entity aimed = GetBossInFrontOfPlayer();
                if (aimed != Entity.Null)
                    target = aimed;

                if (target == Entity.Null)
                    target = ResolveTarget(entityManager);

                if (target != Entity.Null && !IsBossActive(entityManager, target))
                    target = Entity.Null;
            }

            if (target == Entity.Null)
            {
                _currentTarget = Entity.Null;
                HideUI();
                return;
            }

            if (!TryGetBossMonoAndData(entityManager, target, out EntityMonoBehaviour mono, out HealthCD health, out ObjectDataCD objData))
            {
                _currentTarget = Entity.Null;
                HideUI();
                return;
            }

            if (mono.isHidden)
            {
                _currentTarget = Entity.Null;
                HideUI();
                return;
            }

            int maxHp = health.maxHealth;
            int currentHp;

            if (IsSnakeEntity(target) && mono.optionalHealthBar != null && mono.optionalHealthBar.healthBarMaskPivot != null)
            {
                float ratio = Mathf.Clamp01(mono.optionalHealthBar.healthBarMaskPivot.transform.localScale.x);
                currentHp = Mathf.RoundToInt(ratio * maxHp);
            }
            else
            {
                currentHp = health.health;
            }

            if (_lastShownHp.TryGetValue(target, out int lastShown)
                && currentHp > lastShown
                && _lastVisibleTime.TryGetValue(target, out float lastHit)
                && Time.time - lastHit < RiseBlockWindow)
            {
                currentHp = lastShown;
            }
            _lastShownHp[target] = currentHp;

            if (currentHp <= 0)
            {
                _currentTarget = Entity.Null;
                HideUI();
                return;
            }

            float distSq = Vector3.SqrMagnitude(
                mono.transform.position - Manager.main.player.transform.position);

            if (distSq > MaxDistanceSq)
            {
                _currentTarget = Entity.Null;
                HideUI();
                return;
            }

            string bossName = GetBossDisplayName(target, objData.objectID);

            if (_currentTarget != target || !BossHealthBarMod.UIInstance.activeSelf)
            {
                BossHealthBarMod.UIController.ResetCache();
                BossHealthBarMod.UIController.Show(bossName, currentHp, maxHp);
                _currentTarget = target;
            }
            else
            {
                BossHealthBarMod.UIController.SetBossName(bossName);
                BossHealthBarMod.UIController.SetHealth(currentHp, maxHp);
            }
        }

        private static bool IsBossActive(EntityManager em, Entity entity)
        {
            if (!em.Exists(entity)) return false;

            if (em.HasComponent<HydraBossCD>(entity))
            {
                HydraBossCD c = EntityUtility.GetComponentData<HydraBossCD>(entity, Manager.ecs.ClientWorld);
                return !c.isGhost;
            }

            if (em.HasComponent<SnakeBossCD>(entity))
                return true;

            if (em.HasComponent<BossLarvaCD>(entity))
                return true;

            if (em.HasComponent<ScarabBossHasAppearedCD>(entity))
            {
                ScarabBossHasAppearedCD c = EntityUtility.GetComponentData<ScarabBossHasAppearedCD>(entity, Manager.ecs.ClientWorld);
                if (!c.Value) return false;
            }

            if (em.HasComponent<OctopusBossHasAppearedCD>(entity))
            {
                OctopusBossHasAppearedCD c = EntityUtility.GetComponentData<OctopusBossHasAppearedCD>(entity, Manager.ecs.ClientWorld);
                if (!c.Value) return false;
            }

            if (em.HasComponent<BirdBossHasAppearedCD>(entity))
            {
                BirdBossHasAppearedCD c = EntityUtility.GetComponentData<BirdBossHasAppearedCD>(entity, Manager.ecs.ClientWorld);
                if (!c.Value) return false;
            }

            if (em.HasComponent<IsInCombatCD>(entity))
            {
                IsInCombatCD c = EntityUtility.GetComponentData<IsInCombatCD>(entity, Manager.ecs.ClientWorld);
                if (!c.isInCombat) return false;
            }

            return true;
        }

        private static bool IsSnakeEntity(Entity entity)
        {
            if (entity == Entity.Null) return false;
            EntityManager em = Manager.ecs.ClientWorld.EntityManager;
            if (!em.Exists(entity)) return false;
            return em.HasComponent<SnakeBossCD>(entity);
        }

        private static Entity GetBossInFrontOfPlayer()
        {
            if (Manager.main?.player == null) return Entity.Null;

            Vector3 playerPos = Manager.main.player.transform.position;
            Vector3 playerDir = Manager.main.player.direction;
            playerDir.y = 0f;

            if (playerDir.sqrMagnitude < 0.01f) return Entity.Null;
            playerDir.Normalize();

            Entity best = Entity.Null;
            float bestScore = AimDotThreshold;

            foreach (KeyValuePair<HealthBar, EntityMonoBehaviour> kvp in BossHealthBarOwnerMap.Enumerate())
            {
                EntityMonoBehaviour mono = kvp.Value;
                if (mono == null) continue;
                if (mono is RobotBossLeg) continue;
                if (mono.isHidden) continue;

                Entity bossEntity = BossHealthBarUtils.GetBossEntity(mono);
                if (bossEntity == Entity.Null) continue;

                Vector3 toBoss = mono.transform.position - playerPos;
                toBoss.y = 0f;
                float dist = toBoss.magnitude;
                if (dist > AimRange || dist < 0.01f) continue;

                float dot = Vector3.Dot(playerDir, toBoss.normalized);
                if (dot > bestScore)
                {
                    bestScore = dot;
                    best = bossEntity;
                }
            }

            return best;
        }

        private static Entity ResolveTarget(EntityManager entityManager)
        {
            EnsureQuery();

            Entity closest = Entity.Null;
            float closestDistSq = float.MaxValue;

            Entity mostRecentlyHit = Entity.Null;
            float mostRecentTime = float.MinValue;

            EvaluateCandidates(entityManager, _bossQuery.ToEntityArray(Allocator.Temp), ref closest, ref closestDistSq, ref mostRecentlyHit, ref mostRecentTime);
            EvaluateCandidates(entityManager, _hydraBossQuery.ToEntityArray(Allocator.Temp), ref closest, ref closestDistSq, ref mostRecentlyHit, ref mostRecentTime);
            EvaluateCandidates(entityManager, _snakeBossQuery.ToEntityArray(Allocator.Temp), ref closest, ref closestDistSq, ref mostRecentlyHit, ref mostRecentTime);

            if (mostRecentlyHit != Entity.Null && Time.time - mostRecentTime <= RecentDamageWindow)
                return mostRecentlyHit;

            return closest;
        }

        private static void EvaluateCandidates(EntityManager entityManager, NativeArray<Entity> entities, ref Entity closest, ref float closestDistSq, ref Entity mostRecentlyHit, ref float mostRecentTime)
        {
            for (int i = 0; i < entities.Length; i++)
            {
                Entity entity = entities[i];
                if (!entityManager.Exists(entity)) continue;

                if (!Manager.memory.TryGetEntityMono<EntityMonoBehaviour>(entity, out EntityMonoBehaviour mono) || mono == null) continue;
                if (mono.isHidden) continue;

                if (!IsBossActive(entityManager, entity)) continue;

                if (entityManager.HasComponent<WallBossCD>(entity))
                {
                    WallBossCD wallData = EntityUtility.GetComponentData<WallBossCD>(entity, Manager.ecs.ClientWorld);
                    if (!wallData.isMainEntity) continue;
                }

                float distSq = Vector3.SqrMagnitude(mono.transform.position - Manager.main.player.transform.position);
                if (distSq > MaxDistanceSq) continue;

                if (distSq < closestDistSq)
                {
                    closestDistSq = distSq;
                    closest = entity;
                }

                if (_lastVisibleTime.TryGetValue(entity, out float visibleTime) && visibleTime > mostRecentTime)
                {
                    mostRecentTime = visibleTime;
                    mostRecentlyHit = entity;
                }
            }

            entities.Dispose();
        }

        private static void EnsureQuery()
        {
            if (_queriesCreated) return;

            _bossQuery = Manager.ecs.GetClientEntityQuery(
                typeof(BossCD), typeof(HealthCD), typeof(ObjectDataCD));

            _hydraBossQuery = Manager.ecs.GetClientEntityQuery(
                typeof(HydraBossCD), typeof(HealthCD), typeof(ObjectDataCD));

            _snakeBossQuery = Manager.ecs.GetClientEntityQuery(
                typeof(SnakeBossCD), typeof(HealthCD), typeof(ObjectDataCD));

            _queriesCreated = true;
        }

        private static void PurgeDeadEntities(EntityManager entityManager)
        {
            _deadBuffer.Clear();
            foreach (Entity e in _lastVisibleTime.Keys)
            {
                if (!entityManager.Exists(e))
                    _deadBuffer.Add(e);
            }
            for (int i = 0; i < _deadBuffer.Count; i++)
            {
                _lastVisibleTime.Remove(_deadBuffer[i]);
                _lastShownHp.Remove(_deadBuffer[i]);
            }
        }

        private static bool TryGetBossMonoAndData(EntityManager entityManager, Entity entity, out EntityMonoBehaviour mono, out HealthCD health, out ObjectDataCD objData)
        {
            mono = null;
            health = default;
            objData = default;

            if (!entityManager.Exists(entity)) return false;
            if (!Manager.memory.TryGetEntityMono<EntityMonoBehaviour>(entity, out mono) || mono == null) return false;
            if (!entityManager.HasComponent<HealthCD>(entity) || !entityManager.HasComponent<ObjectDataCD>(entity)) return false;

            health = EntityUtility.GetComponentData<HealthCD>(entity, Manager.ecs.ClientWorld);
            objData = EntityUtility.GetComponentData<ObjectDataCD>(entity, Manager.ecs.ClientWorld);
            return true;
        }

        private static string GetBossDisplayName(Entity entity, ObjectID objectID)
        {
            EntityManager entityManager = Manager.ecs.ClientWorld.EntityManager;
            string idName = objectID.ToString();

            if (objectID == ObjectID.BossLarva)
                idName = "LarvaBoss";

            if (objectID == ObjectID.SnakeBossSegment)
                idName = "SnakeBoss";

            if (objectID == ObjectID.CoreBoss)
            {
                if (entityManager.Exists(entity) && entityManager.HasComponent<PhaseTransitionStateCD>(entity))
                {
                    PhaseTransitionStateCD phase = EntityUtility.GetComponentData<PhaseTransitionStateCD>(entity, Manager.ecs.ClientWorld);
                    idName = (phase.currentSyncedPhase == 1) ? "CoreBoss2ndPhase" : "CoreBoss";
                }
            }

            string key = "Names/" + idName;
            string localized = API.Localization.GetLocalizedTerm(key);
            return string.IsNullOrEmpty(localized) ? objectID.ToString() : localized;
        }

        private static void HideUI()
        {
            if (BossHealthBarMod.UIInstance != null && BossHealthBarMod.UIInstance.activeSelf)
                BossHealthBarMod.UIController.Hide();
        }
    }
}