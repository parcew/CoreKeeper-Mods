namespace BetterMinimap.Utilities
{
    internal static class MinimapSounds
    {
        public static void PlayZoomIn() => AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.35f, false, 1.15f, 0f);
        public static void PlayZoomOut() => AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.35f, false, 0.9f, 0f);
        public static void PlayReset() => AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.5f, false, 1f, 0f);
        public static void PlaySize() => AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.5f, false, 1.25f, 0f);
        public static void PlayCoords() => AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.5f, false, 1.05f, 0f);
    }
}