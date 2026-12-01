using System.Collections.Generic;
using TreasureNet;

namespace TreasureNet.Menu
{
    public abstract class CyclingOption<T> : RadicalMenuOption
    {
        protected abstract List<T> AvailableOptions { get; }
        protected abstract T CurrentOption { get; set; }
        protected abstract void UpdateText();

        private bool _isLocked;
        private int _lastLevel = -1;

        private int CurrentLevel
        {
            get
            {
                var list = AvailableOptions;
                if (list == null || list.Count == 0) return 0;

                int index = list.IndexOf(CurrentOption);
                return index >= 0 ? index : 0;
            }
            set
            {
                var list = AvailableOptions;
                if (list == null || list.Count == 0) return;

                int clamped = value;
                if (clamped < 0) clamped = 0;
                if (clamped >= list.Count) clamped = list.Count - 1;

                CurrentOption = list[clamped];
            }
        }

        public void SetLocked(bool locked)
        {
            _isLocked = locked;
        }

        public override void OnParentMenuActivation()
        {
            base.OnParentMenuActivation();

            var list = AvailableOptions;
            if (list == null || list.Count == 0)
            {
                SetLocked(true);
                return;
            }

            bool locked = TreasureNetMod.IsMenuLocked;
            SetLocked(locked);

            if (MenuAdder.HostMessageInstance != null)
                MenuAdder.HostMessageInstance.SetActive(locked);

            _lastLevel = CurrentLevel;
            UpdateText();
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();

            var list = AvailableOptions;
            if (list == null || list.Count == 0) return;

            int current = CurrentLevel;
            if (_lastLevel != current)
            {
                UpdateText();
                _lastLevel = current;
            }
        }

        public override void OnActivated()
        {
            base.OnActivated();
            if (!_isLocked)
                OnSkimRight();
        }

        public override bool OnSkimRight()
        {
            if (_isLocked) return true;

            var list = AvailableOptions;
            if (list == null || list.Count == 0) return true;

            int newLevel = (CurrentLevel + 1) % list.Count;
            CurrentLevel = newLevel;
            return true;
        }

        public override bool OnSkimLeft()
        {
            if (_isLocked) return true;

            var list = AvailableOptions;
            if (list == null || list.Count == 0) return true;

            int newLevel = (CurrentLevel - 1) % list.Count;
            if (newLevel < 0) newLevel += list.Count;
            CurrentLevel = newLevel;
            return true;
        }
    }
}