using UnityEngine;

namespace MasterCooking.SharedUI
{
    public class MasterCookingUIListener : MonoBehaviour
    {
        private void OnModUIOpened(string payload)
        {
            var parts = payload.Split('|');
            string owner = parts[0];
            string part = parts.Length > 1 ? parts[1] : "main";

            bool shouldClose = owner == "LootFilter" || owner == "MasterExperience" ||
                               owner == "MasterCursor" || (owner == "MasterFishing" && part == "encyclopedia");

            if (shouldClose && MasterCookingMod.UIInstance != null && MasterCookingMod.UIInstance.activeSelf)
            {
                MasterCookingMod.UIInstance.SetActive(false);
            }
        }
    }
}