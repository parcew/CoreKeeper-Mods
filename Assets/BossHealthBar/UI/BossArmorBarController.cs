using UnityEngine;

namespace BossHealthBar.UI
{
    public class BossArmorBarController : MonoBehaviour
    {
        public GameObject container;
        public SpriteRenderer background;
        public SpriteRenderer backgroundTransparent;
        public SpriteRenderer armorBar;
        public PugText armorAmountText;

        private float _armorBarFullWidth;
        private float _backgroundTransparentFullWidth;
        private int _lastCurrent = int.MinValue;
        private int _lastMax = int.MinValue;

        private void Awake()
        {
            if (armorBar != null)
                _armorBarFullWidth = armorBar.size.x;

            if (backgroundTransparent != null)
                _backgroundTransparentFullWidth = backgroundTransparent.size.x;

            if (armorAmountText != null)
                armorAmountText.localize = false;
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        public void ResetCache()
        {
            _lastCurrent = int.MinValue;
            _lastMax = int.MinValue;
        }

        public void SetArmor(int current, int max)
        {
            if (current == _lastCurrent && max == _lastMax) return;
            _lastCurrent = current;
            _lastMax = max;

            float pct = Mathf.Clamp01((float)current / Mathf.Max(1, max));

            if (armorBar != null)
            {
                Vector2 size = armorBar.size;
                size.x = _armorBarFullWidth * pct;
                armorBar.size = size;
            }

            if (backgroundTransparent != null)
            {
                Vector2 size = backgroundTransparent.size;
                size.x = _backgroundTransparentFullWidth * pct;
                backgroundTransparent.size = size;
            }

            if (armorAmountText != null)
            {
                armorAmountText.Render($"{current}/{max}", false, false, true);
            }
        }
    }
}