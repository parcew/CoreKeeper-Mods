using HarmonyLib;
using UnityEngine;
using MasterCooking.SharedUI;

namespace MasterCooking.Patches
{
    [HarmonyPatch(typeof(CookingCraftingUI), "ShowCraftingUI")]
    public static class ButtonPatch
    {
        private const float dsp = 5.04f;

        static void Postfix(CookingCraftingUI __instance)
        {
            if (__instance == null || __instance.root == null) return;
            string buttonName = MasterCookingMod.InternalName + "Button";
            if (GameObject.Find(buttonName) != null) return;

            Transform cookBookToggle = __instance.root.transform.Find("CookBookToggle");
            if (cookBookToggle == null) return;

            Transform originalUnpressed = cookBookToggle.Find("iconUnpressed");
            Transform originalPressed = cookBookToggle.Find("iconPressed");
            if (originalUnpressed == null || originalPressed == null) return;

            SpriteRenderer origUnpressedSR = originalUnpressed.GetComponent<SpriteRenderer>();
            SpriteRenderer origPressedSR = originalPressed.GetComponent<SpriteRenderer>();
            if (origUnpressedSR == null || origPressedSR == null || origUnpressedSR.sprite == null) return;

            Sprite blueSprite = MasterCookingMod.ButtonSprite;
            if (blueSprite == null) return;

            GameObject newButton = Object.Instantiate(cookBookToggle.gameObject, cookBookToggle.parent);
            newButton.name = buttonName;

            var buttonUI = newButton.GetComponent<ButtonUIElement>();
            if (buttonUI != null)
            {
                buttonUI.onLeftClick.RemoveAllListeners();
                buttonUI.onLeftClick.AddListener(() =>
                {
                    if (__instance.cookBookUI != null && __instance.cookBookUI.isShowing)
                        __instance.cookBookUI.HideContainerUI();

                    __instance.HideCraftingUI();
                    Manager.ui.TryHideAllInventoryAndCraftingUI(true);

                    if (MasterCookingMod.UIInstance != null)
                    {
                        MasterCookingMod.UIInstance.SetActive(true);
                        ModUICoordinator.NotifyUIOpened(MasterCookingMod.InternalName);
                    }
                });
            }

            AdjustIconToMatch(newButton.transform, "iconUnpressed", blueSprite, origUnpressedSR, 1f);
            AdjustIconToMatch(newButton.transform, "iconPressed", blueSprite, origPressedSR, 1f);

            AdjustBorderToIcon(newButton.transform, "hoverBorder", blueSprite, origUnpressedSR);
            AdjustBorderToIcon(newButton.transform, "activeBorder", blueSprite, origUnpressedSR);

            Transform origBg = cookBookToggle.Find("titleBackground");
            Transform newBg = newButton.transform.Find("titleBackground");
            if (origBg != null && newBg != null)
            {
                newBg.localPosition = origBg.localPosition;
                newBg.localScale = origBg.localScale;
                SpriteRenderer newBgSR = newBg.GetComponent<SpriteRenderer>();
                SpriteRenderer origBgSR = origBg.GetComponent<SpriteRenderer>();
                if (newBgSR != null && origBgSR != null)
                    newBgSR.size = origBgSR.size;
            }

            float ppu = origUnpressedSR.sprite.pixelsPerUnit > 0 ? origUnpressedSR.sprite.pixelsPerUnit : 100f;
            float buttonWorldWidth = origUnpressedSR.bounds.size.x;
            float gapWorld = dsp / ppu;

            float parentScaleX = cookBookToggle.parent != null ? cookBookToggle.parent.lossyScale.x : 1f;
            if (Mathf.Approximately(parentScaleX, 0f)) parentScaleX = 1f;

            float buttonLocalWidth = buttonWorldWidth / parentScaleX;
            float gapLocal = gapWorld / parentScaleX;
            float offsetEach = (buttonLocalWidth / 2f) + (gapLocal / 2f);

            Vector3 originalGreenPos = cookBookToggle.localPosition;

            Transform outputSlot = __instance.root.transform.Find("OutputUI/root/OutputSlot");
            if (outputSlot != null)
            {
                float targetWorldX = outputSlot.position.x;
                float deltaWorldX = targetWorldX - cookBookToggle.position.x;
                originalGreenPos.x += deltaWorldX / parentScaleX;
            }

            newButton.transform.localPosition = originalGreenPos + new Vector3(offsetEach, 0, 0);
            newButton.transform.localScale = Vector3.one;
            cookBookToggle.localPosition = originalGreenPos - new Vector3(offsetEach, 0, 0);
        }

        private static void AdjustIconToMatch(Transform parent, string childName, Sprite newSprite, SpriteRenderer original, float heightScale = 1f)
        {
            Transform child = parent.Find(childName);
            if (child == null) return;

            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            if (sr == null) return;

            sr.sprite = newSprite;
            sr.size = original.size;

            if (original.sprite != null && newSprite != null)
            {
                float origWorldWidth = original.sprite.rect.width / original.sprite.pixelsPerUnit;
                float origWorldHeight = original.sprite.rect.height / original.sprite.pixelsPerUnit;
                float newWorldWidth = newSprite.rect.width / newSprite.pixelsPerUnit;
                float newWorldHeight = newSprite.rect.height / newSprite.pixelsPerUnit;

                float scaleX = origWorldWidth / newWorldWidth;
                float scaleY = (origWorldHeight / newWorldHeight) * heightScale;

                child.localScale = new Vector3(
                    original.transform.localScale.x * scaleX,
                    original.transform.localScale.y * scaleY,
                    original.transform.localScale.z
                );
            }
            else
            {
                child.localScale = original.transform.localScale;
            }
        }

        private static void AdjustBorderToIcon(Transform parent, string borderName, Sprite newSprite, SpriteRenderer original)
        {
            Transform border = parent.Find(borderName);
            if (border == null) return;

            SpriteRenderer borderSR = border.GetComponent<SpriteRenderer>();
            if (borderSR == null) return;

            if (borderSR.sprite == null)
                borderSR.sprite = newSprite;

            Transform icon = parent.Find("iconUnpressed");
            if (icon != null)
            {
                SpriteRenderer iconSR = icon.GetComponent<SpriteRenderer>();
                if (iconSR != null)
                {
                    border.localScale = icon.localScale;
                    borderSR.size = iconSR.size;
                }
            }
        }
    }
}