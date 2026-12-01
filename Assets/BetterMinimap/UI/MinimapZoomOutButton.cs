using BetterMinimap.Utilities;

namespace BetterMinimap.UI
{
    public class MinimapZoomOutButton : MinimapHoldButton
    {
        protected override void Execute() => MinimapZoomController.ZoomOut();
        protected override void PlayClickSound() => MinimapSounds.PlayZoomOut();
    }
}