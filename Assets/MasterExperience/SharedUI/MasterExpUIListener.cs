using UnityEngine;

namespace MasterExp.SharedUI
{
    public class MasterExpUIListener : MonoBehaviour
    {
        private void OnModUIOpened(string payload)
        {
            var parts = payload.Split('|');
            string owner = parts[0];
            string part = parts.Length > 1 ? parts[1] : "main";

            bool shouldClose = owner == "LootFilter" || owner == "MasterCooking" ||
                               owner == "MasterCursor" || (owner == "MasterFishing" && part == "encyclopedia");

            if (shouldClose && MasterExpMod.UIInstance != null && MasterExpMod.UIInstance.activeSelf)
            {
                MasterExpMod.UIInstance.SetActive(false);
            }
        }
    }
}