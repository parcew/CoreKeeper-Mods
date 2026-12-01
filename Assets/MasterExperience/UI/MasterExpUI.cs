using UnityEngine;
using UnityEngine.UIElements;
using Pug.Sprite;
using PugMod;
using MasterExp.Config;
using MasterExp.Definitions;

namespace MasterExp.UI
{
    [DefaultExecutionOrder(500)]
    public class MasterExpUI : MonoBehaviour
    {
        public static bool IsMouseOverUI { get; private set; }
        public static bool IsUIOpen { get; private set; }

        public SpriteObject pointerSR;

        private static VisualElement sharedCursorEl;
        private static int cursorRefCount;

        private VisualElement cursorEl;
        private UIDocument _uiDoc;
        private VisualElement _root;

        private int _lastScreenWidth;
        private int _lastScreenHeight;

        private VisualElement _globalStepper;
        private Button _globalMinusBtn;
        private Button _globalPlusBtn;
        private Label _globalValueLabel;
        private Toggle _globalToggle;

        private VisualElement _skillsGrid;
        private System.Collections.Generic.Dictionary<SkillID, SkillCard> _skillCards = new();

        private IVisualElementScheduledItem _globalRepeatTimer;
        private System.Collections.Generic.Dictionary<Button, IVisualElementScheduledItem> _individualRepeatTimers = new();

        private struct SkillCard
        {
            public VisualElement card;
            public VisualElement stepper;
            public Button minusBtn;
            public Button plusBtn;
            public Label valueLabel;
            public Toggle toggle;
            public Label levelLabel;
            public Label nameLabel;
        }

        void Awake()
        {
            _uiDoc = GetComponent<UIDocument>();
            MasterExpConfig.Initialize();
        }

        void OnEnable()
        {
            IsUIOpen = true;
            var root = _uiDoc.rootVisualElement;
            if (root == null) return;
            _root = root;

            root.pickingMode = PickingMode.Position;
            root.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());
            SetupCursor(root);

            _globalToggle = root.Q<Toggle>("GlobalToggle");
            _globalStepper = root.Q<VisualElement>("GlobalStepper");
            _globalMinusBtn = _globalStepper.Q<Button>(className: "StepperMinus");
            _globalPlusBtn = _globalStepper.Q<Button>(className: "StepperPlus");
            _globalValueLabel = _globalStepper.Q<Label>(className: "StepperValue");
            _skillsGrid = root.Q<VisualElement>("SkillsGrid");

            var globalLabel = root.Q<Label>("GlobalLabel");
            globalLabel.text = API.Localization.GetLocalizedTerm("MasterExp/ApplyToAllSkills") ?? "Apply to all skills";

            _globalMinusBtn.pickingMode = PickingMode.Position;
            _globalPlusBtn.pickingMode = PickingMode.Position;

            _globalToggle.value = MasterExpConfig.GlobalToggle;
            _globalToggle.SetEnabled(true);
            _globalValueLabel.text = MasterExpConfig.Multiplier.ToString("F0");

            _globalToggle.RegisterValueChangedCallback(OnGlobalToggleChanged);

            _globalMinusBtn.clicked += () => ChangeGlobalMultiplier(-1);
            _globalMinusBtn.RegisterCallback<PointerDownEvent>(evt => StartGlobalRepeat(-1), TrickleDown.TrickleDown);
            _globalMinusBtn.RegisterCallback<PointerUpEvent>(evt => StopGlobalRepeat(), TrickleDown.TrickleDown);
            _globalMinusBtn.RegisterCallback<PointerLeaveEvent>(evt => StopGlobalRepeat(), TrickleDown.TrickleDown);

            _globalPlusBtn.clicked += () => ChangeGlobalMultiplier(1);
            _globalPlusBtn.RegisterCallback<PointerDownEvent>(evt => StartGlobalRepeat(1), TrickleDown.TrickleDown);
            _globalPlusBtn.RegisterCallback<PointerUpEvent>(evt => StopGlobalRepeat(), TrickleDown.TrickleDown);
            _globalPlusBtn.RegisterCallback<PointerLeaveEvent>(evt => StopGlobalRepeat(), TrickleDown.TrickleDown);

