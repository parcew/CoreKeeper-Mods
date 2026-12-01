using UnityEngine;

namespace BetterMinimap.UI
{
    public abstract class MinimapHoldButton : UIelement
    {
        [SerializeField] protected GameObject hoverObject;
        [SerializeField] private float initialDelay = 0.5f;
        [SerializeField] private float repeatInterval = 0.1f;

        private float _nextRepeatTime;
        private int _tickCounter;

        protected abstract void Execute();
        protected virtual void PlayClickSound() { }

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
            PlayClickSound();
            Execute();
            _nextRepeatTime = Time.unscaledTime + initialDelay;
            _tickCounter = 0;
        }

        protected virtual void Update()
        {
            if (!leftClickIsHeldDown)
            {
                _nextRepeatTime = 0f;
                _tickCounter = 0;
                return;
            }

            if (_nextRepeatTime <= 0f) return;

            if (Time.unscaledTime >= _nextRepeatTime)
            {
                Execute();
                _nextRepeatTime = Time.unscaledTime + repeatInterval;

                _tickCounter++;
                if (_tickCounter % 3 == 0)
                    PlayClickSound();
            }
        }
    }
}