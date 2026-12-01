using HarmonyLib;
using System.Collections.Generic;
using PouchLite;
using PouchLite.Components;
using PouchLite.Utilities;
using UnityEngine;

namespace PouchExpansion.Patches
{
    internal static class PouchConstants
    {
        public const int VanillaPouchCount = 4;
        public const int ExtraPouchCount = 4;
        public const int TotalPouchCount = VanillaPouchCount + ExtraPouchCount;
    }

    [HarmonyPatch(typeof(CharacterWindowUI), "ToggleStatsWindow")]
    public static class CharacterWindowToggleStatsPatch
    {
        static void Prefix(CharacterWindowUI __instance)
        {
            if (!__instance.statsWindow.gameObject.activeSelf)
            {
                PouchesWindowExternalClose.HidePouchesWindow();
            }
        }
    }

    [HarmonyPatch(typeof(PetTalentsWindow), "ToggleTalentWindow")]
    public static class PetTalentsWindowTogglePatch
    {
        static void Prefix(PetTalentsWindow __instance)
        {
            if (!__instance.isShowing)
            {
                PouchesWindowExternalClose.HidePouchesWindow();
            }
        }
    }

    [HarmonyPatch(typeof(InventorySlotUI), "TryToSendItemToOtherInventoryOrEquip")]
    public static class InventorySlotUITryToSendPouchPatch
    {
        static bool Prefix(InventorySlotUI __instance, ref bool __result)
        {
            PlayerController player = Manager.main.player;
            if (player == null) return true;

            var idxComp = __instance.GetComponent<PouchSlotIndex>();
            if (idxComp != null)
            {
                var handler = PouchHandlerManager.GetEquipHandler(player, idxComp.pouchIndex);
                if (handler != null && handler.HasObject(0))
                {
                    handler.MoveAllToOrDrop(player, 0, player.playerInventoryHandler, player.transform.position, -1);
                    PouchHandlerManager.RefreshAllHandlers(player);
                    PouchesWindowExpansion.InitializeContentContainers();

                    AudioManager.SfxUI(SfxID.uiPickup, 0.4f, true, 1f, 0.1f, false, true, 0f);

                    __result = true;
                    return false;
                }
                __result = false;
                return false;
            }

            InventoryHandler sourceHandler = __instance.GetInventoryHandler();
            int sourceIndex = __instance.inventorySlotIndex;
            if (sourceHandler == null) return true;

            ObjectDataCD objectData = sourceHandler.GetObjectData(sourceIndex);
            if (objectData.objectID == ObjectID.None) return true;

            ObjectInfo objectInfo = PugDatabase.GetObjectInfo(objectData.objectID, 0);
            if (objectInfo == null || objectInfo.objectType != ObjectType.Pouch) return true;

            var vanilla = player.equipmentHandler.pouchInventoryHandlers;
            for (int i = 0; i < PouchConstants.VanillaPouchCount && i < vanilla.Length; i++)
            {
                if (vanilla[i] != null && !vanilla[i].HasObject(0))
                    return true;
            }

            if (PouchLiteMod.UIInstance != null
                && PouchLiteMod.UIInstance.gameObject != null
                && PouchLiteMod.UIInstance.activeInHierarchy)
            {
                if (TryPlacePouchInExpandedUI(sourceHandler, sourceIndex, player))
                {
                    AudioManager.SfxUI(SfxID.uiPickup, 0.4f, true, 1f, 0.1f, false, true, 0f);

                    __result = true;
                    return false;
                }
            }

            return true;
        }

