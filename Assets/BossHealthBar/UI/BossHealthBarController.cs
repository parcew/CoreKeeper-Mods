using UnityEngine;

namespace BossHealthBar.UI
{
    public class BossHealthBarController : MonoBehaviour
    {
        public SpriteRenderer background;
        public SpriteRenderer backgroundTransparent;
        public SpriteRenderer healthBar;

        public PugText healthText;
        public PugText healthAmountText;

        private float _healthBarFullWidth;
        private float _backgroundTransparentFullWidth;

        private string _lastBossName;
        private int _lastCurrentHp = int.MinValue;
        private int _lastMaxHp = int.MinValue;
        private bool _outlineApplied;

        private void Awake()
        {
            if (healthBar != null)
                _healthBarFullWidth = healthBar.size.x;

            if (backgroundTransparent != null)
                _backgroundTransparentFullWidth = backgroundTransparent.size.x;

            if (healthText != null)
                healthText.localize = false;

            if (healthAmountText != null)
                healthAmountText.localize = false;
        }

        public void Show(string bossName, int currentHp, int maxHp)
        {
            gameObject.SetActive(true);
            SetBossName(bossName);
            SetHealth(currentHp, maxHp);
        }

        public void Hide() => gameObject.SetActive(false);

        public void ResetCache()
        {
            _lastBossName = null;
            _lastCurrentHp = int.MinValue;
            _lastMaxHp = int.MinValue;
            _outlineApplied = false;
        }

        public void SetBossName(string bossName)
        {
            if (healthText == null) return;
            if (_lastBossName == bossName && _outlineApplied) return;

            _lastBossName = bossName;

            healthText.Render(bossName, false, false, true);

            if (!_outlineApplied)
            {
                healthText.SetOutlineColor(Color.black);
                healthText.SetOutlines(true, true, true, true);
                _outlineApplied = true;
            }
        }

        public void SetHealth(int current, int max)
        {
            if (current == _lastCurrentHp && max == _lastMaxHp) return;
            _lastCurrentHp = current;
            _lastMaxHp = max;

            float pct = Mathf.Clamp01((float)current / Mathf.Max(1, max));

            if (healthBar != null)
            {
                Vector2 size = healthBar.size;
                size.x = _healthBarFullWidth * pct;
                healthBar.size = size;
            }

            if (backgroundTransparent != null)
            {
                Vector2 size = backgroundTransparent.size;
                size.x = _backgroundTransparentFullWidth * pct;
                backgroundTransparent.size = size;
            }

            if (healthAmountText != null)
            {
                healthAmountText.Render($"{current}/{max}", false, false, true);
            }
        }
    }
}