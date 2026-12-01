using BetterMinimap.Utilities;

namespace BetterMinimap.UI
{
    public class MinimapZoomInButton : MinimapHoldButton
    {
        protected override void Execute() => MinimapZoomController.ZoomIn();
        protected override void PlayClickSound() => MinimapSounds.PlayZoomIn();
    }
}