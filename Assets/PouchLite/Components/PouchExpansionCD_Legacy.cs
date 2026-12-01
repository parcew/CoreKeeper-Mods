using Unity.Entities;

namespace PouchLite
{
    public struct PouchExpansionCD : IComponentData
    {
        public int pouch5ExtraSlot;
        public int pouch6ExtraSlot;
        public int pouch5InventoryIndex;
        public int pouch6InventoryIndex;
    }
}