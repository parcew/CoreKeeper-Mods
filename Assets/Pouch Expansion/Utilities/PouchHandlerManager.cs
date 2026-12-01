using System.Collections.Generic;
using Unity.Entities;
using PouchExpansion.Components;

namespace PouchExpansion.Utilities
{
    public static class PouchHandlerManager
    {
        private class PlayerCache
        {
            public InventoryHandler[] ExtraEquip = new InventoryHandler[12];
            public InventoryHandler[] ExtraContent = new InventoryHandler[12];
        }

        private static readonly Dictionary<Entity, PlayerCache> _cache = new Dictionary<Entity, PlayerCache>();

        private static PlayerCache GetOrCreate(PlayerController player)
        {
            if (player == null) return null;
            var entity = player.entity;
            if (_cache.TryGetValue(entity, out var c)) return c;
            var cache = new PlayerCache();
            _cache[entity] = cache;
            return cache;
        }

        public static void Clear() => _cache.Clear();

        public static void CleanupDestroyed(EntityManager em)
        {
            var toRemove = new List<Entity>();
            foreach (var kv in _cache)
                if (!em.Exists(kv.Key)) toRemove.Add(kv.Key);
            foreach (var e in toRemove) _cache.Remove(e);
        }

        public static InventoryHandler GetEquipHandler(PlayerController player, int index)
        {
            if (player == null || index < 0 || index >= 16) return null;

            if (index < 4)
            {
                var vanilla = player.equipmentHandler.pouchInventoryHandlers;
                return (vanilla.Length > index) ? vanilla[index] : null;
            }

            var cache = GetOrCreate(player);
            int extra = index - 4;
            if (cache.ExtraEquip[extra] == null) RefreshAllHandlers(player);
            return cache.ExtraEquip[extra];
        }

        public static InventoryHandler GetContentHandler(PlayerController player, int index)
        {
            if (player == null || index < 0 || index >= 16) return null;

            if (index < 4)
            {
                var vanilla = player.equipmentHandler.pouchInventorySlotsHandlers;
                return (vanilla.Length > index) ? vanilla[index] : null;
            }

            var cache = GetOrCreate(player);
            int extra = index - 4;
            if (cache.ExtraContent[extra] == null) RefreshAllHandlers(player);
            return cache.ExtraContent[extra];
        }

        public static void RefreshAllHandlers(PlayerController player)
        {
            if (player == null) return;
            var entityMono = (EntityMonoBehaviour)player;
            var cache = GetOrCreate(player);
            if (cache == null) return;

            var em = entityMono.world.EntityManager;

            if (!em.HasComponent<PouchExpansionSlotsData>(entityMono.entity))
                return;

            if (!em.HasBuffer<InventoryBuffer>(entityMono.entity))
                return;

            if (!em.HasBuffer<ContainedObjectsBuffer>(entityMono.entity))
                return;

            var data = em.GetComponentData<PouchExpansionSlotsData>(entityMono.entity);
            var invBuffer = em.GetBuffer<InventoryBuffer>(entityMono.entity);
            var contBuffer = em.GetBuffer<ContainedObjectsBuffer>(entityMono.entity);

            for (int i = 4; i < 16; i++)
            {
                int equipIdx = data.EquipSlotIndices[i];
                int contentIdx = data.ContentInventoryIndices[i];

                bool equipValid = equipIdx >= 0 && equipIdx < contBuffer.Length;
                bool contentValid = contentIdx >= 0 && contentIdx < invBuffer.Length;

                if (equipValid)
                {
                    cache.ExtraEquip[i - 4] = new InventoryHandler(entityMono, entityMono.world, equipIdx, 1, 1);
                }
                else
                {
                    cache.ExtraEquip[i - 4] = null;
                }

                if (contentValid)
                {
                    var contentHandler = new InventoryHandler(entityMono, entityMono.world, false, contentIdx, false);

                    int realSize = 0;

                    if (cache.ExtraEquip[i - 4] != null)
                    {
                        var pouchItem = cache.ExtraEquip[i - 4].GetContainedObjectData(0);
                        if (pouchItem.objectID != ObjectID.None &&
                            PugDatabase.HasComponent<ExtraInventoryCD>(pouchItem.objectID, 0))
                        {
                            var extraInv = PugDatabase.GetComponent<ExtraInventoryCD>(pouchItem.objectID);
                            if (extraInv.size > 0)
                                realSize = extraInv.size;
                        }
                    }

                    if (realSize <= 0)
                        realSize = contentHandler.size > 0 ? contentHandler.size : 10;

                    if (realSize > contentHandler.size && contentHandler.size > 0)
                        realSize = contentHandler.size;

                    contentHandler.size = realSize;
                    contentHandler.maxSize = realSize;
                    cache.ExtraContent[i - 4] = contentHandler;
                }
                else
                {
                    cache.ExtraContent[i - 4] = null;
                }
            }
        }

        public static void RegisterEquippedIndex(PlayerController player, int pouchIndex, int equipIndex)
        {
            if (player == null || pouchIndex < 4 || pouchIndex >= 16) return;
            var entityMono = (EntityMonoBehaviour)player;
            var em = entityMono.world.EntityManager;
            if (!em.HasComponent<PouchExpansionSlotsData>(entityMono.entity)) return;
            if (!em.HasBuffer<InventoryBuffer>(entityMono.entity)) return;

            var data = em.GetComponentData<PouchExpansionSlotsData>(entityMono.entity);
            data.EquipSlotIndices[pouchIndex] = equipIndex;

            var invBuffer = em.GetBuffer<InventoryBuffer>(entityMono.entity);
            for (int b = 0; b < invBuffer.Length; b++)
            {
                if (invBuffer[b].extraInventorySizeSlot == equipIndex)
                {
                    data.ContentInventoryIndices[pouchIndex] = b;
                    break;
                }
            }

            em.SetComponentData(entityMono.entity, data);
        }
    }
}