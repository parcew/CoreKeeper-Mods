using HarmonyLib;
using LoadoutPlus.Components;

namespace LoadoutPlus.Patches
{
    [HarmonyPatch(typeof(EquipmentHandler), "UpdateEquipmentPreset")]
    public static class EquipmentPresetPatch
    {
        private static void Postfix(EquipmentHandler __instance, int presetIndex)
        {
            try
            {
                if (__instance == null) return;
                if (__instance.bagInventoryHandler == null) return;
                if (__instance.bagInventoryHandler.entityMonoBehaviour == null) return;

                var entity = __instance.bagInventoryHandler.entityMonoBehaviour.entity;
                var world = __instance.bagInventoryHandler.entityMonoBehaviour.world;

                if (world == null || !world.IsCreated) return;

                var em = world.EntityManager;

                if (!em.Exists(entity)) return;
                if (!em.HasBuffer<EquipmentPresetsBuffer>(entity)) return;
                if (!em.HasBuffer<ContainedObjectsBuffer>(entity)) return;

                var presets = em.GetBuffer<EquipmentPresetsBuffer>(entity);
                if (presetIndex < 0 || presetIndex >= presets.Length) return;

                var contained = em.GetBuffer<ContainedObjectsBuffer>(entity);
                var equipment = presets[presetIndex].equipment;

                if (equipment.bagIndex >= 0 && equipment.bagIndex < contained.Length)
                {
                    __instance.bagInventoryHandler.SetStartPosInBuffer(equipment.bagIndex);
                }

                if (__instance.lanternInventoryHandler != null
                    && equipment.lanternIndex >= 0 && equipment.lanternIndex < contained.Length)
                {
                    __instance.lanternInventoryHandler.SetStartPosInBuffer(equipment.lanternIndex);
                }

                if (__instance.petInventoryHandler != null && em.HasComponent<LoadoutPetSlotsCD>(entity))
                {
                    var petSlots = em.GetComponentData<LoadoutPetSlotsCD>(entity);
                    int petSlot = presetIndex switch
                    {
                        0 => petSlots.Preset1Pet,
                        1 => petSlots.Preset2Pet,
                        _ => petSlots.Preset3Pet,
                    };

                    if (petSlot >= 0 && petSlot < contained.Length)
                    {
                        __instance.petInventoryHandler.SetStartPosInBuffer(petSlot);
                    }
                }

                var equipmentUI = Manager.ui?.equipmentInventoryUI;
                if (equipmentUI != null && equipmentUI.itemSlots != null)
                {
                    foreach (var slot in equipmentUI.itemSlots)
                    {
                        if (slot == null) continue;

                        if (slot.slotType == ItemSlotsUIType.BagSlot ||
                            slot.slotType == ItemSlotsUIType.LanternSlot ||
                            slot.slotType == ItemSlotsUIType.PetSlot)
                        {
                            slot.UpdateSlot();
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"[LoadoutPlus] EquipmentPresetPatch.Postfix caught an exception (presetIndex={presetIndex}): {ex}");
            }
        }
    }
}