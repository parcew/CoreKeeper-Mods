using Unity.Entities;
using Unity.NetCode;

namespace MasterFilter.Components
{
    public struct RequestMultiFilterRPC : IRpcCommand
    {
        public Entity buildingEntity;
    }
}