using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using Inventory;
using HorizonCraft.Components;

namespace HorizonCraft.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(InventorySystemGroup))]
    public partial class TemporarySlotCleanupSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            if (!isServer) return;
            var em = EntityManager;

            var query = SystemAPI.QueryBuilder()
                .WithAll<TemporaryCraftSlotsCD, InventoryBuffer, ContainedObjectsBuffer>()
                .Build();
            var entities = query.ToEntityArray(Allocator.Temp);

            foreach (var entity in entities)
            {
                var slotInfo = em.GetComponentData<TemporaryCraftSlotsCD>(entity);
                var inventoryBuffer = em.GetBuffer<InventoryBuffer>(entity);
                var containedBuffer = em.GetBuffer<ContainedObjectsBuffer>(entity);

                for (int s = slotInfo.StartIndex + slotInfo.Count - 1; s >= slotInfo.StartIndex; s--)
                {
                    if (s < containedBuffer.Length)
                    {
                        var tempContent = containedBuffer[s];
                        if (tempContent.objectID != ObjectID.None)
                        {
                            var databaseCD = SystemAPI.GetSingleton<PugDatabase.DatabaseBankCD>();
                            var skillTalents = SystemAPI.GetSingleton<SkillTalentsTableCD>();
                            var upgradeCosts = SystemAPI.GetSingleton<UpgradeCostsTableCD>();
                            var inventoryAuxData = SystemAPI.GetSingleton<InventoryAuxDataSystemDataCD>();
                            var shared = new InventoryHandlerShared(ref this.CheckedStateRef, databaseCD, skillTalents, upgradeCosts, inventoryAuxData);
                            var ecb = CreateCommandBuffer();
                            shared.Update(ref this.CheckedStateRef, ecb, SystemAPI.GetSingleton<NetworkTime>());

                            bool returned = false;
                            var chestQuery = SystemAPI.QueryBuilder()
                                .WithAll<InventoryAutoTransferEnabledCD, LocalTransform, ContainedObjectsBuffer>()
                                .Build();
                            var chestEntities = chestQuery.ToEntityArray(Allocator.Temp);

                            for (int i = 0; i < chestEntities.Length && !returned; i++)
                            {
                                var chestEntity = chestEntities[i];
                                if (!shared.containedObjectsBufferLookup.HasBuffer(chestEntity)) continue;
                                if (InventoryUtility.TryMove(in shared, entity, s, chestEntity, -1, -1, tempContent.amount, false, false))
                                    returned = true;
                            }

                            if (!returned && em.HasComponent<LocalTransform>(entity))
                            {
                                float3 dropPos = em.GetComponentData<LocalTransform>(entity).Position;
                                var droppedItem = new ContainedObjectsBuffer { objectData = tempContent.objectData, auxDataIndex = tempContent.auxDataIndex };
                                EntityUtility.DropNewEntity(ecb, droppedItem, dropPos, databaseCD.databaseBankBlob, Entity.Null, false);
                            }
                            else if (!returned)
                            {
                                containedBuffer[s] = default;
                            }

                            chestEntities.Dispose();
                        }
                    }
                }

                for (int s = slotInfo.StartIndex + slotInfo.Count - 1; s >= slotInfo.StartIndex; s--)
                {
                    if (s < containedBuffer.Length)
                        containedBuffer.RemoveAt(s);
                }
                for (int b = inventoryBuffer.Length - 1; b >= 0; b--)
                {
                    if (inventoryBuffer[b].startIndex >= slotInfo.StartIndex &&
                        inventoryBuffer[b].startIndex < slotInfo.StartIndex + slotInfo.Count)
                        inventoryBuffer.RemoveAt(b);
                }

                em.RemoveComponent<TemporaryCraftSlotsCD>(entity);
            }

            entities.Dispose();
            base.OnUpdate();
        }
    }
}