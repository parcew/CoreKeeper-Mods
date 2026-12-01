using UnityEngine;
using BetterMinimap.Config;

namespace BetterMinimap.Utilities
{
    internal static class MinimapZoomController
    {
        public static void ZoomIn() => ApplyZoom(MinimapConfig.CurrentZoom + MinimapConfig.ZoomStep);
        public static void ZoomOut() => ApplyZoom(MinimapConfig.CurrentZoom - MinimapConfig.ZoomStep);

        public static void Reset()
        {
            MinimapConfig.SizeIndex = 0;
            MinimapConfig.CurrentZoom = 1f;
            Reapply();
        }

        public static void CycleSize()
        {
            MinimapConfig.SizeIndex = (MinimapConfig.SizeIndex + 1) % MinimapConfig.SizeCount;
        }

        public static void Reapply()
        {
            if (Manager.ui == null || Manager.ui.mapUI == null) return;

            float target = Mathf.Clamp(
                MinimapConfig.CurrentZoom,
                MinimapConfig.MinZoom,
                MinimapConfig.MaxZoom);

            var mapUI = Manager.ui.mapUI;
            mapUI.InvokeMethod("SetZoomLevel", target);

            var player = Manager.main != null ? Manager.main.player : null;
            Vector2 offset = (player == null || player.inputModule.PrefersKeyboardAndMouse())
                ? Vector2.zero
                : new Vector2(0f, -0.375f);

            mapUI.CenterMapOnLocalPlayer(offset);
        }

        private static void ApplyZoom(float target)
        {
            if (Manager.ui == null || Manager.ui.mapUI == null) return;

            target = Mathf.Clamp(target, MinimapConfig.MinZoom, MinimapConfig.MaxZoom);

            if (Mathf.Approximately(target, MinimapConfig.CurrentZoom)) return;

            MinimapConfig.CurrentZoom = target;
            Reapply();
        }
    }
}