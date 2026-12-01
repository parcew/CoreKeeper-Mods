using System.Collections.Generic;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;
using MasterFilter.Components;
using MasterFilter.Handlers;
using MasterFilter.Patches;
using MasterFilter.Persistence;
using MasterFilter.Utilities;

namespace MasterFilter.UI
{
    public class MasterFilterUI : MonoBehaviour
    {
        public static MasterFilterUI Instance { get; private set; }

        public MasterFilterSlotUI[] whitelistSlots;
        public MasterFilterSlotUI[] blacklistSlots;

        private static Dictionary<Entity, MultiFilterCD> filterCache = new();

        private EntityManager entityManager;
        private Entity filterEntity;

        void Awake()
        {
            Instance = this;
        }

        public static void ClearCaches()
        {
            filterCache.Clear();
        }

        public static bool HasCachedFilter(Entity entity)
        {
            return filterCache.ContainsKey(entity);
        }

        public static MultiFilterCD GetCachedMultiFilter(Entity entity)
        {
            if (filterCache.TryGetValue(entity, out var data))
                return data;
            return default;
        }

        public void ShowForEntity(Entity entity, World world)
        {
            filterEntity = entity;
            entityManager = world.EntityManager;

            if (filterCache.TryGetValue(entity, out var data))
            {
                UpdateSlotsFromData(data);
            }
            else if (entityManager.HasBuffer<DescriptionBuffer>(entity))
            {
                var buffer = entityManager.GetBuffer<DescriptionBuffer>(entity);
                if (buffer.Length > 0)
                {
                    var bytes = new byte[buffer.Length];
                    for (int i = 0; i < buffer.Length; i++)
                        bytes[i] = buffer[i].Value;

                    if (MultiFilterCodec.TryDecode(bytes, out data))
                    {
                        filterCache[entity] = data;
                        UpdateSlotsFromData(data);
                    }
                }
                else
                {
                    ClearAllSlots();
                }
            }
            else
            {
                ClearAllSlots();
            }

            RequestFreshFilterData(entity);

            gameObject.SetActive(true);
        }

        private void RequestFreshFilterData(Entity entity)
        {
            if (entityManager == null || !entityManager.Exists(entity)) return;

            var rpcEntity = entityManager.CreateEntity();
            entityManager.AddComponentData(rpcEntity, new RequestMultiFilterRPC
            {
                buildingEntity = entity
            });
            entityManager.AddComponent<SendRpcCommandRequest>(rpcEntity);
        }

        private void ClearAllSlots()
        {
            for (int i = 0; i < whitelistSlots.Length; i++)
                whitelistSlots[i].ClearFilter();
            for (int i = 0; i < blacklistSlots.Length; i++)
                blacklistSlots[i].ClearFilter();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void ActivatePicking(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex > 5) return;
            FilterPickingHandler.ActiveSlotIndex = slotIndex;
            Manager.ui.mouse.ToggleFilterPickingMouseMode();
        }

        public void ClearFilterAt(int slotIndex)
        {
            if (slotIndex == 0)
                ClearVanillaFilter();
            else if (slotIndex >= 1 && slotIndex <= 5)
                ClearAdditionalFilter(slotIndex);
        }

        public bool SetFilterSlotFromPicker(int slotIndex, ObjectID objectID, int variation)
        {
            if (FilterConflictChecker.IsDuplicate(entityManager, filterEntity, slotIndex, objectID, variation))
            {
                ShowNegativeFeedback(slotIndex);
                AudioManager.SfxUI(SfxID.menu_denied, 1.15f, false, 1.0f, 0.05f);
                FilterPickingHandler.ActiveSlotIndex = -1;
                Manager.ui.mouse.SetMouseMode(UIMouse.MouseMode.Normal, -1);
                return false;
            }

            bool isWhitelistSlot = slotIndex <= 2;
            bool hasBlacklist = false;
            for (int i = 0; i < blacklistSlots.Length; i++)
            {
                if (blacklistSlots[i].TryGetFilteredObject(out _, out _))
                {
                    hasBlacklist = true;
                    break;
                }
            }

            bool hasWhitelist = false;
            for (int i = 0; i < whitelistSlots.Length; i++)
            {
                if (whitelistSlots[i].TryGetFilteredObject(out _, out _))
                {
                    hasWhitelist = true;
                    break;
                }
            }

            if (isWhitelistSlot && hasBlacklist)
            {
                ShowNegativeFeedback(slotIndex);
                AudioManager.SfxUI(SfxID.menu_denied, 1.15f, false, 1.0f, 0.05f);
                FilterPickingHandler.ActiveSlotIndex = -1;
                Manager.ui.mouse.SetMouseMode(UIMouse.MouseMode.Normal, -1);
                return false;
            }

            if (!isWhitelistSlot && hasWhitelist)
            {
                ShowNegativeFeedback(slotIndex);
                AudioManager.SfxUI(SfxID.menu_denied, 1.15f, false, 1.0f, 0.05f);
                FilterPickingHandler.ActiveSlotIndex = -1;
                Manager.ui.mouse.SetMouseMode(UIMouse.MouseMode.Normal, -1);
                return false;
            }

            if (slotIndex == 0)
                SetVanillaFilter(objectID, variation);
            else if (slotIndex >= 1 && slotIndex <= 5)
                SetAdditionalFilter(slotIndex, objectID, variation);

            return true;
        }

