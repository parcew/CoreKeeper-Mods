using Unity.Entities;
using Unity.NetCode;

namespace VeinMiner.Components
{
    public struct VeinHighlightToggleRpc : IRpcCommand
    {
        public Entity playerEntity;
        public bool enable;
    }
}