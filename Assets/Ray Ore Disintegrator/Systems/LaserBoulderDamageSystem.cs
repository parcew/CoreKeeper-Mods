using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using RayOreDisintegrator.Components;

namespace RayOreDisintegrator.Systems
{
    [UpdateInGroup(typeof(UpdateHealthSystemGroup))]
    [UpdateBefore(typeof(UpdateHealthFromBufferSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class LaserBoulderDamageSystem : PugSimulationSystemBase
    {
        public static float TickIntervalSeconds = 0.2f;
        public static float MaxBreakSeconds = 15f;

        private BufferLookup<HealthChangeBuffer> healthBufferLookup;
        private ComponentLookup<ObjectDataCD> objectDataLookup;
        private ComponentLookup<HealthCD> healthLookup;
        private ComponentLookup<EquippedObjectCD> equippedLookup;
        private ComponentLookup<LocalTransform> transformLookup;
        private BufferLookup<LaserContributor> contributorBufferLookup;
        private ComponentLookup<ManaCD> manaLookup;

        private NativeArray<ObjectID> oreBoulderIDs;
        private NativeArray<ObjectID> laserWeaponIDs;
        private NativeArray<ObjectID> manaRecoveryWeaponIDs;
        private NativeHashMap<Entity, int> pendingDamageThisTick;

        protected override void OnCreate()
        {
            base.OnCreate();

            healthBufferLookup = GetBufferLookup<HealthChangeBuffer>(false);
            objectDataLookup = GetComponentLookup<ObjectDataCD>(true);
            healthLookup = GetComponentLookup<HealthCD>(true);
            equippedLookup = GetComponentLookup<EquippedObjectCD>(true);
            transformLookup = GetComponentLookup<LocalTransform>(true);
            contributorBufferLookup = GetBufferLookup<LaserContributor>(true);
            manaLookup = GetComponentLookup<ManaCD>(false);

            oreBoulderIDs = new NativeArray<ObjectID>(RayOreDisintegratorMod.OreBoulderIDs, Allocator.Persistent);
            laserWeaponIDs = new NativeArray<ObjectID>(RayOreDisintegratorMod.LaserWeaponIDs, Allocator.Persistent);
            manaRecoveryWeaponIDs = new NativeArray<ObjectID>(RayOreDisintegratorMod.ManaRecoveryWeaponIDs, Allocator.Persistent);

            pendingDamageThisTick = new NativeHashMap<Entity, int>(64, Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            if (oreBoulderIDs.IsCreated)
                oreBoulderIDs.Dispose();

            if (laserWeaponIDs.IsCreated)
                laserWeaponIDs.Dispose();

            if (manaRecoveryWeaponIDs.IsCreated)
                manaRecoveryWeaponIDs.Dispose();

            if (pendingDamageThisTick.IsCreated)
                pendingDamageThisTick.Dispose();

            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            healthBufferLookup.Update(ref CheckedStateRef);
            objectDataLookup.Update(ref CheckedStateRef);
            healthLookup.Update(ref CheckedStateRef);
            equippedLookup.Update(ref CheckedStateRef);
            transformLookup.Update(ref CheckedStateRef);
            contributorBufferLookup.Update(ref CheckedStateRef);
            manaLookup.Update(ref CheckedStateRef);

            if (!SystemAPI.TryGetSingletonEntity<HealthChangeBuffer>(out var bufferEntity)) return;

            pendingDamageThisTick.Clear();

            var ecbSystem = World.GetExistingSystemManaged<EndSimulationEntityCommandBufferSystem>();
            var ecb = ecbSystem.CreateCommandBuffer();

            var job = new LaserDamageJob
            {
                bufferEntity = bufferEntity,
                healthBufferLookup = healthBufferLookup,
                oreBoulderIDs = oreBoulderIDs,
                laserWeaponIDs = laserWeaponIDs,
                manaRecoveryWeaponIDs = manaRecoveryWeaponIDs,
                objectDataLookup = objectDataLookup,
                healthLookup = healthLookup,
                equippedLookup = equippedLookup,
                transformLookup = transformLookup,
                contributorBufferLookup = contributorBufferLookup,
                manaLookup = manaLookup,
                maxTime = MaxBreakSeconds,
                tickInterval = TickIntervalSeconds,
                pendingDamageThisTick = pendingDamageThisTick,
                infiniteOreBoulders = RayOreDisintegratorMod.InfiniteOreBoulders,
                ecb = ecb
            };

            Dependency = job.Schedule(Dependency);
            ecbSystem.AddJobHandleForProducer(Dependency);
        }

        [BurstCompile]
        private struct LaserDamageJob : IJob
        {
            [ReadOnly] public Entity bufferEntity;
            public BufferLookup<HealthChangeBuffer> healthBufferLookup;
            [ReadOnly] public NativeArray<ObjectID> oreBoulderIDs;
            [ReadOnly] public NativeArray<ObjectID> laserWeaponIDs;
            [ReadOnly] public NativeArray<ObjectID> manaRecoveryWeaponIDs;
            [ReadOnly] public ComponentLookup<ObjectDataCD> objectDataLookup;
            [ReadOnly] public ComponentLookup<HealthCD> healthLookup;
            [ReadOnly] public ComponentLookup<EquippedObjectCD> equippedLookup;
            [ReadOnly] public ComponentLookup<LocalTransform> transformLookup;
            [ReadOnly] public BufferLookup<LaserContributor> contributorBufferLookup;
            public ComponentLookup<ManaCD> manaLookup;
            [ReadOnly] public float maxTime;
            [ReadOnly] public float tickInterval;
            [ReadOnly] public bool infiniteOreBoulders;
            public NativeHashMap<Entity, int> pendingDamageThisTick;
            public EntityCommandBuffer ecb;

            public void Execute()
            {
                if (!healthBufferLookup.HasBuffer(bufferEntity)) return;

                var buffer = healthBufferLookup[bufferEntity];

                for (int i = 0; i < buffer.Length; i++)
                {
                    HealthChange change = buffer[i].healthChange;
                    Entity target = change.entity;
                    Entity player = change.causedByEntity;

                    if (change.wasKilled) continue;
                    if (change.amount == 0) continue;
                    if (!IsLaser(player)) continue;
                    if (!IsOreBoulder(target)) continue;
                    if (BoulderAlreadyMarkedForDeath(ref buffer, target)) continue;
                    if (!healthLookup.TryGetComponent(target, out HealthCD health)) continue;

                    int damage = (int)math.ceil(health.maxHealth / (maxTime / tickInterval));
                    damage = math.max(1, damage);

                    pendingDamageThisTick.TryGetValue(target, out int alreadyCommitted);
                    int remainingHealth = health.health - alreadyCommitted;

                    int minHealth = infiniteOreBoulders ? 1 : 0;
                    damage = math.min(damage, remainingHealth - minHealth);

                    if (damage <= 0) continue;

                    pendingDamageThisTick[target] = alreadyCommitted + damage;

                    change.amount = -damage;
                    change.bypassDamageReduction = true;
                    change.bypassMaxDamagePerHit = !infiniteOreBoulders && damage >= remainingHealth;
                    change.skipLootDropOnDestroy = false;
                    buffer[i] = new HealthChangeBuffer { healthChange = change };

                    if (IsManaRecoveryWeapon(player))
                    {
                        if (manaLookup.TryGetComponent(player, out ManaCD mana))
                        {
                            int manaGain = 30;
                            mana.mana = math.min(mana.mana + manaGain, mana.maxMana);
                            manaLookup[player] = mana;
                        }
                    }

                    Entity xpEntity = ecb.CreateEntity();
                    ecb.AddComponent(xpEntity, new AddSkillValueCD
                    {
                        entity = player,
                        skillID = SkillID.Mining,
                        amount = 2
                    });

                    if (!contributorBufferLookup.HasBuffer(target))
                        ecb.AddBuffer<LaserContributor>(target);
                    ecb.AppendToBuffer(target, new LaserContributor { Player = player });

                    if (transformLookup.HasComponent(target))
                    {
                        ecb.AddComponent(player, new LaserHitSoundRequestCD
                        {
                            BoulderPosition = transformLookup[target].Position,
                            TargetBoulder = target
                        });
                    }
                }
            }

            private bool BoulderAlreadyMarkedForDeath(ref DynamicBuffer<HealthChangeBuffer> buffer, Entity target)
            {
                for (int j = 0; j < buffer.Length; j++)
                {
                    HealthChange other = buffer[j].healthChange;
                    if (other.entity == target && other.wasKilled)
                        return true;
                }
                return false;
            }

            private bool IsLaser(Entity player)
            {
                if (!equippedLookup.TryGetComponent(player, out EquippedObjectCD equipped)) return false;
                if (!objectDataLookup.TryGetComponent(equipped.equipmentPrefab, out ObjectDataCD weaponData)) return false;
                return ContainsID(laserWeaponIDs, weaponData.objectID);
            }

            private bool IsOreBoulder(Entity entity)
            {
                if (!objectDataLookup.TryGetComponent(entity, out ObjectDataCD data)) return false;
                return ContainsID(oreBoulderIDs, data.objectID);
            }

            private bool IsManaRecoveryWeapon(Entity player)
            {
                if (!equippedLookup.TryGetComponent(player, out EquippedObjectCD equipped)) return false;
                if (!objectDataLookup.TryGetComponent(equipped.equipmentPrefab, out ObjectDataCD weaponData)) return false;
                return ContainsID(manaRecoveryWeaponIDs, weaponData.objectID);
            }

            private static bool ContainsID(NativeArray<ObjectID> ids, ObjectID id)
            {
                for (int i = 0; i < ids.Length; i++)
                    if (ids[i] == id) return true;
                return false;
            }
        }
    }
}