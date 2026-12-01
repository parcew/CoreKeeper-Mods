using Unity.Entities;
using Unity.NetCode;

namespace MasterFilter.Components
{
    public struct MultiFilterResponseRPC : IRpcCommand
    {
        public Entity buildingEntity;
        public FilterType filterType0;
        public ObjectID filterObject0;
        public int filterVariation0;
        public FilterType filterType1;
        public ObjectID filterObject1;
        public int filterVariation1;
        public FilterType filterType2;
        public ObjectID filterObject2;
        public int filterVariation2;
        public FilterType filterType3;
        public ObjectID filterObject3;
        public int filterVariation3;
        public FilterType filterType4;
        public ObjectID filterObject4;
        public int filterVariation4;
        public FilterType filterType5;
        public ObjectID filterObject5;
        public int filterVariation5;
    }
}