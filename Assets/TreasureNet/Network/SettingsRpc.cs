using Unity.NetCode;

namespace TreasureNet.Network
{
    public struct SettingsRpc : IRpcCommand
    {
        public bool EnableFish;
        public bool EnableNormalLoot;
        public bool EnableKelp;
        public bool EnableTreasure;
    }
}