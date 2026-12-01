using Unity.Entities;

namespace HorizonCraft.Components
{
    public struct TemporaryCraftSlotsCD : IComponentData
    {
        public int StartIndex;
        public int Count;
    }
}