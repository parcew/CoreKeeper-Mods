using UnityEngine;

namespace MasterFishing.SharedUI
{
    public class MasterFishingUIListener : MonoBehaviour
    {
        private void OnModUIOpened(string payload)
        {
            var parts = payload.Split('|');
            string owner = parts[0];

            if (owner == "LootFilter" || owner == "MasterCooking" || 
                owner == "MasterExperience" || owner == "MasterCursor")
            {
                MasterFishingMod.RequestForceClose();
            }
        }
    }
}