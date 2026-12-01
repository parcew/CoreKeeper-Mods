using Unity.Entities;

namespace MasterFishing.Components
{
    public struct MasterFishingSessionCD : IComponentData
    {
        public bool IsEnabled;
        public TickTimer ReelTimer;

        public ObjectID LastCaughtItem;
        public int SessionCatchCount;
        public int SessionBonusXpCount;
        public double SessionStartTime;
        public double SessionTotalTime;
        public int LastKnownFishCounter;
        public bool IsSessionActive;
    }
}