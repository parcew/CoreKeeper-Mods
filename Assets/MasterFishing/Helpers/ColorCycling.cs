using UnityEngine;

namespace MasterFishing.Helpers
{
    public static class ColorCycling
    {
        public static void Initialize()
        {
            if (Manager.text == null || Manager.text.coolTextPrefab == null) return;

            var prefabCycling = Manager.text.coolTextPrefab.GetComponent<PugColorCyclingController>();
            if (prefabCycling != null && prefabCycling.cyclingData == null)
            {
                prefabCycling.cyclingData = ScriptableObject.CreateInstance<PugColorCyclingData>();
            }
        }
    }
}