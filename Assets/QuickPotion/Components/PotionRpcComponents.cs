using Unity.NetCode;

namespace QuickPotionMod.Components
{
    public struct DrinkPotionRpc : IRpcCommand
    {
        public ObjectID PotionID;
        public int SlotIndex;
    }
}