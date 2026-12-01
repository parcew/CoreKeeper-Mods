using Unity.Entities;

namespace MasterFishing.Components
{
    public struct MasterFishingServerSessionCD : IComponentData
    {
        public int LastProcessedFishCounter;
    }
}