        private static bool TryPlacePouchInExpandedUI(InventoryHandler sourceHandler, int sourceIndex, PlayerController player)
        {
            if (PouchLiteMod.UIInstance == null) return false;
            if (PouchLiteMod.UIInstance.gameObject == null) return false;

            var pouchesWindow = PouchLiteMod.UIInstance.GetComponent<PouchesWindow>();
            if (pouchesWindow == null) return false;

            var allSlots = pouchesWindow.GetComponentsInChildren<InventorySlotUI>(true);
            foreach (var slot in allSlots)
            {
                var idxComp = slot.GetComponent<PouchSlotIndex>();
                if (idxComp == null || idxComp.pouchIndex < PouchConstants.VanillaPouchCount) continue;

                var targetHandler = PouchHandlerManager.GetEquipHandler(player, idxComp.pouchIndex);
                if (targetHandler == null || targetHandler.HasObject(0)) continue;

                sourceHandler.Swap(player, sourceIndex, targetHandler, 0);
                PouchHandlerManager.RegisterEquippedIndex(player, idxComp.pouchIndex, targetHandler.startPosInBuffer);
                PouchHandlerManager.RefreshAllHandlers(player);
                PouchesWindowExpansion.InitializeContentContainers();
                return true;
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(PlayerController), "GetInventorySlot")]
    public static class PlayerGetInventorySlotPatch
    {
        static void Postfix(PlayerController __instance, int index, ref ContainedObjectsBuffer __result)
        {
            if (__result.objectID != ObjectID.None) return;
            if (__instance == null) return;

            for (int i = PouchConstants.VanillaPouchCount; i < PouchConstants.TotalPouchCount; i++)
            {
                var handler = PouchHandlerManager.GetContentHandler(__instance, i);
                if (handler == null || handler.size <= 0) continue;

                int local = index - handler.startPosInBuffer;
                if (local >= 0 && local < handler.size)
                {
                    __result = handler.GetContainedObjectData(local);
                    return;
                }
            }
        }
    }

    [HarmonyPatch(typeof(InventoryUI), "ShowContainerUI")]
    public static class PlayerInventoryShowPatch
    {
        static void Postfix(InventoryUI __instance)
        {
            if (__instance != Manager.ui.playerInventoryUI) return;
            PouchesWindowExpansion.InitializeContentContainers();
        }
    }

    [HarmonyPatch(typeof(InventoryUI), "UpdateContainerSize")]
    public static class InventoryUIContainerPatch
    {
        static void Prefix(InventoryUI __instance, out List<InventoryUI> __state)
        {
            __state = null;
            if (__instance.pouchSlotsContainers == null) return;
            if (__instance.pouchSlotsContainers.Count <= PouchConstants.VanillaPouchCount) return;

            __state = new List<InventoryUI>();
            for (int i = __instance.pouchSlotsContainers.Count - 1; i >= PouchConstants.VanillaPouchCount; i--)
            {
                __state.Add(__instance.pouchSlotsContainers[i]);
                __instance.pouchSlotsContainers.RemoveAt(i);
            }
            __state.Reverse();
        }

        static void Postfix(InventoryUI __instance, List<InventoryUI> __state)
        {
            if (__state == null) return;

            for (int i = 0; i < __state.Count; i++)
            {
                if (__state[i] != null && !__instance.pouchSlotsContainers.Contains(__state[i]))
                    __instance.pouchSlotsContainers.Add(__state[i]);
            }

            var player = Manager.main.player;
            if (player == null) return;

            float spread = __instance.spread;
            int rowCount = __instance.visibleRows;
            int gapCount = 1;
            int vanillaActive = 0;

            for (int i = 0; i < PouchConstants.VanillaPouchCount && i < __instance.pouchSlotsContainers.Count; i++)
            {
                if (__instance.pouchSlotsContainers[i] != null && __instance.pouchSlotsContainers[i].gameObject.activeSelf)
                {
                    rowCount++;
                    gapCount++;
                    vanillaActive++;
                }
            }

            int extraActiveCount = 0;

            for (int i = 0; i < __state.Count; i++)
            {
                var container = __state[i];
                if (container == null) continue;

                var equipHandler = PouchHandlerManager.GetEquipHandler(player, i + PouchConstants.VanillaPouchCount);
                bool hasPouch = equipHandler != null
                    && equipHandler.GetContainedObjectData(0).objectID != ObjectID.None;

                if (!hasPouch)
                {
                    container.gameObject.SetActive(false);
                    continue;
                }

                container.gameObject.SetActive(true);
                if (container.itemSlotsRoot != null)
                    container.itemSlotsRoot.SetActive(true);

                float y = -(rowCount - 1) * spread - gapCount * 0.0625f * 2f;
                container.transform.localPosition = new Vector3(0f, y, 0f);

                rowCount++;
                gapCount++;
                extraActiveCount++;
            }

            if (__instance == Manager.ui?.playerInventoryUI)
                PouchesWindowExpansion.RelinkPouchNavigation();

            if (__instance.containerType != ItemSlotsUIContainerType.PlayerInventory) return;

            var bg = __instance.backgroundSR;
            if (bg == null) return;

            float rawH = (__instance.visibleRows - 1) * spread
                       + (vanillaActive + extraActiveCount) * (spread + 0.125f);

            float targetH = Mathf.Min(rawH, 6.125f) + 0.25f;

            var sz = bg.size;
            sz.y = targetH;
            bg.size = sz;

            var pos = bg.transform.localPosition;
            pos.y = -0.9375f - targetH / 2f;
            bg.transform.localPosition = pos;

            if (__instance.backgroundBlockCollider != null)
                __instance.backgroundBlockCollider.size = new Vector3(sz.x, targetH, 0.1f);
        }

