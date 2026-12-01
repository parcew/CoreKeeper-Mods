using UnityEngine;

namespace BetterMinimap.UI
{
    public class ControlBarBMM : MonoBehaviour
    {
        [SerializeField] private MinimapZoomInButton zoomInButton = null;
        [SerializeField] private MinimapZoomOutButton zoomOutButton = null;
        [SerializeField] private MinimapResetButton resetButton = null;
        [SerializeField] private MinimapSizeButton sizeButton = null;
        [SerializeField] private MinimapCoordinatesButton coordinatesButton = null;

        private void Awake()
        {
            zoomInButton?.Setup();
            zoomOutButton?.Setup();
            resetButton?.Setup();
            sizeButton?.Setup();
            coordinatesButton?.Setup();
        }
    }
}