using UnityEngine;
using UnityEngine.UIElements;

namespace QuickReplace.UI
{
    [DefaultExecutionOrder(500)]
    public class QuickReplaceUI : MonoBehaviour
    {
        [SerializeField] private UIDocument _uiDoc;
        private VisualElement _notificationPopup;
        private VisualElement _modeIcon;
        private Label _modeLabel;
        private float _duration = 0.7f;

        void Awake()
        {
            if (_uiDoc == null)
                _uiDoc = GetComponent<UIDocument>();
        }

        void OnEnable()
        {
            var root = _uiDoc.rootVisualElement;
            if (root == null) return;

            root.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());

            _notificationPopup = root.Q<VisualElement>("NotificationPopup");
            _modeIcon = root.Q<VisualElement>("ModeIcon");
            _modeLabel = root.Q<Label>("ModeLabel");
        }

        public void ShowMode(string modeName, string iconClass)
        {
            if (_notificationPopup == null) return;

            _modeLabel.text = modeName;

            _modeIcon.RemoveFromClassList("normal");
            _modeIcon.RemoveFromClassList("replace");
            _modeIcon.RemoveFromClassList("add");
            if (!string.IsNullOrEmpty(iconClass))
                _modeIcon.AddToClassList(iconClass);

            _notificationPopup.RemoveFromClassList("notification-visible");
            _notificationPopup.RemoveFromClassList("notification-hidden");
            _notificationPopup.MarkDirtyRepaint();

            _notificationPopup.schedule.Execute(() =>
            {
                _notificationPopup.AddToClassList("notification-visible");
            }).StartingIn(10);

            _notificationPopup.schedule.Execute(() =>
            {
                _notificationPopup.RemoveFromClassList("notification-visible");
                _notificationPopup.AddToClassList("notification-hidden");
            }).StartingIn((long)(_duration * 1000));
        }
    }
}