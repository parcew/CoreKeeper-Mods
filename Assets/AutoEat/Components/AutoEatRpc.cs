using Unity.NetCode;

namespace AutoEat.Components
{
    public struct AutoEatRpc : IRpcCommand
    {
        public int SlotIndex;
        public ObjectID ObjectID;
    }
}