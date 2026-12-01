using UnityEngine;

namespace MasterCooking.SharedUI
{
    public static class ModUICoordinator
    {
        private const string CoordinatorName = "SharedModUICoordinator";
        private static GameObject cachedCoordinator;

        public static GameObject GetOrCreate()
        {
            if (cachedCoordinator == null)
            {
                cachedCoordinator = GameObject.Find(CoordinatorName);
                if (cachedCoordinator == null)
                {
                    cachedCoordinator = new GameObject(CoordinatorName);
                    Object.DontDestroyOnLoad(cachedCoordinator);
                }
            }
            return cachedCoordinator;
        }

        public static void NotifyUIOpened(string ownerId, string part = "main")
        {
            var coordinator = GetOrCreate();
            if (coordinator != null)
                coordinator.SendMessage("OnModUIOpened", $"{ownerId}|{part}", SendMessageOptions.DontRequireReceiver);
        }
    }
}