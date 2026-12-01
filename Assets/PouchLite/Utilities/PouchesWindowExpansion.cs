using System.Collections.Generic;

using UnityEngine;

namespace PouchLite.Utilities
{
    public static class PouchesWindowExpansion
    {
        private const int VanillaPouchCount = 4;
        private const int TotalPouchCount = 8;

        public static void InitializeContentContainers()
        {
            if (!PouchLiteMod.ShouldPouchLiteRun) return;
            if (Manager.ui == null) return;

            var playerInvUI = Manager.ui.playerInventoryUI as InventoryUI;
            if (playerInvUI == null) return;
            if (playerInvUI.pouchSlotsContainers == null) return;
            if (playerInvUI.pouchSlotsContainers.Count == 0) return;

            bool justCreated = playerInvUI.pouchSlotsContainers.Count < TotalPouchCount;

            if (justCreated)
            {
                var template = playerInvUI.pouchSlotsContainers[0];
                if (template == null) return;

                var parent = template.transform.parent;
                bool templateWasActive = template.gameObject.activeSelf;
                template.gameObject.SetActive(false);

                while (playerInvUI.pouchSlotsContainers.Count < TotalPouchCount)
                {
                    int newIndex = playerInvUI.pouchSlotsContainers.Count;
                    var go = Object.Instantiate(template.gameObject, parent, worldPositionStays: false);
                    go.name = $"Pouch{newIndex + 1}InventoryUI";
                    go.SetActive(false);

                    var invUI = go.GetComponent<InventoryUI>();
                    if (invUI != null)
                    {
                        var container = invUI as ItemSlotsUIContainer;
                        if (container != null)
                        {
                            if (container.itemSlotsRoot != null)
                            {
                                for (int c = container.itemSlotsRoot.transform.childCount - 1; c >= 0; c--)
                                {
                                    var child = container.itemSlotsRoot.transform.GetChild(c);
                                    if (child.GetComponent<SlotUIBase>() != null)
                                        Object.Destroy(child.gameObject);
                                }
                            }

                            container.inventoryIndex = newIndex;
                            container.keepSlotsEnabledAfterInit = true;
                            container.itemSlots = new List<SlotUIBase>();
                            container.SetValue("initDone", false);
                            container.Init();
                        }

                        invUI.SetValue("previousInventorySize", -1);
                    }

                    playerInvUI.pouchSlotsContainers.Add(invUI);
                }

                template.gameObject.SetActive(templateWasActive);
            }

            if (Manager.main.player != null)
                PouchHandlerManager.RefreshAllHandlers(Manager.main.player);

            LinkPouchContainersVertically(playerInvUI.pouchSlotsContainers);
            LinkLastActivePouchToInventorySlots(playerInvUI);

            if (justCreated)
                playerInvUI.ShowContainerUI();
        }

        public static void RelinkPouchNavigation()
        {
            if (!PouchLiteMod.ShouldPouchLiteRun) return;
            if (Manager.ui == null) return;

            var playerInvUI = Manager.ui.playerInventoryUI as InventoryUI;
            if (playerInvUI == null) return;
            if (playerInvUI.pouchSlotsContainers == null) return;
            if (playerInvUI.pouchSlotsContainers.Count == 0) return;

            if (Manager.main.player != null)
                PouchHandlerManager.RefreshAllHandlers(Manager.main.player);

            LinkPouchContainersVertically(playerInvUI.pouchSlotsContainers);
            LinkLastActivePouchToInventorySlots(playerInvUI);
        }

