using Unity.Entities;
using UnityEngine;
using LoadoutPlus.Components;

namespace LoadoutPlus.Utilities
{
    public static class LoadoutSlotsInitializer
    {
        public static void Initialize(Entity entity, GameObject authoringData, EntityManager em)
        {
            if (!authoringData.TryGetComponent<PlayerAuthoring>(out _)) return;
            if (em.HasComponent<LoadoutPetSlotsCD>(entity)) return;
            if (!em.HasBuffer<EquipmentPresetsBuffer>(entity)) return;
            if (!em.HasBuffer<ContainedObjectsBuffer>(entity)) return;
            if (!em.HasBuffer<InventoryBuffer>(entity)) return;

            var presets = em.GetBuffer<EquipmentPresetsBuffer>(entity);
            if (presets.Length < 3) return;

            var invBuffers = em.GetBuffer<InventoryBuffer>(entity);
            var contained = em.GetBuffer<ContainedObjectsBuffer>(entity);

            int preset1Pet = em.HasComponent<PetOwnerCD>(entity)
                ? em.GetComponentData<PetOwnerCD>(entity).SlotIndex
                : -1;

            int p2Bag = contained.Length; contained.Add(default);
            int p2Lantern = contained.Length; contained.Add(default);
            int p2Pet = contained.Length; contained.Add(default);
            int p3Bag = contained.Length; contained.Add(default);
            int p3Lantern = contained.Length; contained.Add(default);
            int p3Pet = contained.Length; contained.Add(default);

            invBuffers.Add(new InventoryBuffer
            {
                sizeX = 1,
                sizeY = 0,
                maxSize = 3,
                extraInventorySizeSlot = -1,
                startIndex = p2Bag
            });
            invBuffers.Add(new InventoryBuffer
            {
                sizeX = 1,
                sizeY = 0,
                maxSize = 3,
                extraInventorySizeSlot = -1,
                startIndex = p3Bag
            });

            var equip1 = presets[1].equipment;
            equip1.bagIndex = p2Bag;
            equip1.lanternIndex = p2Lantern;
            presets[1] = new EquipmentPresetsBuffer { equipment = equip1 };

            var equip2 = presets[2].equipment;
            equip2.bagIndex = p3Bag;
            equip2.lanternIndex = p3Lantern;
            presets[2] = new EquipmentPresetsBuffer { equipment = equip2 };

            em.AddComponentData(entity, new LoadoutPetSlotsCD
            {
                Preset1Pet = preset1Pet,
                Preset2Pet = p2Pet,
                Preset3Pet = p3Pet
            });
        }
    }
}