using BetterMinimap.Utilities;
using UnityEngine;

namespace BetterMinimap.UI
{
    public class MinimapSizeButton : UIelement
    {
        [SerializeField] private GameObject hoverObject;

        public void Setup()
        {
            if (hoverObject == null)
            {
                Transform hoverChild = transform.Find("Hover");
                if (hoverChild != null)
                    hoverObject = hoverChild.gameObject;
            }
        }

        public override void OnSelected() { if (hoverObject != null) hoverObject.SetActive(true); }
        public override void OnDeselected(bool playEffect = true) { if (hoverObject != null) hoverObject.SetActive(false); }

        public override void OnLeftClicked(bool mod1, bool mod2)
        {
            MinimapSounds.PlaySize();
            MinimapZoomController.CycleSize();
        }
    }
}