        [HarmonyPatch(typeof(InventoryUI), "GetCurrentWindowHeight")]
        static void Postfix(InventoryUI __instance, ref float __result)
        {
            if (__instance.pouchSlotsContainers == null || __instance.pouchSlotsContainers.Count <= PouchConstants.VanillaPouchCount)
                return;

            for (int i = PouchConstants.VanillaPouchCount; i < __instance.pouchSlotsContainers.Count; i++)
                if (__instance.pouchSlotsContainers[i] != null && __instance.pouchSlotsContainers[i].gameObject.activeSelf)
                    __result += __instance.spread + 0.125f;
        }
    }

    [HarmonyPatch(typeof(UIMouse), "UpdateSlotHighlights")]
    public static class ExtraPouchHighlightPatch
    {
        private static bool _pouchHoverForced;

        static void Prefix()
        {
            if (PouchLiteMod.UIInstance == null) return;

            var allSlots = PouchLiteMod.UIInstance.GetComponentsInChildren<InventorySlotUI>(true);
            foreach (var slot in allSlots)
            {
                var idxComp = slot.GetComponent<PouchSlotIndex>();
                if (idxComp != null && slot.highlightBorder != null)
                    slot.highlightBorder.gameObject.SetActive(false);
            }
        }

        static void Postfix()
        {
            if (PouchLiteMod.UIInstance == null) return;

            var window = PouchLiteMod.UIInstance.GetComponent<PouchesWindow>();
            if (window == null || window.openButton == null || window.openButton.optionalSelectedMarker == null)
                return;

            var player = Manager.main.player;
            if (player == null) return;

            var selected = Manager.ui.currentSelectedUIElement as InventorySlotUI;
            bool hoveredPouch = false;

            if (selected != null && selected.slotType == ItemSlotsUIType.PlayerInventorySlot)
            {
                var contained = selected.GetContainedObject();
                if (PugDatabase.TryGetObjectInfo(contained.objectID, out var info, 0) &&
                    info.objectType == ObjectType.Pouch)
                    hoveredPouch = true;
            }

            if (hoveredPouch)
            {
                var allSlots = PouchLiteMod.UIInstance.GetComponentsInChildren<InventorySlotUI>(true);
                foreach (var slot in allSlots)
                {
                    var idxComp = slot.GetComponent<PouchSlotIndex>();
                    if (idxComp == null) continue;

                    var handler = PouchHandlerManager.GetEquipHandler(player, idxComp.pouchIndex);
                    if (handler == null) continue;

                    if (!handler.HasObject(0) && slot.highlightBorder != null)
                        slot.highlightBorder.gameObject.SetActive(true);
                }

                if (!window.isShowing && !_pouchHoverForced)
                {
                    window.openButton.optionalSelectedMarker.gameObject.SetActive(true);
                    _pouchHoverForced = true;
                }
            }
            else if (_pouchHoverForced)
            {
                window.openButton.optionalSelectedMarker.gameObject.SetActive(false);
                _pouchHoverForced = false;
            }
        }
    }

