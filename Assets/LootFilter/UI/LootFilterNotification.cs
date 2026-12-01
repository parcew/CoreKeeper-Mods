using PugMod;
using UnityEngine;
using UnityEngine.UIElements;

namespace LootFilter.UI
{
    public class LootFilterNotification : MonoBehaviour
    {
        [SerializeField] private UIDocument _uiDoc;
        [SerializeField] private float _duration = 1.5f;
        [SerializeField] private float _fadeOutDuration = 0.3f;

        private VisualElement _notificationContainer;

        void Awake()
        {
            if (_uiDoc == null)
                _uiDoc = GetComponent<UIDocument>();
            _notificationContainer = _uiDoc.rootVisualElement.Q<VisualElement>("NotificationContainer");
            if (_notificationContainer != null)
                _notificationContainer.pickingMode = PickingMode.Ignore;
        }

        public void ShowBlockToggle(string itemName, bool isBlocked, Sprite itemSprite = null)
        {
            if (_notificationContainer == null) return;

            var notification = new VisualElement();
            notification.AddToClassList("Notification");

            if (itemSprite != null)
            {
                var itemIcon = new VisualElement();
                itemIcon.AddToClassList("NotificationItemIcon");
                itemIcon.style.backgroundImage = new StyleBackground(itemSprite);
                notification.Add(itemIcon);
            }

            var lockIcon = new VisualElement();
            lockIcon.AddToClassList("NotificationLockIcon");
            lockIcon.AddToClassList(isBlocked ? "Red" : "Green");
            notification.Add(lockIcon);

            string format = API.Localization.GetLocalizedTerm(isBlocked ? "LootFilter/BlockedFormat" : "LootFilter/UnblockedFormat")
                            ?? (isBlocked ? "{0} blocked" : "{0} unblocked");
            var label = new Label(string.Format(format, itemName));
            label.AddToClassList("NotificationMessage");
            notification.Add(label);

            _notificationContainer.Add(notification);

            notification.schedule.Execute(() =>
            {
                notification.AddToClassList("NotificationVisible");
            }).StartingIn(10);

            notification.schedule.Execute(() =>
            {
                notification.AddToClassList("NotificationHidden");
            }).StartingIn((long)(_duration * 1000));

            notification.schedule.Execute(() =>
            {
                notification.RemoveFromHierarchy();
            }).StartingIn((long)((_duration + _fadeOutDuration) * 1000));
        }

        public void ShowSpawn(string itemName, int amount, Sprite itemSprite = null)
        {
            if (_notificationContainer == null) return;

            var notification = new VisualElement();
            notification.AddToClassList("Notification");

            if (itemSprite != null)
            {
                var itemIcon = new VisualElement();
                itemIcon.AddToClassList("NotificationItemIcon");
                itemIcon.style.backgroundImage = new StyleBackground(itemSprite);
                notification.Add(itemIcon);
            }

            string format = API.Localization.GetLocalizedTerm("LootFilter/SpawnedFormat") ?? "Spawned {0}x {1}";
            var label = new Label(string.Format(format, amount, itemName));
            label.AddToClassList("NotificationMessage");
            notification.Add(label);

            _notificationContainer.Add(notification);

            notification.schedule.Execute(() =>
            {
                notification.AddToClassList("NotificationVisible");
            }).StartingIn(10);

            notification.schedule.Execute(() =>
            {
                notification.AddToClassList("NotificationHidden");
            }).StartingIn((long)(_duration * 1000));

            notification.schedule.Execute(() =>
            {
                notification.RemoveFromHierarchy();
            }).StartingIn((long)((_duration + _fadeOutDuration) * 1000));
        }
    }
}