        private static void LinkPouchContainersVertically(List<InventoryUI> containers)
        {
            var player = Manager.main.player;
            if (player == null) return;

            var pouches = new List<ItemSlotsUIContainer>();
            var activeCounts = new List<int>();

            for (int i = 0; i < containers.Count; i++)
            {
                var c = containers[i] as ItemSlotsUIContainer;
                if (c == null || c.itemSlots == null || c.itemSlots.Count == 0) continue;

                bool hasPouch;
                if (i < VanillaPouchCount)
                {
                    hasPouch = c.gameObject.activeSelf;
                }
                else
                {
                    var eq = PouchHandlerManager.GetEquipHandler(player, i);
                    hasPouch = eq != null && eq.GetContainedObjectData(0).objectID != ObjectID.None;
                }
                if (!hasPouch) continue;

                int activeCount = c.itemSlots.Count;
                var handler = PouchHandlerManager.GetContentHandler(player, i);
                if (handler != null && handler.size > 0 && handler.size < activeCount)
                    activeCount = handler.size;

                pouches.Add(c);
                activeCounts.Add(activeCount);
            }

            for (int i = 0; i < pouches.Count - 1; i++)
            {
                var current = pouches[i];
                var next = pouches[i + 1];
                int currentActive = activeCounts[i];
                int nextActive = activeCounts[i + 1];

                if (currentActive <= 0 || nextActive <= 0) continue;
                if (next.itemSlots == null || next.itemSlots.Count == 0) continue;

                for (int col = 0; col < currentActive; col++)
                {
                    if (col >= current.itemSlots.Count) break;

                    var slot = current.itemSlots[col];
                    if (slot == null) continue;

                    int lowerIndex = Mathf.Min(col, nextActive - 1);
                    if (lowerIndex < 0 || lowerIndex >= next.itemSlots.Count) continue;

                    var belowSlot = next.itemSlots[lowerIndex];
                    if (belowSlot == null) continue;

                    slot.bottomUIElements ??= new List<UIelement>();
                    if (!slot.bottomUIElements.Contains(belowSlot))
                        slot.bottomUIElements.Add(belowSlot);

                    belowSlot.topUIElements ??= new List<UIelement>();
                    if (!belowSlot.topUIElements.Contains(slot))
                        belowSlot.topUIElements.Add(slot);
                }

                if (nextActive > currentActive)
                {
                    var topSlot = current.itemSlots[currentActive - 1];
                    if (topSlot != null)
                    {
                        for (int j = currentActive; j < nextActive; j++)
                        {
                            if (j >= next.itemSlots.Count) break;

                            var belowSlot = next.itemSlots[j];
                            if (belowSlot == null) continue;

                            belowSlot.topUIElements ??= new List<UIelement>();
                            if (!belowSlot.topUIElements.Contains(topSlot))
                                belowSlot.topUIElements.Add(topSlot);
                        }
                    }
                }
            }
        }

        private static void LinkLastActivePouchToInventorySlots(InventoryUI playerInvUI)
        {
            var player = Manager.main.player;
            if (player == null) return;

            ItemSlotsUIContainer last = null;

            for (int i = playerInvUI.pouchSlotsContainers.Count - 1; i >= 0; i--)
            {
                var c = playerInvUI.pouchSlotsContainers[i] as ItemSlotsUIContainer;
                if (c == null || c.itemSlots == null || c.itemSlots.Count == 0) continue;

                bool hasPouch;
                if (i < VanillaPouchCount)
                {
                    hasPouch = c.gameObject.activeSelf;
                }
                else
                {
                    var eq = PouchHandlerManager.GetEquipHandler(player, i);
                    hasPouch = eq != null && eq.GetContainedObjectData(0).objectID != ObjectID.None;
                }
                if (!hasPouch) continue;

                last = c;
                break;
            }

            if (last == null) return;

            var mainContainer = playerInvUI.mainInventorySlotsContainer;
            if (mainContainer == null) return;

            var invSlots = new List<UIelement>();
            foreach (Transform child in mainContainer.transform)
            {
                var el = child.GetComponent<UIelement>();
                if (el != null) invSlots.Add(el);
            }

            if (invSlots.Count == 0) return;

            for (int col = 0; col < last.itemSlots.Count; col++)
            {
                var slot = last.itemSlots[col];
                if (slot == null) continue;

                int invIndex = Mathf.Min(col, invSlots.Count - 1);
                if (invIndex < 0) invIndex = 0;

                var inv = invSlots[invIndex];
                if (inv == null) continue;

                slot.bottomUIElements ??= new List<UIelement>();
                if (!slot.bottomUIElements.Contains(inv))
                    slot.bottomUIElements.Add(inv);
            }
        }
    }
}