        public void UpdateMultiFilterCache(MultiFilterResponseRPC response)
        {
            var data = new MultiFilterCD
            {
                filterType0 = response.filterType0,
                filterObject0 = response.filterObject0,
                filterVariation0 = response.filterVariation0,
                filterType1 = response.filterType1,
                filterObject1 = response.filterObject1,
                filterVariation1 = response.filterVariation1,
                filterType2 = response.filterType2,
                filterObject2 = response.filterObject2,
                filterVariation2 = response.filterVariation2,
                filterType3 = response.filterType3,
                filterObject3 = response.filterObject3,
                filterVariation3 = response.filterVariation3,
                filterType4 = response.filterType4,
                filterObject4 = response.filterObject4,
                filterVariation4 = response.filterVariation4,
                filterType5 = response.filterType5,
                filterObject5 = response.filterObject5,
                filterVariation5 = response.filterVariation5
            };

            bool hadCache = filterCache.TryGetValue(response.buildingEntity, out var previous);
            bool changed = !hadCache || !previous.Equals(data);

            filterCache[response.buildingEntity] = data;

            if (!changed)
                return;

            if (response.buildingEntity == filterEntity)
                UpdateSlotsFromData(data);

            FilterVisualsRegistry.ForceRefresh(response.buildingEntity);
        }

        public void ShowNegativeFeedback(int slotIndex)
        {
            MasterFilterSlotUI slot = null;
            if (slotIndex == 0 && whitelistSlots.Length > 0)
                slot = whitelistSlots[0];
            else if (slotIndex >= 1 && slotIndex <= 2 && whitelistSlots.Length > slotIndex)
                slot = whitelistSlots[slotIndex];
            else if (slotIndex >= 3 && slotIndex <= 5 && blacklistSlots.Length > slotIndex - 3)
                slot = blacklistSlots[slotIndex - 3];

            if (slot != null)
                slot.PlayNegativeFeedback();
        }

        private void UpdateSlotsFromData(MultiFilterCD data)
        {
            if (whitelistSlots.Length > 0)
                whitelistSlots[0].SetFilter(data.filterType0, data.filterObject0, data.filterVariation0);
            if (whitelistSlots.Length > 1) whitelistSlots[1].SetFilter(data.filterType1, data.filterObject1, data.filterVariation1);
            if (whitelistSlots.Length > 2) whitelistSlots[2].SetFilter(data.filterType2, data.filterObject2, data.filterVariation2);
            if (blacklistSlots.Length > 0) blacklistSlots[0].SetFilter(data.filterType3, data.filterObject3, data.filterVariation3);
            if (blacklistSlots.Length > 1) blacklistSlots[1].SetFilter(data.filterType4, data.filterObject4, data.filterVariation4);
            if (blacklistSlots.Length > 2) blacklistSlots[2].SetFilter(data.filterType5, data.filterObject5, data.filterVariation5);
        }

        private MultiFilterCD GetOrCreateFilterData()
        {
            if (filterCache.TryGetValue(filterEntity, out var data))
                return data;

            return new MultiFilterCD
            {
                filterType0 = FilterType.None,
                filterObject0 = ObjectID.None,
                filterVariation0 = 0,
                filterType1 = FilterType.Whitelist,
                filterObject1 = ObjectID.None,
                filterVariation1 = 0,
                filterType2 = FilterType.Whitelist,
                filterObject2 = ObjectID.None,
                filterVariation2 = 0,
                filterType3 = FilterType.Blacklist,
                filterObject3 = ObjectID.None,
                filterVariation3 = 0,
                filterType4 = FilterType.Blacklist,
                filterObject4 = ObjectID.None,
                filterVariation4 = 0,
                filterType5 = FilterType.Blacklist,
                filterObject5 = ObjectID.None,
                filterVariation5 = 0
            };
        }

