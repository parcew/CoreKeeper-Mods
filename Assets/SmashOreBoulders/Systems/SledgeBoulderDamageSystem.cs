using Unity.Entities;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using SmashOreBoulders.Components;

namespace SmashOreBoulders.Systems
{
    [UpdateInGroup(typeof(UpdateHealthSystemGroup))]
    [UpdateBefore(typeof(UpdateHealthFromBufferSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class SledgeBoulderDamageSystem : PugSimulationSystemBase
    {
        private NativeArray<ObjectID> oreBoulderIDs;
        private NativeArray<ObjectID> sledgeIDs;
        private BufferLookup<HealthChangeBuffer> healthBufferLookup;
        private ComponentLookup<ObjectDataCD> objectDataLookup;
        private ComponentLookup<HealthCD> healthLookup;
        private ComponentLookup<EquippedObjectCD> equippedLookup;
        private EntityQuery healthBufferQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            healthBufferQuery = GetEntityQuery(typeof(HealthChangeBuffer));
            RequireForUpdate(healthBufferQuery);

            healthBufferLookup = GetBufferLookup<HealthChangeBuffer>(false);
            objectDataLookup = GetComponentLookup<ObjectDataCD>(true);
            healthLookup = GetComponentLookup<HealthCD>(true);
            equippedLookup = GetComponentLookup<EquippedObjectCD>(true);

            var boulderList = new FixedList128Bytes<ObjectID>
            {
                ObjectID.CopperOreBoulder, ObjectID.TinOreBoulder, ObjectID.IronOreBoulder,
                ObjectID.GoldOreBoulder, ObjectID.ScarletOreBoulder, ObjectID.OctarineOreBoulder,
                ObjectID.GalaxiteOreBoulder, ObjectID.SolariteOreBoulder, ObjectID.PandoriumOreBoulder,
                ObjectID.ReluciteOreBoulder
            };
            oreBoulderIDs = new NativeArray<ObjectID>(boulderList.Length, Allocator.Persistent);
            for (int i = 0; i < boulderList.Length; i++)
                oreBoulderIDs[i] = boulderList[i];

            var sledgeList = new FixedList128Bytes<ObjectID>
            {
                ObjectID.CopperSledge, ObjectID.TinSledge, ObjectID.IronSledge,
                ObjectID.ScarletSledge, ObjectID.OctarineSledge, ObjectID.GalaxiteSledge
            };
            sledgeIDs = new NativeArray<ObjectID>(sledgeList.Length, Allocator.Persistent);
            for (int i = 0; i < sledgeList.Length; i++)
                sledgeIDs[i] = sledgeList[i];
        }

        protected override void OnDestroy()
        {
            if (oreBoulderIDs.IsCreated) oreBoulderIDs.Dispose();
            if (sledgeIDs.IsCreated) sledgeIDs.Dispose();
            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            healthBufferLookup.Update(ref CheckedStateRef);
            objectDataLookup.Update(ref CheckedStateRef);
            healthLookup.Update(ref CheckedStateRef);
            equippedLookup.Update(ref CheckedStateRef);

            if (!SystemAPI.TryGetSingletonEntity<HealthChangeBuffer>(out var bufferEntity)) return;

            var ecbSystem = World.GetExistingSystemManaged<EndSimulationEntityCommandBufferSystem>();
            var ecb = ecbSystem.CreateCommandBuffer();

            var job = new SledgeCheckJob
            {
                bufferEntity = bufferEntity,
                healthBufferLookup = healthBufferLookup,
                oreBoulderIDs = oreBoulderIDs,
                sledgeIDs = sledgeIDs,
                objectDataLookup = objectDataLookup,
                healthLookup = healthLookup,
                equippedLookup = equippedLookup,
                ecb = ecb
            };

            Dependency = job.Schedule(Dependency);
            ecbSystem.AddJobHandleForProducer(Dependency);
        }

        [BurstCompile]
        private struct SledgeCheckJob : IJob
        {
            [ReadOnly] public Entity bufferEntity;
            public BufferLookup<HealthChangeBuffer> healthBufferLookup;
            [ReadOnly] public NativeArray<ObjectID> oreBoulderIDs;
            [ReadOnly] public NativeArray<ObjectID> sledgeIDs;
            [ReadOnly] public ComponentLookup<ObjectDataCD> objectDataLookup;
            [ReadOnly] public ComponentLookup<HealthCD> healthLookup;
            [ReadOnly] public ComponentLookup<EquippedObjectCD> equippedLookup;
            public EntityCommandBuffer ecb;

            public void Execute()
            {
                if (!healthBufferLookup.HasBuffer(bufferEntity)) return;

                var buffer = healthBufferLookup[bufferEntity];
                var sledgePlayers = new NativeHashSet<Entity>(1, Allocator.Temp);

                for (int i = 0; i < buffer.Length; i++)
                {
                    HealthChange change = buffer[i].healthChange;
                    Entity target = change.entity;
                    Entity player = change.causedByEntity;

                    if (!IsSledge(player)) continue;
                    if (!IsOreBoulder(target)) continue;

                    if (healthLookup.TryGetComponent(target, out HealthCD health))
                    {
                        change.amount = -health.health;
                        change.wasKilled = true;
                        change.bypassDamageReduction = true;
                        change.bypassMaxDamagePerHit = true;
                        change.skipLootDropOnDestroy = true;

                        ecb.RemoveComponent<DropsLootWhenDamagedCD>(target);
                        ecb.RemoveComponent<ImmuneToSkipLootDropCD>(target);
                        ecb.AddComponent(target, new ShouldDropBoulderItem { Player = player });

                        buffer[i] = new HealthChangeBuffer { healthChange = change };
                        sledgePlayers.Add(player);
                    }
                }

                if (sledgePlayers.Count > 0)
                {
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        HealthChange change = buffer[i].healthChange;
                        if (!sledgePlayers.Contains(change.causedByEntity)) continue;
                        if (IsOreBoulder(change.entity)) continue;

                        change = new HealthChange
                        {
                            entity = change.entity,
                            causedByEntity = change.causedByEntity,
                            amount = 0,
                            bypassMaxDamagePerHit = false,
                            skipWallAndRootsLootDropOnDestroy = false,
                            skipLootDropOnDestroy = true,
                            skipLootDropIfDestroyPlants = false,
                            wasKnockedBack = false,
                            bypassDamageReduction = false,
                            pullLootToPlayer = false,
                            wasKilled = false,
                            damagedByExplosion = false,
                            applyToNonPredicted = false
                        };

                        ecb.RemoveComponent<DropsLootWhenDamagedCD>(change.entity);
                        ecb.RemoveComponent<DamageEffectCD>(change.entity);
                        ecb.RemoveComponent<DamageTakenTriggerCD>(change.entity);

                        buffer[i] = new HealthChangeBuffer { healthChange = change };
                    }
                }

                sledgePlayers.Dispose();
            }

            private bool IsSledge(Entity player)
            {
                if (!equippedLookup.TryGetComponent(player, out EquippedObjectCD equipped)) return false;
                return objectDataLookup.TryGetComponent(equipped.equipmentPrefab, out ObjectDataCD weaponData)
                       && ContainsID(sledgeIDs, weaponData.objectID);
            }

            private bool IsOreBoulder(Entity entity)
            {
                return objectDataLookup.TryGetComponent(entity, out ObjectDataCD data)
                       && ContainsID(oreBoulderIDs, data.objectID);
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