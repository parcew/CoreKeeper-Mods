using System.Collections.Generic;

namespace PouchLite.UI
{
    public class PouchRowUIContainer : ItemSlotsUIContainer
    {
        public override int MAX_COLUMNS => 4;
        public override int MAX_ROWS => 1;

        protected override void Awake()
        {
            itemSlotsRoot = gameObject;
            itemSlots = new List<SlotUIBase>();
        }
    }
}