    [HarmonyPatch(typeof(InventorySlotUI), "TryingToPlaceItemShouldShowError")]
    public static class PouchSlotPlacementCheckPatch
    {
        static bool Prefix(InventorySlotUI __instance, ObjectDataCD objectBeingPlaced, ref bool __result)
        {
            if (__instance.slotType != ItemSlotsUIType.PouchInventorySlot) return true;

            var container = __instance.GetComponentInParent<ItemSlotsUIContainer>();
            if (container == null) return true;
            if (container.inventoryIndex < PouchConstants.VanillaPouchCount) return true;

            var handler = PouchHandlerManager.GetContentHandler(Manager.main.player, container.inventoryIndex);
            if (handler == null) { __result = false; return false; }

            __result = handler.ShouldShowErrorWhenTryingToPlaceInInventory(objectBeingPlaced, __instance.inventorySlotIndex);
            return false;
        }
    }

    [HarmonyPatch(typeof(ItemSlotsBarUI), "GetMaxHotBars")]
    public static class HotbarPatch
    {
        private static List<InventoryHandler> GetExtraPouchHandlers(PlayerController player)
        {
            var list = new List<InventoryHandler>();
            if (player == null) return list;

            for (int i = 0; i < PouchConstants.ExtraPouchCount; i++)
            {
                var equip = PouchHandlerManager.GetEquipHandler(player, PouchConstants.VanillaPouchCount + i);
                if (equip == null || !equip.HasObject(0)) continue;

                var content = PouchHandlerManager.GetContentHandler(player, PouchConstants.VanillaPouchCount + i);
                if (content == null || content.size <= 0) continue;

                list.Add(content);
            }
            return list;
        }

        static void Postfix(ref int __result)
        {
            var player = Manager.main.player;
            if (player == null) return;

            __result += GetExtraPouchHandlers(player).Count;
        }

        [HarmonyPatch(typeof(ItemSlotsBarUI), "GetMaxColumns")]
        static void Postfix(ref int __result, int startIndex)
        {
            if (__result != 0) return;
            var player = Manager.main.player;
            if (player == null) return;

            var extras = GetExtraPouchHandlers(player);
            for (int i = 0; i < extras.Count; i++)
            {
                if (startIndex == extras[i].startPosInBuffer)
                {
                    __result = extras[i].size > 0 ? extras[i].size : 10;
                    return;
                }
            }
        }

        [HarmonyPatch(typeof(ItemSlotsBarUI), "NeedsUpdate")]
        static void Postfix(ref bool __result)
        {
            if (__result) return;
            var player = Manager.main.player;
            if (player == null) return;

            int currentTotal = 0;
            var extras = GetExtraPouchHandlers(player);
            for (int i = 0; i < extras.Count; i++)
                currentTotal += extras[i].size;

            if (currentTotal != _prevTotalSize)
            {
                _prevTotalSize = currentTotal;
                __result = true;
            }
        }

        private static int _prevTotalSize = -1;

        [HarmonyPatch(typeof(ItemSlotsBarUI), "GetStartIndexOffset")]
        static bool Prefix(ItemSlotsBarUI __instance, ref int __result, out int newActiveHotBarRow, out int maxRows)
        {
            newActiveHotBarRow = 0;
            maxRows = 0;

            var player = Manager.main.player;
            if (player == null) { __result = 0; return false; }

            var extras = GetExtraPouchHandlers(player);
            if (extras.Count == 0)
                return true;

            var list = new List<int>();
            int size = player.playerInventoryHandler.size;
            for (int i = 0; i < size; i += 10)
                list.Add(i);

            for (int j = 0; j < PouchConstants.VanillaPouchCount; j++)
                if (player.equipmentHandler.pouchInventorySlotsHandlers[j].size > 0)
                    list.Add(player.equipmentHandler.pouchInventorySlotsHandlers[j].startPosInBuffer);

            for (int i = 0; i < extras.Count; i++)
                list.Add(extras[i].startPosInBuffer);

            maxRows = list.Count;
            newActiveHotBarRow = Unity.Mathematics.math.clamp(__instance.activeHotBarRow, 0, maxRows - 1);
            __result = list[newActiveHotBarRow];
            return false;
        }
    }

    public static class PouchesWindowExternalClose
    {
        public static void HidePouchesWindow()
        {
            if (PouchLiteMod.UIInstance != null)
            {
                var pouchesWindow = PouchLiteMod.UIInstance.GetComponent<PouchesWindow>();
                if (pouchesWindow != null)
                {
                    pouchesWindow.HidePouches();
                }
            }
        }
    }
}