using System;

namespace MasterFishing.UI
{
    public static class UIBridge
    {
        public static event Action<int> OnCatchesUpdated;
        public static event Action<int> OnBonusXpUpdated;
        public static event Action<ObjectID> OnLastCatchUpdated;
        public static event Action<double> OnSessionTimeUpdated;
        public static event Action OnSessionReset;
        public static event Action<int> OnComboEventsUpdated;
        public static event Action<int> OnLootEventsUpdated;

        internal static void RaiseCatchesUpdated(int count) => OnCatchesUpdated?.Invoke(count);
        internal static void RaiseBonusXpUpdated(int count) => OnBonusXpUpdated?.Invoke(count);
        internal static void RaiseLastCatchUpdated(ObjectID id) => OnLastCatchUpdated?.Invoke(id);
        internal static void RaiseSessionTimeUpdated(double elapsed) => OnSessionTimeUpdated?.Invoke(elapsed);
        internal static void RaiseSessionReset() => OnSessionReset?.Invoke();
        internal static void RaiseComboEventsUpdated(int count) => OnComboEventsUpdated?.Invoke(count);
        internal static void RaiseLootEventsUpdated(int count) => OnLootEventsUpdated?.Invoke(count);
    }
}
