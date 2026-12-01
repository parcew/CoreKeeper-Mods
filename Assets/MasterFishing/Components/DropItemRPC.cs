using Unity.Mathematics;
using Unity.NetCode;

namespace MasterFishing.Components
{
    public struct DropItemRPC : IRpcCommand
    {
        public int ObjectId;
        public int Amount;
        public float3 Position;
    }
}