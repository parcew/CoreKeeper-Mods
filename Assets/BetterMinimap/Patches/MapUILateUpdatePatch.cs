using HarmonyLib;
using UnityEngine;
using BetterMinimap.Config;

namespace BetterMinimap.Patches
{
    [HarmonyPatch(typeof(MapUI), "LateUpdate")]
    internal static class MapUILateUpdatePatch
    {
        private const float BaseBorderX = 12.5f;
        private const float BaseBorderY = 6.0625f;
        private const float BaseBorderW = 4f;
        private const float BaseBorderH = 2.25f;
        private const float BaseBgW = 3.875f;
        private const float BaseBgH = 2.125f;

        private static void Postfix(
            MapUI __instance,
            Material ____mapContentMaterial,
            bool ____isShowingBigMap)
        {
            BetterMinimapMod.TrySpawnUI(__instance);
            BetterMinimapMod.SyncVisibility(__instance);

            if (____isShowingBigMap) return;

            var border = __instance.miniMapBorder;
            var background = __instance.miniMapBackground;
            var content = __instance.minimapPositionOffsetTransform;
            if (border == null || background == null || content == null) return;

            float m = MinimapConfig.SizeMultipliers[MinimapConfig.SizeIndex];
            float nW = BaseBorderW * m;
            float nH = BaseBorderH * m;

            float anchorX = BaseBorderX + BaseBorderW * 0.5f;
            float anchorY = BaseBorderY + BaseBorderH * 0.5f;
            float nX = anchorX - nW * 0.5f;
            float nY = anchorY - nH * 0.5f;

            border.size = new Vector2(nW, nH);
            background.size = new Vector2(BaseBgW * m, BaseBgH * m);
            border.transform.localPosition = new Vector3(nX, nY, 0f);
            content.localPosition = new Vector3(nX, nY, 0f);

            if (____mapContentMaterial != null)
            {
                var b = background.bounds;
                if (b.size.x > 0.001f && b.size.y > 0.001f)
                {
                    var maskRect = new Vector4(b.min.x, b.min.y, 1f / b.size.x, 1f / b.size.y);
                    ____mapContentMaterial.SetVector("_MaskRect", maskRect);
                }
            }
        }
    }
}