            _skillsGrid.Clear();
            BuildSkillCards();
            UpdateAllVisuals();
            UpdateSkillLevels();
        }

        void OnDisable()
        {
            StopGlobalRepeat();
            foreach (var kvp in _individualRepeatTimers)
                kvp.Value?.Pause();
            _individualRepeatTimers.Clear();

            IsUIOpen = false;
            IsMouseOverUI = false;
            TeardownCursor();
            MasterExpConfig.Save();
        }

        void Update()
        {
            var liveRoot = _uiDoc != null ? _uiDoc.rootVisualElement : null;
            if (cursorEl == null || liveRoot == null || liveRoot.panel == null)
            {
                IsMouseOverUI = false;
                return;
            }

            if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
            {
                _lastScreenWidth = Screen.width;
                _lastScreenHeight = Screen.height;
            }

            Vector2 mousePos = Input.mousePosition;
            Vector2 localMousePos = RuntimePanelUtils.ScreenToPanel(
                liveRoot.panel,
                new Vector2(mousePos.x, Screen.height - mousePos.y));

            cursorEl.style.display = DisplayStyle.Flex;
            cursorEl.style.left = localMousePos.x;
            cursorEl.style.top = localMousePos.y;
            cursorEl.BringToFront();

            VisualElement elementUnderMouse = liveRoot.panel.Pick(localMousePos);
            IsMouseOverUI = elementUnderMouse != null
                && elementUnderMouse != liveRoot
                && elementUnderMouse.pickingMode != PickingMode.Ignore;

            MasterExpConfig.Update();
            UpdateSkillLevels();
        }

        void LateUpdate()
        {
            var liveRoot = _uiDoc != null ? _uiDoc.rootVisualElement : null;
            if (cursorEl == null || liveRoot?.panel == null) return;

            float desired = GetGameCursorPixelWidth();
            if (desired <= 0f) desired = 31f;
            if (pointerSR != null)
                desired *= Mathf.Max(pointerSR.transform.lossyScale.x, 1f);

            float scale = liveRoot.panel.scaledPixelsPerPoint;
            if (scale <= 0f) scale = 1f;
            float panelUnits = desired / scale;
            cursorEl.style.width = panelUnits;
            cursorEl.style.height = panelUnits;

            float offsetPixels = 1f;
            float offset = offsetPixels / scale;
            cursorEl.style.translate = new Translate(-offset, -offset, 0);
        }

        private void SetupCursor(VisualElement root)
        {
            if (pointerSR == null)
            {
                pointerSR = Object.FindAnyObjectByType<SpriteObject>();
                if (pointerSR != null && pointerSR.gameObject.name != "Pointer")
                {
                    GameObject pointerGO = GameObject.Find("Pointer");
                    if (pointerGO != null) pointerSR = pointerGO.GetComponent<SpriteObject>();
                }
            }

            if (sharedCursorEl == null)
            {
                cursorEl = new VisualElement();
                cursorEl.style.position = Position.Absolute;
                cursorEl.pickingMode = PickingMode.Ignore;
                if (MasterExpMod.CursorSprite != null)
                {
                    cursorEl.style.backgroundImage = new StyleBackground(MasterExpMod.CursorSprite);
                    cursorEl.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(BackgroundSizeType.Contain));
                }
                cursorEl.style.display = DisplayStyle.None;
                root.Add(cursorEl);
                sharedCursorEl = cursorEl;
            }
            else
            {
                cursorEl = sharedCursorEl;
                if (!root.Contains(cursorEl))
                    root.Add(cursorEl);
            }
            cursorRefCount++;

