using I2.Loc;
using MasterFishing.Definitions;
using MasterFishing.Helpers;
using MasterFishing.SharedUI;
using Pug.Sprite;
using UnityEngine;
using UnityEngine.UIElements;

namespace MasterFishing.UI
{
    [DefaultExecutionOrder(500)]
    public class MenuScript : MonoBehaviour
    {
        public SpriteObject pointerSR;

        private static VisualElement sharedCursorEl;
        private static int cursorRefCount;

        private VisualElement cursorEl;
        private UIDocument uiDoc;
        private string _lastLanguage;

        private Label catchesValueLabel;
        private Label lastCatchValueLabel;
        private Label timeValueLabel;
        private Label catches;
        private Label time;
        private Label events;
        private Label bonus;
        private Label bonusExp;
        private Label nameHeaderLabel;
        private Label chanceHeaderLabel;
        private Label modTitleLabel;
        private Label EventsValue;

        private ObjectID _lastCaughtFishID = ObjectID.None;

        private VisualElement encyclopediaEl;
        private bool isEncyclopediaOpen = false;
        private Button encyclopediaButton;
        private Button showButton;
        private Button _activeTabButton = null;
        private VisualTreeAsset _itemTemplate = null;
        private VisualElement dataContainer;

        private int _comboEventsCount = 0;
        private int _lootEventsCount = 0;

        private static FishingBiome _lastSelectedBiome = FishingBiome.Dirt;

        private int _lastScreenWidth;
        private int _lastScreenHeight;

        public static bool IsMouseOverUI { get; private set; }
        public static bool IsUIOpen { get; private set; }

