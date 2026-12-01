using Unity.Entities;

namespace PouchExpansion
{
    public struct PouchExpansionCD : IComponentData
    {
        public int pouch5ExtraSlot;
        public int pouch6ExtraSlot;
        public int pouch5InventoryIndex;
        public int pouch6InventoryIndex;
    }
}