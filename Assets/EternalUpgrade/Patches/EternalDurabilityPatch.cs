using System;
using HarmonyLib;
using UnityEngine;

namespace EternalUpgrade.Patches
{
    [HarmonyPatch(
        typeof(UIMouse),
        "UpdateHoverText",
        new Type[]
        {
            typeof(bool),
            typeof(SlotHoverTooltip),
            typeof(UIelement),
            typeof(float),
            typeof(TextAndFormatFields),
            typeof(TextAndFormatFields)
        })]
    public static class EternalDurabilityPatch
    {
        private static readonly Color EternalColor = new Color(0.3f, 0.82f, 0.22f);
        private const string DefaultDurabilityTerm = "durability";
        private const string EternalTerm = "durabilityEternal";

        static void Prefix(UIMouse __instance)
        {
            if (IsEternalItem(Manager.ui.currentSelectedUIElement))
            {
                __instance.durabilityTerm.mTerm = EternalTerm;
            }
        }

        static void Postfix(UIMouse __instance, SlotHoverTooltip hoverContainer)
        {
            __instance.durabilityTerm.mTerm = DefaultDurabilityTerm;

            if (IsEternalItem(Manager.ui.currentSelectedUIElement)
                && hoverContainer.durabilityText.gameObject.activeSelf)
            {
                hoverContainer.durabilityText.SetTempColor(EternalColor, false);
            }
        }

        private static bool IsEternalItem(UIelement element)
        {
            if (!(element is SlotUIBase slot))
                return false;

            var containedObject = slot.GetContainedObject();
            if (containedObject.objectID == ObjectID.None)
                return false;

            if (!PugDatabase.HasComponent<DurabilityCD>(containedObject.objectID, 0))
                return false;

            bool isPreview = slot is UpgradePreviewSlotUI;
            int currentVariation = containedObject.variation;

            if (isPreview)
                return currentVariation + 1 >= EternalUpgradeMod.EternalLevel;

            return currentVariation >= EternalUpgradeMod.EternalLevel;
        }
    }
}