        private void OnEnable()
        {
            uiDoc = GetComponent<UIDocument>();
            if (uiDoc == null) return;

            VisualElement root = uiDoc.rootVisualElement;
            if (root == null) return;

            dataContainer = root.Q<VisualElement>(className: "Small-Details");
            showButton = root.Q<Button>(className: "Small-Button-Action");
            encyclopediaButton = root.Q<Button>(className: "Small-Info-Button");
            catches = root.Q<Label>("Catches");
            time = root.Q<Label>("Time");
            events = root.Q<Label>("Events");
            bonus = root.Q<Label>("BonusExp");
            catchesValueLabel = root.Q<Label>("CatchesValue");
            lastCatchValueLabel = root.Q<Label>("LastCatchValue");
            timeValueLabel = root.Q<Label>("TimeValue");
            EventsValue = root.Q<Label>("EventsValue");
            bonusExp = root.Q<Label>("BonusExpValue");
            nameHeaderLabel = root.Q<Label>(className: "Enc-Header-Text-Name");
            chanceHeaderLabel = root.Q<Label>(className: "Enc-Header-Text-Chance");

            ApplyLocalization();

            if (dataContainer != null && showButton != null)
                showButton.clicked += OnShowButtonClicked;

            encyclopediaEl = root.Q<VisualElement>("Encyclopedia");
            if (encyclopediaEl != null)
            {
                encyclopediaEl.AddToClassList("menu-central-hidden");
                encyclopediaEl.pickingMode = PickingMode.Ignore;
                isEncyclopediaOpen = false;
            }

            if (encyclopediaButton != null && encyclopediaEl != null)
                encyclopediaButton.clicked += OnEncyclopediaButtonClicked;

            VisualElement closeBtn = root.Q<VisualElement>("CloseEncyclopediaBtn");
            if (closeBtn != null)
            {
                closeBtn.pickingMode = PickingMode.Position;
                closeBtn.RegisterCallback<PointerDownEvent>(OnCloseEncyclopediaPointerDown);
            }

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
                if (MasterFishingMod.CursorSprite != null)
                {
                    cursorEl.style.backgroundImage = new StyleBackground(MasterFishingMod.CursorSprite);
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

            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;

            var smallContainer = root.Q<VisualElement>("SmallContainer");
            if (smallContainer != null)
                smallContainer.pickingMode = PickingMode.Position;

            root.style.display = DisplayStyle.Flex;
            root.style.opacity = 0;
            root.pickingMode = PickingMode.Ignore;

            _lastLanguage = Manager.prefs.language;
            RefreshAllLabelFonts();

            if (MasterFishingMod.AssetBundle != null)
            {
                string templatePath = $"Assets/{MasterFishingMod.InternalName}/UI/ItemTemplate.uxml";
                _itemTemplate = MasterFishingMod.AssetBundle.LoadAsset<VisualTreeAsset>(templatePath);
            }

            InitializeEncyclopediaTabs(root);

            modTitleLabel = root.Q<Label>("ModTitle");
            if (modTitleLabel != null)
                modTitleLabel.text = $"{MasterFishingMod.Name} v{MasterFishingMod.Version}";

            if (showButton != null) showButton.focusable = false;
            if (encyclopediaButton != null) encyclopediaButton.focusable = false;

            UIBridge.OnCatchesUpdated += HandleCatchesUpdated;
            UIBridge.OnBonusXpUpdated += HandleBonusXpUpdated;
            UIBridge.OnLastCatchUpdated += HandleLastCatchUpdated;
            UIBridge.OnSessionTimeUpdated += HandleSessionTimeUpdated;
            UIBridge.OnSessionReset += HandleSessionReset;
            UIBridge.OnComboEventsUpdated += HandleComboEventsUpdated;
            UIBridge.OnLootEventsUpdated += HandleLootEventsUpdated;
        }

        private void OnDisable()
        {
            UIBridge.OnCatchesUpdated -= HandleCatchesUpdated;
            UIBridge.OnBonusXpUpdated -= HandleBonusXpUpdated;
            UIBridge.OnLastCatchUpdated -= HandleLastCatchUpdated;
            UIBridge.OnSessionTimeUpdated -= HandleSessionTimeUpdated;
            UIBridge.OnSessionReset -= HandleSessionReset;
            UIBridge.OnComboEventsUpdated -= HandleComboEventsUpdated;
            UIBridge.OnLootEventsUpdated -= HandleLootEventsUpdated;

            if (uiDoc?.rootVisualElement != null)
            {
                uiDoc.rootVisualElement.style.opacity = 0f;
                uiDoc.rootVisualElement.pickingMode = PickingMode.Ignore;
                uiDoc.rootVisualElement.style.display = DisplayStyle.None;
            }

            if (showButton != null) showButton.clicked -= OnShowButtonClicked;
            if (encyclopediaButton != null) encyclopediaButton.clicked -= OnEncyclopediaButtonClicked;

            if (uiDoc?.rootVisualElement != null)
            {
                VisualElement closeBtn = uiDoc.rootVisualElement.Q<VisualElement>("CloseEncyclopediaBtn");
                closeBtn?.UnregisterCallback<PointerDownEvent>(OnCloseEncyclopediaPointerDown);
            }

            IsMouseOverUI = false;
            IsUIOpen = false;

            cursorRefCount--;
            if (cursorRefCount <= 0)
            {
                cursorEl?.RemoveFromHierarchy();
                sharedCursorEl = null;
            }
            cursorEl = null;

            if (pointerSR != null)
                pointerSR.enabled = true;

            encyclopediaEl = null;
            showButton = null;
            encyclopediaButton = null;
            dataContainer = null;
            _activeTabButton = null;
            _itemTemplate = null;

            catches = null;
            time = null;
            events = null;
            bonus = null;
            catchesValueLabel = null;
            lastCatchValueLabel = null;
            timeValueLabel = null;
            EventsValue = null;
            bonusExp = null;
            nameHeaderLabel = null;
            chanceHeaderLabel = null;
            modTitleLabel = null;
            _lastCaughtFishID = ObjectID.None;
        }

        private void Update()
        {
            bool uiVisible = uiDoc?.rootVisualElement != null && uiDoc.rootVisualElement.resolvedStyle.opacity > 0.01f;
            IsUIOpen = uiVisible;

            if (cursorEl == null)
            {
                IsMouseOverUI = false;
                return;
            }

            if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
            {
                _lastScreenWidth = Screen.width;
                _lastScreenHeight = Screen.height;
            }

            if (!uiVisible)
            {
                IsMouseOverUI = false;
                cursorEl.style.display = DisplayStyle.None;
                return;
            }

            Vector2 mousePos = Input.mousePosition;
            Vector2 localMousePos = RuntimePanelUtils.ScreenToPanel(
                uiDoc.rootVisualElement.panel,
                new Vector2(mousePos.x, Screen.height - mousePos.y));

            cursorEl.style.display = DisplayStyle.Flex;
            cursorEl.style.left = localMousePos.x;
            cursorEl.style.top = localMousePos.y;
            cursorEl.BringToFront();

            VisualElement elementUnderMouse = uiDoc.rootVisualElement.panel.Pick(localMousePos);
            IsMouseOverUI = elementUnderMouse != null
                && elementUnderMouse != uiDoc.rootVisualElement
                && elementUnderMouse.pickingMode != PickingMode.Ignore;

            if (isEncyclopediaOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                ToggleEncyclopedia();
                Input.ResetInputAxes();
                return;
            }

            string currentLang = Manager.prefs.language;
            if (currentLang != _lastLanguage)
            {
                _lastLanguage = currentLang;
                ApplyLocalization();
                RefreshAllLabelFonts();
            }
        }

        private void LateUpdate()
        {
            if (!IsUIOpen || cursorEl == null || uiDoc?.rootVisualElement?.panel == null) return;

            float desired = GetGameCursorPixelWidth();
            if (desired <= 0f) desired = 31f;
            if (pointerSR != null)
                desired *= Mathf.Max(pointerSR.transform.lossyScale.x, 1f);

            float scale = uiDoc.rootVisualElement.panel.scaledPixelsPerPoint;
            if (scale <= 0f) scale = 1f;
            float panelUnits = desired / scale;
            cursorEl.style.width = panelUnits;
            cursorEl.style.height = panelUnits;

            float offsetPixels = 1f;
            float offset = offsetPixels / scale;
            cursorEl.style.translate = new Translate(-offset, -offset, 0);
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

        private void HandleCatchesUpdated(int count)
        {
            if (catchesValueLabel != null)
                catchesValueLabel.text = FormatHelper.FormatCount(count);
        }

        private void HandleBonusXpUpdated(int count)
        {
            if (bonusExp != null)
                bonusExp.text = FormatHelper.FormatCount(count);
        }

        private void HandleLastCatchUpdated(ObjectID id)
        {
            _lastCaughtFishID = id;
            if (lastCatchValueLabel == null) return;

            if (id == ObjectID.None)
            {
                lastCatchValueLabel.text = "None";
                return;
            }

            var tempBuffer = new ContainedObjectsBuffer
            {
                objectData = new ObjectDataCD { objectID = id }
            };
            var nameResult = PlayerController.GetObjectName(tempBuffer, true);
            lastCatchValueLabel.text = (nameResult != null && !string.IsNullOrEmpty(nameResult.text)) ? nameResult.text : "Unknown";

            RefreshAllLabelFonts();
        }

        private void HandleSessionTimeUpdated(double elapsed)
        {
            if (timeValueLabel == null) return;

            if (elapsed <= 0)
            {
                timeValueLabel.text = "00:00";
                return;
            }

            int h = (int)(elapsed / 3600);
            int m = (int)((elapsed % 3600) / 60);
            int s = (int)(elapsed % 60);
            timeValueLabel.text = h > 0 ? $"{h:D2}:{m:D2}:{s:D2}" : $"{m:D2}:{s:D2}";
        }

        private void HandleSessionReset()
        {
            if (catchesValueLabel != null) catchesValueLabel.text = "0";
            if (bonusExp != null) bonusExp.text = "0";
            if (lastCatchValueLabel != null) lastCatchValueLabel.text = "None";
            if (timeValueLabel != null) timeValueLabel.text = "00:00";
            _lastCaughtFishID = ObjectID.None;
        }

        private void HandleComboEventsUpdated(int count)
        {
            _comboEventsCount = count;
            UpdateEventsVisualLabel();
        }

        private void HandleLootEventsUpdated(int count)
        {
            _lootEventsCount = count;
            UpdateEventsVisualLabel();
        }

        private void UpdateEventsVisualLabel()
        {
            if (EventsValue != null)
            {
                int totalEvents = _comboEventsCount + _lootEventsCount;
                EventsValue.text = totalEvents.ToString();
            }
        }

        private void OnShowButtonClicked()
        {
            if (dataContainer == null || showButton == null) return;
            dataContainer.ToggleInClassList("Small-Details-Expanded");
            bool isExpanded = dataContainer.ClassListContains("Small-Details-Expanded");
            showButton.text = isExpanded ? FormatHelper.Localize("Hide") : FormatHelper.Localize("Show");
            showButton.ToggleInClassList("Small-Button-Action-Active");
        }

        private void OnEncyclopediaButtonClicked() => ToggleEncyclopedia();

        private void OnCloseEncyclopediaPointerDown(PointerDownEvent evt)
        {
            if (isEncyclopediaOpen) ToggleEncyclopedia();
            evt.StopPropagation();
        }

        public void ToggleEncyclopedia()
        {
            if (encyclopediaEl == null) return;

            isEncyclopediaOpen = !isEncyclopediaOpen;

            if (isEncyclopediaOpen)
            {
                ApplyLocalization();
                encyclopediaEl.RemoveFromClassList("menu-central-hidden");
                encyclopediaEl.AddToClassList("menu-central-visible");
                encyclopediaEl.pickingMode = PickingMode.Position;
                UpdateEncyclopediaContent(_lastSelectedBiome);
                ModUICoordinator.NotifyUIOpened(MasterFishingMod.InternalName, "encyclopedia");
            }
            else
            {
                encyclopediaEl.RemoveFromClassList("menu-central-visible");
                encyclopediaEl.AddToClassList("menu-central-hidden");
                encyclopediaEl.pickingMode = PickingMode.Ignore;
            }
        }

        private void ApplyLocalization()
        {
            if (catches != null) catches.text = FormatHelper.Localize("Catches");
            if (time != null) time.text = FormatHelper.Localize("Time");
            if (events != null) events.text = FormatHelper.Localize("Events");
            if (bonus != null) bonus.text = FormatHelper.Localize("BonusExp");
            if (nameHeaderLabel != null) nameHeaderLabel.text = FormatHelper.Localize("Name");
            if (chanceHeaderLabel != null) chanceHeaderLabel.text = FormatHelper.Localize("Chance");

            if (showButton != null && dataContainer != null)
            {
                bool isExpanded = dataContainer.ClassListContains("Small-Details-Expanded");
                showButton.text = isExpanded ? FormatHelper.Localize("Hide") : FormatHelper.Localize("Show");
            }

            if (encyclopediaButton != null)
                encyclopediaButton.text = FormatHelper.Localize("Encyclopedia");

            if (uiDoc?.rootVisualElement != null)
            {
                VisualElement tabsBar = uiDoc.rootVisualElement.Q<VisualElement>("Tabs-Bar");
                tabsBar?.Query<Button>().ForEach(btn =>
                {
                    if (btn.userData is FishingBiome biome)
                        btn.text = FishingDatabase.GetBiomeLocalizeName(biome);
                });
            }

            if (lastCatchValueLabel != null && _lastCaughtFishID != ObjectID.None)
            {
                var tempBuffer = new ContainedObjectsBuffer
                {
                    objectData = new ObjectDataCD { objectID = _lastCaughtFishID }
                };
                var nameResult = PlayerController.GetObjectName(tempBuffer, true);
                if (nameResult != null && !string.IsNullOrEmpty(nameResult.text))
                    lastCatchValueLabel.text = nameResult.text;
            }

            if (isEncyclopediaOpen)
                UpdateEncyclopediaContent(_lastSelectedBiome);
        }

        private void RefreshAllLabelFonts()
        {
            bool isAsian = false;
            string lang = Manager.prefs.language;
            if (!string.IsNullOrEmpty(lang))
            {
                lang = lang.ToLowerInvariant();
                isAsian = lang == "ja" || lang == "ko" || lang == "th" || lang.StartsWith("zh");
            }

            string classToAdd = isAsian ? "font-asian" : "font-latin";
            string classToRemove = isAsian ? "font-latin" : "font-asian";

            Label[] headerLabels = { catches, time, events, bonus, lastCatchValueLabel, nameHeaderLabel, chanceHeaderLabel };
            foreach (var label in headerLabels)
            {
                if (label == null) continue;
                label.RemoveFromClassList(classToRemove);
                label.AddToClassList(classToAdd);
            }

            if (uiDoc?.rootVisualElement == null) return;
            VisualElement root = uiDoc.rootVisualElement;

            root.Q<VisualElement>("Tabs-Bar")?.Query<Button>().ForEach(btn =>
            {
                btn.RemoveFromClassList(classToRemove);
                btn.AddToClassList(classToAdd);
            });

            StyleLength buttonFontSize = isAsian ? 14 : StyleKeyword.Null;

            if (showButton != null)
            {
                showButton.RemoveFromClassList(classToRemove);
                showButton.AddToClassList(classToAdd);
                showButton.style.fontSize = buttonFontSize;
            }

            if (encyclopediaButton != null)
            {
                encyclopediaButton.RemoveFromClassList(classToRemove);
                encyclopediaButton.AddToClassList(classToAdd);
                encyclopediaButton.style.fontSize = buttonFontSize;
            }

            root.Query<Label>(className: "Enc-Item-Name").ForEach(lbl =>
            {
                lbl.RemoveFromClassList(classToRemove);
                lbl.AddToClassList(classToAdd);
            });

            root.Query<Label>(className: "Enc-Item-Chance").ForEach(lbl =>
            {
                lbl.RemoveFromClassList(classToRemove);
                lbl.AddToClassList(classToAdd);
            });
        }

        private void InitializeEncyclopediaTabs(VisualElement root)
        {
            VisualElement tabsBar = root.Q<VisualElement>("Tabs-Bar");
            if (tabsBar == null) return;

            tabsBar.Clear();
            _activeTabButton = null;

            foreach (FishingBiome biome in System.Enum.GetValues(typeof(FishingBiome)))
            {
                Button biomeButton = new Button();
                biomeButton.text = FishingDatabase.GetBiomeLocalizeName(biome);
                biomeButton.userData = biome;

                biomeButton.focusable = false;

                biomeButton.clicked += () => SelectBiomeTab(biomeButton, (FishingBiome)biomeButton.userData);

                tabsBar.Add(biomeButton);

                if (biome == _lastSelectedBiome)
                    SelectBiomeTab(biomeButton, biome);
            }

            RefreshAllLabelFonts();
        }

        private void SelectBiomeTab(Button clickedButton, FishingBiome biome)
        {
            if (clickedButton == _activeTabButton) return;

            _activeTabButton?.RemoveFromClassList("active-tab");
            _activeTabButton = clickedButton;
            _activeTabButton.AddToClassList("active-tab");

            _lastSelectedBiome = biome;
            UpdateEncyclopediaContent(biome);
        }

        private void UpdateEncyclopediaContent(FishingBiome biome)
        {
            if (uiDoc?.rootVisualElement == null) return;

            ScrollView itemsContainer = uiDoc.rootVisualElement.Q<ScrollView>("Items-Scroll-Container");
            if (itemsContainer == null) return;

            itemsContainer.Clear();

            if (!FishingDatabase.EncyclopediaData.ContainsKey(biome)) return;

            foreach (var item in FishingDatabase.EncyclopediaData[biome])
            {
                if (_itemTemplate == null) continue;

                VisualElement itemRow = _itemTemplate.CloneTree();
                VisualElement iconEl = itemRow.Q<VisualElement>("ItemIcon");
                Label nameLabel = itemRow.Q<Label>("ItemName");
                Label chanceLabel = itemRow.Q<Label>("ItemChance");

                ObjectInfo gameItemInfo = PugDatabase.GetObjectInfo(item.itemId, 0);

                if (nameLabel != null)
                {
                    string displayName = item.itemId.ToString();
                    if (gameItemInfo != null)
                    {
                        string translationKey = $"Items/{gameItemInfo.objectID}";
                        string localized = LocalizationManager.GetTranslation(translationKey);
                        if (string.IsNullOrEmpty(localized))
                            localized = LocalizationManager.GetTranslation(gameItemInfo.objectID.ToString());
                        if (!string.IsNullOrEmpty(localized))
                            displayName = localized;
                    }
                    nameLabel.text = displayName;
                }

                if (chanceLabel != null)
                    chanceLabel.text = $"{item.dropChance:F2}%";

                if (iconEl != null && gameItemInfo?.icon != null)
                    iconEl.style.backgroundImage = new StyleBackground(
                        UnityEngine.UIElements.Background.FromSprite(gameItemInfo.icon)
                    );

                itemsContainer.Add(itemRow);
            }

            RefreshAllLabelFonts();
        }
    }
}