        private void SetVanillaFilter(ObjectID objectID, int variation)
        {
            if (entityManager == null || !entityManager.Exists(filterEntity)) return;

            MultiFilterCD data = GetOrCreateFilterData();
            data.filterType0 = objectID != ObjectID.None ? FilterType.Whitelist : FilterType.None;
            data.filterObject0 = objectID;
            data.filterVariation0 = variation;

            filterCache[filterEntity] = data;
            UpdateSlotsFromData(data);
            SendMultiFilterUpdateToServer(data);

            AudioManager.Sfx(SfxTableID.inventorySFXSlotLock, transform.position, 1f, 1f, false, true, AudioManager.MixerGroupEnum.EFFECTS, false, false, null, false, 1f, 0f, 1f, 0f, 0f);
        }

        private void ClearVanillaFilter()
        {
            if (entityManager == null || !entityManager.Exists(filterEntity)) return;

            MultiFilterCD data = GetOrCreateFilterData();
            data.filterType0 = FilterType.None;
            data.filterObject0 = ObjectID.None;
            data.filterVariation0 = 0;

            filterCache[filterEntity] = data;
            UpdateSlotsFromData(data);
            SendMultiFilterUpdateToServer(data);

            AudioManager.SfxUI(SfxID.ui_clear_filter_1_01, 1f, true, 0.14f, 0.02f, false, true, 0.04f);
        }

        private void SetAdditionalFilter(int slotIndex, ObjectID objectID, int variation)
        {
            if (entityManager == null || !entityManager.Exists(filterEntity)) return;

            MultiFilterCD data = GetOrCreateFilterData();
            SetSlot(ref data, slotIndex, (slotIndex < 3) ? FilterType.Whitelist : FilterType.Blacklist, objectID, variation);
            filterCache[filterEntity] = data;
            UpdateSlotsFromData(data);
            SendMultiFilterUpdateToServer(data);

            AudioManager.Sfx(SfxTableID.inventorySFXSlotLock, transform.position, 1f, 1f, false, true, AudioManager.MixerGroupEnum.EFFECTS, false, false, null, false, 1f, 0f, 1f, 0f, 0f);
        }

        private void ClearAdditionalFilter(int slotIndex)
        {
            if (entityManager == null || !entityManager.Exists(filterEntity)) return;

            MultiFilterCD data = GetOrCreateFilterData();
            SetSlot(ref data, slotIndex, (slotIndex < 3) ? FilterType.Whitelist : FilterType.Blacklist, ObjectID.None, 0);
            filterCache[filterEntity] = data;
            UpdateSlotsFromData(data);
            SendMultiFilterUpdateToServer(data);

            AudioManager.SfxUI(SfxID.ui_clear_filter_1_01, 1f, true, 0.14f, 0.02f, false, true, 0.04f);
        }

        private void SendMultiFilterUpdateToServer(MultiFilterCD data)
        {
            if (entityManager == null || !entityManager.Exists(filterEntity)) return;

            var rpcEntity = entityManager.CreateEntity();
            entityManager.AddComponentData(rpcEntity, new MultiFilterUpdateRPC
            {
                buildingEntity = filterEntity,
                filterType0 = data.filterType0,
                filterObject0 = data.filterObject0,
                filterVariation0 = data.filterVariation0,
                filterType1 = data.filterType1,
                filterObject1 = data.filterObject1,
                filterVariation1 = data.filterVariation1,
                filterType2 = data.filterType2,
                filterObject2 = data.filterObject2,
                filterVariation2 = data.filterVariation2,
                filterType3 = data.filterType3,
                filterObject3 = data.filterObject3,
                filterVariation3 = data.filterVariation3,
                filterType4 = data.filterType4,
                filterObject4 = data.filterObject4,
                filterVariation4 = data.filterVariation4,
                filterType5 = data.filterType5,
                filterObject5 = data.filterObject5,
                filterVariation5 = data.filterVariation5
            });
            entityManager.AddComponent<SendRpcCommandRequest>(rpcEntity);
        }

        private static void SetSlot(ref MultiFilterCD data, int index, FilterType type, ObjectID id, int variation)
        {
            switch (index)
            {
                case 1: data.filterType1 = type; data.filterObject1 = id; data.filterVariation1 = variation; break;
                case 2: data.filterType2 = type; data.filterObject2 = id; data.filterVariation2 = variation; break;
                case 3: data.filterType3 = type; data.filterObject3 = id; data.filterVariation3 = variation; break;
                case 4: data.filterType4 = type; data.filterObject4 = id; data.filterVariation4 = variation; break;
                case 5: data.filterType5 = type; data.filterObject5 = id; data.filterVariation5 = variation; break;
            }
        }

        public static void RequestFreshFilterDataStatic(Entity entity, World world)
        {
            if (world == null) return;
            var em = world.EntityManager;
            if (!em.Exists(entity)) return;

            var rpcEntity = em.CreateEntity();
            em.AddComponentData(rpcEntity, new RequestMultiFilterRPC { buildingEntity = entity });
            em.AddComponent<SendRpcCommandRequest>(rpcEntity);
        }
    }
}