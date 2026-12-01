using UnityEngine;

namespace LootFilter.SharedUI
{
    public class LootFilterUIListener : MonoBehaviour
    {
        private void OnModUIOpened(string payload)
        {
            var parts = payload.Split('|');
            string owner = parts[0];
            string part = parts.Length > 1 ? parts[1] : "main";

            bool shouldClose = owner == "MasterCooking" || owner == "MasterExperience" ||
                                owner == "MasterCursor" || (owner == "MasterFishing" && part == "encyclopedia");

            if (shouldClose && LootFilterMod.UIInstance != null && LootFilterMod.UIInstance.activeSelf)
            {
                LootFilterMod.UIInstance.SetActive(false);
            }
        }
    }
}