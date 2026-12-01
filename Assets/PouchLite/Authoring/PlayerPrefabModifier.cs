using Unity.Entities;
using UnityEngine;

using PouchLite.Components;

namespace PouchLite.Authoring
{
    public static class PlayerPrefabModifier
    {
        private const int BasePouchSlots = 4;
        private const int TotalPouchSlots = 8;

        public static void OnObjectTypeAdded(Entity entity, GameObject authoringData, EntityManager entityManager)
        {
            if (!PouchLiteMod.ShouldPouchLiteRun) return;
            if (entityManager.HasComponent<PouchLiteSlotsData>(entity)) return;
            if (!authoringData.TryGetComponent<PlayerAuthoring>(out _)) return;
            if (!entityManager.HasBuffer<ContainedObjectsBuffer>(entity)) return;
            if (!entityManager.HasBuffer<InventoryBuffer>(entity)) return;

            var containedBuffer = entityManager.GetBuffer<ContainedObjectsBuffer>(entity);
            var inventoryBuffer = entityManager.GetBuffer<InventoryBuffer>(entity);

            var data = new PouchLiteSlotsData();
            data.EquipSlotIndices.SetAll(-1);
            data.ContentInventoryIndices.SetAll(-1);

            if (entityManager.HasComponent<EquipmentCD>(entity))
            {
                var eq = entityManager.GetComponentData<EquipmentCD>(entity);
                for (int i = 0; i < BasePouchSlots; i++)
                {
                    int idx = eq.GetPouchSlotIndex(i);
                    if (idx >= 0 && idx < containedBuffer.Length)
                        data.EquipSlotIndices[i] = idx;
                }
            }

            bool wasLegacy = entityManager.HasComponent<PouchExpansionCD>(entity);

            if (wasLegacy)
            {
                var legacy = entityManager.GetComponentData<PouchExpansionCD>(entity);

                bool ok4 = legacy.pouch5ExtraSlot >= 0
                        && legacy.pouch5ExtraSlot < containedBuffer.Length
                        && legacy.pouch5InventoryIndex >= 0
                        && legacy.pouch5InventoryIndex < inventoryBuffer.Length;

                bool ok5 = legacy.pouch6ExtraSlot >= 0
                        && legacy.pouch6ExtraSlot < containedBuffer.Length
                        && legacy.pouch6InventoryIndex >= 0
                        && legacy.pouch6InventoryIndex < inventoryBuffer.Length;

                if (ok4)
                {
                    var buf = inventoryBuffer[legacy.pouch5InventoryIndex];
                    if (buf.extraSize <= 0)
                    {
                        buf.extraSize = 10;
                        buf.maxSize = 10;
                        inventoryBuffer[legacy.pouch5InventoryIndex] = buf;
                    }

                    data.EquipSlotIndices[4] = legacy.pouch5ExtraSlot;
                    data.ContentInventoryIndices[4] = legacy.pouch5InventoryIndex;
                }

                if (ok5)
                {
                    var buf = inventoryBuffer[legacy.pouch6InventoryIndex];
                    if (buf.extraSize <= 0)
                    {
                        buf.extraSize = 10;
                        buf.maxSize = 10;
                        inventoryBuffer[legacy.pouch6InventoryIndex] = buf;
                    }

                    data.EquipSlotIndices[5] = legacy.pouch6ExtraSlot;
                    data.ContentInventoryIndices[5] = legacy.pouch6InventoryIndex;
                }

                Debug.Log($"[PouchLite] Legacy migration: ok4={ok4} ok5={ok5}");
            }

            for (int i = BasePouchSlots; i < TotalPouchSlots; i++)
            {
                if (data.EquipSlotIndices[i] >= 0 && data.ContentInventoryIndices[i] >= 0)
                    continue;

                int equipIndex = containedBuffer.Length;
                containedBuffer.Add(default);

                int contentStart = containedBuffer.Length;
                for (int s = 0; s < 10; s++)
                    containedBuffer.Add(default);

                inventoryBuffer.Add(new InventoryBuffer
                {
                    sizeX = 10,
                    sizeY = 0,
                    maxSize = 10,
                    extraSize = 10,
                    extraInventorySizeSlot = equipIndex,
                    startIndex = contentStart
                });

                data.EquipSlotIndices[i] = equipIndex;
                data.ContentInventoryIndices[i] = inventoryBuffer.Length - 1;
            }

            if (wasLegacy)
                entityManager.RemoveComponent<PouchExpansionCD>(entity);

            entityManager.AddComponentData(entity, data);
        }
    }
}