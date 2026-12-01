using HarmonyLib;

namespace HorizonCraft.Patches
{
    [HarmonyPatch(typeof(UpgradeForgeButton), nameof(UpgradeForgeButton.ShouldBeActive))]
    public static class UpgradeForgeButtonPatch
    {
        public static bool Prefix(ref bool __result)
        {
            PlayerController player = Manager.main.player;
            if (player == null)
            {
                __result = false;
                return false;
            }

            if (Manager.ui.craftingMaterialsAreNotRequired)
            {
                __result = true;
                return false;
            }

            UpgradeSlotHandler upgradeHandler = player.upgradeSlotHandler;
            if (upgradeHandler == null)
            {
                __result = false;
                return false;
            }

            ContainedObjectsBuffer item = upgradeHandler.inventoryHandler.GetContainedObjectData(0);
            if (item.objectID == ObjectID.None)
            {
                __result = false;
                return false;
            }

            CraftingHandler craftingHandler = player.activeCraftingHandler ?? player.playerCraftingHandler;
            if (craftingHandler == null || !PugDatabase.HasComponent<LevelCD>(item.objectData))
            {
                __result = false;
                return false;
            }

            int level = (item.variation > 0) ? item.variation : PugDatabase.GetComponent<LevelCD>(item.objectData).level;
            if (level >= LevelScaling.GetMaxLevel())
            {
                __result = false;
                return false;
            }

            __result = true;
            return false;
        }
    }
}