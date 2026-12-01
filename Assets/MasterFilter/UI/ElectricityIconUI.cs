using UnityEngine;

namespace MasterFilter.UI
{
    public class ElectricityIconUI : MonoBehaviour
    {
        public SpriteRenderer icon;
        public Color colorOn;
        public Color colorOff;
        public float pulseSpeed = 3.5f;
        public float pulseIntensity = 0.9f;

        void Update()
        {
            var player = Manager.main.player;
            if (player == null)
            {
                gameObject.SetActive(false);
                return;
            }

            IFilteringBuilding building = player.GetActiveFilteringBuilding();
            if (building == null || !building.RequiresElectricity())
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);

            if (building.HasElectricity())
            {
                icon.color = colorOn;
                return;
            }

            float t = (Mathf.Sin(Time.time * pulseSpeed) * 0.5f + 0.5f) * pulseIntensity;
            icon.color = Color.Lerp(colorOff, colorOn, t);
        }
    }
}