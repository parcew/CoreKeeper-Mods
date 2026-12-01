using HarmonyLib;
using UnityEngine;
using MasterFilter.UI;
using MasterFilter.Handlers;

namespace MasterFilter.Patches
{
    [HarmonyPatch(typeof(UIMouse), "UpdateMouseUIInput")]
    public static class FilterPickingPatch
    {
        static bool Prefix(UIMouse __instance)
        {
            if (__instance.mouseMode != UIMouse.MouseMode.FilterPicking)
                return true;

            if (!Input.GetMouseButtonDown(0))
                return true;

            var player = Manager.main.player;
            var building = player?.GetActiveFilteringBuilding() as EntityMonoBehaviour;
            if (building == null) return true;

            var selectedUI = Manager.ui.currentSelectedUIElement as InventorySlotUI;
            if (selectedUI == null) return true;

            var objectData = selectedUI.GetObjectData();
            if (objectData.objectID == ObjectID.None) return true;

            int index = FilterPickingHandler.ActiveSlotIndex;
            if (index < 0 || index > 5) return true;

            if (MasterFilterUI.Instance == null) return true;

            bool success = MasterFilterUI.Instance.SetFilterSlotFromPicker(index, objectData.objectID, objectData.variation);
            if (!success)
            {
                return false;
            }

            AudioManager.Sfx(SfxTableID.inventorySFXSlotLock, __instance.transform.position, 1f, 1f, false, true, AudioManager.MixerGroupEnum.EFFECTS, false, false, null, false, 1f, 0f, 1f, 0f, 0f);
            __instance.SetMouseMode(UIMouse.MouseMode.Normal, -1);
            FilterPickingHandler.ActiveSlotIndex = -1;
            return false;
        }
    }
}