using UnityEngine;

namespace BetterMinimap.UI
{
    public class MinimapCoordinatesDisplay : MonoBehaviour
    {
        private PugText _text;

        private void Awake()
        {
            _text = GetComponentInChildren<PugText>(true);
        }

        private void Update()
        {
            if (_text == null) return;

            var player = Manager.main != null ? Manager.main.player : null;
            if (player == null) return;

            var pos = player.WorldPosition;
            float dist = Mathf.Sqrt(pos.x * pos.x + pos.z * pos.z);

            string text = $"{pos.x:F0}/{pos.z:F0} ({dist:F0})";
            _text.Render(text, false, false, true);
        }
    }
}