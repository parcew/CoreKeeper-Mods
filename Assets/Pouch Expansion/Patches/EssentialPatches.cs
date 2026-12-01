using HarmonyLib;
using UnityEngine;

namespace PouchExpansion.Patches
{
    [HarmonyPatch(typeof(InventoryUI), "ApplyUIStateColors")]
    public static class ApplyUIStateColorsProtectionPatch
    {
        static bool Prefix(InventoryUI __instance)
        {
            if (__instance.backgroundSR == null) return false;
            UIManager ui = Manager.ui;
            if (ui == null || ui.mouse == null) return false;

            UIMouse.MouseMode mouseMode = ui.mouse.mouseMode;

            if (mouseMode == UIMouse.MouseMode.Normal)
            {
                __instance.backgroundSR.color = Color.white;
                SafePaintAdditionalBackgrounds(__instance, Color.white);
                SafePaintItemSlots(__instance, UIManager.InventoryUIStateThemeType.Default);
                SafePaintPouchContainers(__instance, Color.white);
                return false;
            }

            UIManager.InventoryUIStateThemeType themeType;
            if (mouseMode == UIMouse.MouseMode.Locking)
                themeType = UIManager.InventoryUIStateThemeType.Locking;
            else if (mouseMode == UIMouse.MouseMode.QuickTrash)
                themeType = UIManager.InventoryUIStateThemeType.QuickTrash;
            else
                themeType = UIManager.InventoryUIStateThemeType.Default;

            UIManager.InventoryUIStateTheme theme = Manager.ui.GetInventoryUIStateTheme(themeType);
            __instance.backgroundSR.color = theme.backgroundColor;
            SafePaintAdditionalBackgrounds(__instance, theme.backgroundColor);
            SafePaintItemSlots(__instance, themeType);
            SafePaintPouchContainers(__instance, theme.backgroundColor);

            return false;
        }

        private static void SafePaintAdditionalBackgrounds(InventoryUI ui, Color color)
        {
            if (ui.additionalBackgroundSRs == null) return;
            for (int i = 0; i < ui.additionalBackgroundSRs.Length; i++)
            {
                if (ui.additionalBackgroundSRs[i] != null)
                    ui.additionalBackgroundSRs[i].color = color;
            }
        }

        private static void SafePaintItemSlots(InventoryUI ui, UIManager.InventoryUIStateThemeType themeType)
        {
            if (ui.itemSlots == null) return;
            UIManager.InventoryUIStateTheme theme = Manager.ui.GetInventoryUIStateTheme(themeType);
            foreach (var slot in ui.itemSlots)
            {
                if (slot == null) continue;
                if (slot.darkBackground != null)
                    slot.darkBackground.color = theme.slotBackgroundColor;
                if (slot.background != null)
                    slot.background.color = theme.slotBorderColor;
            }
        }

        private static void SafePaintPouchContainers(InventoryUI ui, Color color)
        {
            if (ui.pouchSlotsContainers == null) return;
            for (int i = 0; i < ui.pouchSlotsContainers.Count; i++)
            {
                var container = ui.pouchSlotsContainers[i];
                if (container == null || container.additionalBackgroundSRs == null || container.additionalBackgroundSRs.Length == 0 || container.additionalBackgroundSRs[0] == null)
                    continue;
                container.additionalBackgroundSRs[0].color = color;
            }
        }
    }

    [HarmonyPatch(typeof(ColorReplacer), "UpdateColorReplacerFromObjectData")]
    public static class ColorReplacerSafetyPatch
    {
        static bool Prefix(ContainedObjectsBuffer containedObject)
        {
            if (containedObject.objectID == ObjectID.None)
                return true;

            CookedFoodCD cookedFoodCD;
            if (!PugDatabase.TryGetComponent<CookedFoodCD>(containedObject.objectData, out cookedFoodCD))
                return true;

            ObjectDataCD primaryIngredient = new ObjectDataCD
            {
                objectID = CookedFoodCD.GetPrimaryIngredientFromVariation(containedObject.variation),
                amount = 1
            };
            ObjectDataCD secondaryIngredient = new ObjectDataCD
            {
                objectID = CookedFoodCD.GetSecondaryIngredientFromVariation(containedObject.variation),
                amount = 1
            };

            CookingIngredientCD dummy;
            bool primaryOk = PugDatabase.TryGetComponent<CookingIngredientCD>(primaryIngredient, out dummy);
            bool secondaryOk = PugDatabase.TryGetComponent<CookingIngredientCD>(secondaryIngredient, out dummy);

            if (!primaryOk || !secondaryOk)
                return false;

            return true;
        }
    }
}