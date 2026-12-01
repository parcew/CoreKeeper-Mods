using BetterMinimap.Config;
using BetterMinimap.Utilities;
using UnityEngine;

namespace BetterMinimap.UI
{
    public class MinimapCoordinatesButton : UIelement
    {
        [SerializeField] private GameObject hoverObject;
        [SerializeField] private GameObject coordinatesDisplay;

        public void Setup()
        {
            if (hoverObject == null)
            {
                Transform hoverChild = transform.Find("Hover");
                if (hoverChild != null)
                    hoverObject = hoverChild.gameObject;
            }

            if (coordinatesDisplay == null)
            {
                Transform root = transform.parent != null ? transform.parent.parent : null;
                if (root != null)
                {
                    Transform display = root.Find("Coordinates");
                    if (display != null)
                        coordinatesDisplay = display.gameObject;
                }
            }

            if (coordinatesDisplay != null)
                coordinatesDisplay.SetActive(MinimapConfig.ShowCoordinates);
        }

        public override void OnSelected() { if (hoverObject != null) hoverObject.SetActive(true); }
        public override void OnDeselected(bool playEffect = true) { if (hoverObject != null) hoverObject.SetActive(false); }

        public override void OnLeftClicked(bool mod1, bool mod2)
        {
            MinimapSounds.PlayCoords();
            MinimapConfig.ShowCoordinates = !MinimapConfig.ShowCoordinates;

            if (coordinatesDisplay != null)
                coordinatesDisplay.SetActive(MinimapConfig.ShowCoordinates);
        }
    }
}