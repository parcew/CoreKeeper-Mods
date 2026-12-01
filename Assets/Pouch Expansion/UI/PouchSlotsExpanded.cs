using System.Collections.Generic;
using UnityEngine;

namespace PouchExpansion.UI
{
    public class PouchSlotsExpanded : PouchesWindow
    {
        [Header("Rows")]
        public GameObject row0;
        public GameObject row1;
        public GameObject row2;
        public GameObject row3;

        [Header("Slots")]
        public List<SlotUIBase> allSlots = new List<SlotUIBase>();

        private new void Awake()
        {
            HidePouches();
            InitializeSlotsList();

            if (openButton != null)
            {
                openButton.onLeftClick.AddListener(() =>
                {
                    if (Manager.ui != null && Manager.ui.characterWindow != null)
                        Manager.ui.characterWindow.HideStatsWindow();

                    var petTalentsWindow = Object.FindFirstObjectByType<PetTalentsWindow>();
                    if (petTalentsWindow != null)
                        petTalentsWindow.HideTalentTree();
                });
            }
        }

        private void InitializeSlotsList()
        {
            allSlots.Clear();
            AddSlotsFromRow(row0);
            AddSlotsFromRow(row1);
            AddSlotsFromRow(row2);
            AddSlotsFromRow(row3);
        }

        private void AddSlotsFromRow(GameObject row)
        {
            if (row == null) return;
            foreach (Transform child in row.transform)
            {
                SlotUIBase slot = child.GetComponent<SlotUIBase>();
                if (slot != null)
                    allSlots.Add(slot);
            }
        }
    }
}