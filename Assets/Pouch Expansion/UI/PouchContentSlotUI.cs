using PouchExpansion.Utilities;

namespace PouchExpansion.UI
{
    public class PouchContentSlotUI : InventorySlotUI
    {
        public int pouchIndex;
        public int slotInPouch;

        public new InventoryHandler GetInventoryHandler()
        {
            if (Manager.main.player == null) return null;
            return PouchHandlerManager.GetContentHandler(Manager.main.player, pouchIndex);
        }

        public new ContainedObjectsBuffer GetContainedObjectData()
        {
            var handler = GetInventoryHandler();
            return handler != null ? handler.GetContainedObjectData(slotInPouch) : default;
        }
    }
}