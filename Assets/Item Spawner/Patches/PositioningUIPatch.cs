using HarmonyLib;
using UnityEngine;

namespace ItemSpawner.Patches
{
    [HarmonyPatch(typeof(CreativeModeOptionsUI), "Show")]
    public static class OptionsUIShowPatch
    {
        private static Vector3? _originalPos = null;
        public static PugText _customTitle = null;

        static void Postfix(CreativeModeOptionsUI __instance)
        {
            if (_originalPos == null)
                _originalPos = __instance.transform.localPosition;

            if (_customTitle == null || _customTitle.gameObject == null)
                _customTitle = null;

            if (_customTitle == null && __instance.title != null)
            {
                _customTitle = Object.Instantiate(__instance.title, __instance.title.transform.parent);
                _customTitle.transform.localPosition = __instance.title.transform.localPosition;
            }

            if (ItemSpawnerMod.IsDedicatedServer || ItemSpawnerMod.IsRealCreativeWorld)
            {
                if (__instance.title != null) __instance.title.gameObject.SetActive(true);
                if (_customTitle != null) _customTitle.gameObject.SetActive(false);

                __instance.toggleGodModeButton.gameObject.SetActive(true);
                __instance.toggleWorldSimulationButton.gameObject.SetActive(true);

                if (_originalPos != null)
                    __instance.transform.localPosition = _originalPos.Value;

                return;
            }

            if (__instance.title != null) __instance.title.gameObject.SetActive(false);
            if (_customTitle != null)
            {
                _customTitle.gameObject.SetActive(true);
                _customTitle.SetText("ItemSpawner/Title");
            }

            __instance.toggleGodModeButton.gameObject.SetActive(false);
            __instance.toggleWorldSimulationButton.gameObject.SetActive(false);

            Vector3 pos = _originalPos.Value;
            pos.y -= 3.6f;
            __instance.transform.localPosition = pos;
        }
    }

    [HarmonyPatch(typeof(CreativeModeOptionsUI), "UpdatePositioningOfUIElements")]
    public static class OptionsUILayoutPatch
    {
        private static bool _needsCreativeReset = false;

        static bool Prefix(CreativeModeOptionsUI __instance)
        {
            if (ItemSpawnerMod.IsDedicatedServer || ItemSpawnerMod.IsRealCreativeWorld)
            {
                if (_needsCreativeReset)
                {
                    __instance.toggleCreativeModeWindowButton.SetText(
                        Manager.ui.creativeModeUI.isShowing ? "hideCreativeUI" : "showCreativeUI"
                    );
                    _needsCreativeReset = false;
                }
                return true;
            }

            _needsCreativeReset = true;

            __instance.toggleCreativeModeWindowButton.SetText(
                Manager.ui.creativeModeUI.isShowing ? "ItemSpawner/HideItems" : "ItemSpawner/ShowItems"
            );

            float titleHeight = 0.45f;
            float y = -0.2f;

            y = UIManager.PositionElementBeneath(__instance.title.transform, y, titleHeight, 0f, true, false);
            y = UIManager.PositionElementBeneath(__instance.toggleCreativeModeWindowButton.transform, y,
                __instance.toggleCreativeModeWindowButton.text.dimensions.height, 0.85f, true, false);

            float totalHeight = Mathf.Abs(y) + 0.5f;
            __instance.background.size = new Vector2(5.25f, totalHeight);
            __instance.backgroundColl.size = new Vector3(5.25f, totalHeight, 0.1f);

            float half = totalHeight / 2f;
            half += half % 0.0625f;
            __instance.background.transform.localPosition = new Vector3(
                __instance.background.transform.localPosition.x,
                -half,
                __instance.background.transform.localPosition.z
            );

            return false;
        }
    }
}