            if (pointerSR != null)
                pointerSR.enabled = false;

            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;
        }

        private void TeardownCursor()
        {
            IsMouseOverUI = false;
            cursorRefCount--;
            if (cursorRefCount <= 0)
            {
                cursorEl?.RemoveFromHierarchy();
                sharedCursorEl = null;
            }
            cursorEl = null;
            if (pointerSR != null)
                pointerSR.enabled = true;
        }

        private float GetGameCursorPixelWidth()
        {
            if (pointerSR == null) return 0f;
            SpriteRenderer sr = pointerSR.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null) return 0f;
            if (Manager.ui == null || Manager.ui.UICamera == null) return 0f;

            Camera uiCam = Manager.ui.UICamera.GetComponent<Camera>();
            if (uiCam == null) return 0f;

            bool wasEnabled = pointerSR.enabled;
            pointerSR.enabled = true;
            Vector3 min = uiCam.WorldToScreenPoint(sr.bounds.min);
            Vector3 max = uiCam.WorldToScreenPoint(sr.bounds.max);
            if (!wasEnabled) pointerSR.enabled = false;
            return Mathf.Abs(max.x - min.x);
        }

        private void BuildSkillCards()
        {
            foreach (var skillInfo in MasterExpDatabase.AllSkills)
            {
                SkillID skill = skillInfo.SkillID;
                string lower = skill.ToString().ToLowerInvariant();

                var card = new VisualElement();
                card.AddToClassList("SkillCard");
                card.AddToClassList(lower);

                var slot = new VisualElement();
                slot.AddToClassList("SkillSlot");
                var highlight = new VisualElement();
                highlight.AddToClassList("SlotHighlight");
                slot.Add(highlight);

                var icon = new VisualElement();
                icon.AddToClassList("SkillIcon");
                slot.Add(icon);

                var levelBadge = new Label("0");
                levelBadge.AddToClassList("SkillLevelBadge");
                slot.Add(levelBadge);

                var star = new VisualElement();
                star.AddToClassList("SkillMaxStar");
                slot.Add(star);

                card.Add(slot);

                var nameLabel = new Label(MasterExpDatabase.GetSkillName(skill));
                nameLabel.AddToClassList("SkillName");
                card.Add(nameLabel);

                var controls = new VisualElement();
                controls.AddToClassList("SkillControls");

                var toggle = new Toggle();
                toggle.AddToClassList("SettingsToggle");
                toggle.AddToClassList("SkillToggle");
                toggle.value = MasterExpConfig.IsSkillEnabled(skill);
                toggle.RegisterValueChangedCallback(evt => OnIndividualToggleChanged(skill, evt.newValue));
                controls.Add(toggle);

                var stepper = new VisualElement();
                stepper.AddToClassList("Stepper");
                var minusBtn = new Button();
                minusBtn.text = "-";
                minusBtn.AddToClassList("StepperBtn");
                minusBtn.AddToClassList("StepperMinus");
                minusBtn.pickingMode = PickingMode.Position;
                var plusBtn = new Button();
                plusBtn.text = "+";
                plusBtn.AddToClassList("StepperBtn");
                plusBtn.AddToClassList("StepperPlus");
                plusBtn.pickingMode = PickingMode.Position;
                var valueLabel = new Label(MasterExpConfig.GetMultiplierForSkill(skill).ToString("F0"));
                valueLabel.AddToClassList("StepperValue");

                minusBtn.clicked += () => ChangeIndividualMultiplier(skill, -1, minusBtn);
                minusBtn.RegisterCallback<PointerDownEvent>(evt => StartIndividualRepeat(skill, -1, minusBtn), TrickleDown.TrickleDown);
                minusBtn.RegisterCallback<PointerUpEvent>(evt => StopIndividualRepeat(minusBtn), TrickleDown.TrickleDown);
                minusBtn.RegisterCallback<PointerLeaveEvent>(evt => StopIndividualRepeat(minusBtn), TrickleDown.TrickleDown);

                plusBtn.clicked += () => ChangeIndividualMultiplier(skill, 1, plusBtn);
                plusBtn.RegisterCallback<PointerDownEvent>(evt => StartIndividualRepeat(skill, 1, plusBtn), TrickleDown.TrickleDown);
                plusBtn.RegisterCallback<PointerUpEvent>(evt => StopIndividualRepeat(plusBtn), TrickleDown.TrickleDown);
                plusBtn.RegisterCallback<PointerLeaveEvent>(evt => StopIndividualRepeat(plusBtn), TrickleDown.TrickleDown);

                toggle.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());
                minusBtn.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());
                plusBtn.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());

                card.RegisterCallback<ClickEvent>(evt =>
                {
                    if (!toggle.enabledSelf) return;
                    toggle.value = !toggle.value;
                });

                stepper.Add(minusBtn);
                stepper.Add(valueLabel);
                stepper.Add(plusBtn);
                controls.Add(stepper);

                card.Add(controls);
                _skillsGrid.Add(card);

                _skillCards[skill] = new SkillCard
                {
                    card = card,
                    stepper = stepper,
                    minusBtn = minusBtn,
                    plusBtn = plusBtn,
                    valueLabel = valueLabel,
                    toggle = toggle,
                    levelLabel = levelBadge,
                    nameLabel = nameLabel
                };
            }
        }

        private void UpdateAllVisuals()
        {
            bool global = MasterExpConfig.GlobalToggle;

            _globalToggle.SetValueWithoutNotify(global);
            _globalStepper.style.display = global ? DisplayStyle.Flex : DisplayStyle.None;
            _globalStepper.SetEnabled(global);
            _globalValueLabel.text = MasterExpConfig.Multiplier.ToString("F0");

            foreach (var kvp in _skillCards)
            {
                SkillCard sc = kvp.Value;

                if (global)
                {
                    sc.toggle.SetValueWithoutNotify(false);
                    sc.toggle.SetEnabled(false);
                    sc.stepper.style.display = DisplayStyle.None;
                    sc.stepper.SetEnabled(false);
                }
                else
                {
                    bool skillEnabled = MasterExpConfig.IsSkillEnabled(kvp.Key);
                    sc.toggle.SetValueWithoutNotify(skillEnabled);
                    sc.toggle.SetEnabled(true);
                    sc.stepper.style.display = skillEnabled ? DisplayStyle.Flex : DisplayStyle.None;
                    sc.stepper.SetEnabled(skillEnabled);
                }

                sc.valueLabel.text = MasterExpConfig.GetMultiplierForSkill(kvp.Key).ToString("F0");

                bool maxLevel = sc.card.ClassListContains("IsMaxLevel");
                if (maxLevel)
                {
                    sc.toggle.SetEnabled(false);
                    sc.toggle.SetValueWithoutNotify(false);
                    sc.stepper.SetEnabled(false);
                }
            }
        }

        private void UpdateSkillLevels()
        {
            var player = Manager.main?.player;
            if (player == null) return;

            var bufferLookup = player.querySystem.GetBufferLookup<SkillBuffer>(true);
            if (!bufferLookup.TryGetBuffer(player.entity, out var buffer)) return;

            foreach (var kvp in _skillCards)
            {
                SkillID skill = kvp.Key;
                int index = (int)skill;
                if (index >= buffer.Length) continue;

                int skillValue = buffer[index].Value;
                int level = SkillExtensions.GetLevelFromSkill(skill, skillValue);
                int maxLevel = SkillExtensions.GetMaxSkillLevel(skill);

                kvp.Value.levelLabel.text = level.ToString();

                if (level >= maxLevel)
                {
                    kvp.Value.levelLabel.AddToClassList("hidden");
                    if (!kvp.Value.card.ClassListContains("IsMaxLevel"))
                    {
                        kvp.Value.card.AddToClassList("IsMaxLevel");
                        kvp.Value.toggle.SetEnabled(false);
                        kvp.Value.stepper.SetEnabled(false);
                        kvp.Value.toggle.SetValueWithoutNotify(false);
                    }
                }
                else
                {
                    kvp.Value.levelLabel.RemoveFromClassList("hidden");
                    if (kvp.Value.card.ClassListContains("IsMaxLevel"))
                    {
                        kvp.Value.card.RemoveFromClassList("IsMaxLevel");
                        bool global = MasterExpConfig.GlobalToggle;
                        kvp.Value.toggle.SetEnabled(!global);
                        kvp.Value.stepper.SetEnabled(!global);
                    }
                }
            }

            bool allMaxed = true;
            foreach (var kvp in _skillCards)
            {
                if (!kvp.Value.card.ClassListContains("IsMaxLevel"))
                {
                    allMaxed = false;
                    break;
                }
            }

            if (allMaxed)
            {
                _globalToggle.SetEnabled(false);
                _globalToggle.SetValueWithoutNotify(false);
                MasterExpConfig.GlobalToggle = false;
                _globalStepper.style.display = DisplayStyle.None;
            }
            else
            {
                _globalToggle.SetEnabled(true);
            }
        }

        private void OnGlobalToggleChanged(ChangeEvent<bool> evt)
        {
            MasterExpConfig.GlobalToggle = evt.newValue;
            UpdateAllVisuals();
            MasterExpSounds.PlayToggleOn();
        }

        private void OnIndividualToggleChanged(SkillID skill, bool value)
        {
            MasterExpConfig.SetIndividualToggle(skill, value);
            UpdateAllVisuals();
            MasterExpSounds.PlayToggleOn();
        }

        private void StartGlobalRepeat(int delta)
        {
            StopGlobalRepeat();
            _globalRepeatTimer = _root?.schedule.Execute(() =>
            {
                float before = MasterExpConfig.Multiplier;
                ChangeGlobalMultiplier(delta);
                if (Mathf.Approximately(before, MasterExpConfig.Multiplier))
                {
                    MasterExpSounds.PlayToggleOff();
                    StopGlobalRepeat();
                }
            }).Every(120).StartingIn(400);
        }

        private void StopGlobalRepeat()
        {
            _globalRepeatTimer?.Pause();
            _globalRepeatTimer = null;
        }

        private void StartIndividualRepeat(SkillID skill, int delta, Button btn)
        {
            StopIndividualRepeat(btn);
            var timer = _root?.schedule.Execute(() =>
            {
                float before = MasterExpConfig.GetMultiplierForSkill(skill);
                ChangeIndividualMultiplier(skill, delta, btn);
                if (Mathf.Approximately(before, MasterExpConfig.GetMultiplierForSkill(skill)))
                {
                    MasterExpSounds.PlayToggleOff();
                    StopIndividualRepeat(btn);
                }
            }).Every(120).StartingIn(400);
            _individualRepeatTimers[btn] = timer;
        }

        private void StopIndividualRepeat(Button btn)
        {
            if (_individualRepeatTimers.TryGetValue(btn, out var timer))
            {
                timer?.Pause();
                _individualRepeatTimers.Remove(btn);
            }
        }

        private void ChangeGlobalMultiplier(int delta)
        {
            float current = MasterExpConfig.Multiplier;
            float newVal = Mathf.Clamp(current + delta, 2f, 20f);
            if (Mathf.Approximately(current, newVal))
            {
                MasterExpSounds.PlayToggleOff();
                return;
            }
            MasterExpConfig.Multiplier = newVal;
            _globalValueLabel.text = newVal.ToString("F0");
            MasterExpSounds.PlayNavigation();
        }

        private void ChangeIndividualMultiplier(SkillID skill, int delta, Button btn = null)
        {
            float current = MasterExpConfig.GetMultiplierForSkill(skill);
            float newVal = Mathf.Clamp(current + delta, 2f, 20f);
            if (Mathf.Approximately(current, newVal))
            {
                MasterExpSounds.PlayToggleOff();
                return;
            }
            MasterExpConfig.SetIndividualMultiplier(skill, newVal);
            if (_skillCards.TryGetValue(skill, out var sc))
                sc.valueLabel.text = newVal.ToString("F0");
            MasterExpSounds.PlayNavigation();
        }
    }
}