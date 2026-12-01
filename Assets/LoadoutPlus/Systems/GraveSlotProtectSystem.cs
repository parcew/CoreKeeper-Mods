using Unity.Entities;
using Inventory;

namespace LoadoutPlus.Systems
{
    [UpdateInGroup(typeof(InventorySystemGroup))]
    [UpdateBefore(typeof(InventoryUpdateSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class GraveSlotProtectSystem : PugSimulationSystemBase
    {
        private EntityQuery inventoryChangeBufferQuery;

        protected override void OnCreate()
        {
            inventoryChangeBufferQuery = GetEntityQuery(ComponentType.ReadOnly<InventoryChangeBuffer>());
            RequireForUpdate(inventoryChangeBufferQuery);
        }

        protected override void OnUpdate()
        {
            if (inventoryChangeBufferQuery.IsEmpty) return;
            Entity changeBufferEntity = inventoryChangeBufferQuery.GetSingletonEntity();
            DynamicBuffer<InventoryChangeBuffer> changes = EntityManager.GetBuffer<InventoryChangeBuffer>(changeBufferEntity);
            if (changes.Length == 0) return;

            var claimedByPlayerLookup = GetComponentLookup<ClaimedByPlayerGuidCD>(true);
            var inventoryBufferLookup = GetBufferLookup<InventoryBuffer>(true);
            var containedObjectsLookup = GetBufferLookup<ContainedObjectsBuffer>(true);

            for (int i = changes.Length - 1; i >= 0; i--)
            {
                InventoryChangeData data = changes[i].inventoryChangeData;
                if (data.inventoryAction != InventoryAction.MoveInventory) continue;

                Entity from = data.inventory1;
                Entity to = data.entityOrInventory2;
                if (from == Entity.Null || to == Entity.Null) continue;

                if (!claimedByPlayerLookup.HasComponent(from)) continue;
                if (!inventoryBufferLookup.HasBuffer(to) || !containedObjectsLookup.HasBuffer(to)) continue;
                if (!containedObjectsLookup.HasBuffer(from)) continue;

                DynamicBuffer<InventoryBuffer> invContainers = inventoryBufferLookup[to];
                DynamicBuffer<ContainedObjectsBuffer> containedTo = containedObjectsLookup[to];
                DynamicBuffer<ContainedObjectsBuffer> containedFrom = containedObjectsLookup[from];

                if (invContainers.Length == 0) continue;
                InventoryBuffer mainContainer = invContainers[0];
                int mainStart = mainContainer.startIndex;
                int mainEnd = mainStart + mainContainer.size - 1;

                changes.RemoveAt(i);

                int nextFreeSlot = data.index3;
                for (int slotFrom = 0; slotFrom < containedFrom.Length; slotFrom++)
                {
                    if (containedFrom[slotFrom].objectID == ObjectID.None) continue;

                    while (nextFreeSlot <= mainEnd &&
                           nextFreeSlot < containedTo.Length &&
                           containedTo[nextFreeSlot].objectID != ObjectID.None)
                    {
                        nextFreeSlot++;
                    }

                    if (nextFreeSlot > mainEnd || nextFreeSlot >= containedTo.Length)
                        break;

                    changes.Add(new InventoryChangeBuffer
                    {
                        inventoryChangeData = Create.Swap(from, to, slotFrom, nextFreeSlot),
                        playerEntity = to
                    });
                    nextFreeSlot++;
                }
            }
        }
    }
}