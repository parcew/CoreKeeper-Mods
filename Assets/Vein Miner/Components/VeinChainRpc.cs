using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

namespace VeinMiner.Components
{
    public struct VeinChainRpc : IRpcCommand
    {
        public int2 position;
        public int tileset;
        public int tileType;
        public Entity playerEntity;
    }
}