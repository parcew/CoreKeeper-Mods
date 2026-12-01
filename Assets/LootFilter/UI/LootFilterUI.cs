using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Pug.Sprite;
using PugMod;
using LootFilter.Config;
using LootFilter.Definitions;
using LootFilter.Helpers;
using LootFilter.Sounds;

namespace LootFilter.UI
{
    [DefaultExecutionOrder(500)]
    public partial class LootFilterUI : MonoBehaviour
    {
        private UIDocument _uiDoc;
        private VisualElement _root;

        private Button _btnExplore;
        private Button _btnSearch;
        private Button _btnBlocked;
        private Button _btnSettings;
        private List<Button> _allTabButtons = new List<Button>();

        private Label _exploreTitleLabel;
        private Label _searchTitleLabel;
        private Label _blockedTitleLabel;
        private Label _settingsTitleLabel;

        private ScrollView _subCategoryScroll;
        private List<Button> _subCategoryButtons = new List<Button>();
        private Button _activeSubCategoryButton;

        private VisualElement _exploreGrid;
        private Label _exploreCounter;
        private Button _btnPrevPage;
        private Button _btnNextPage;
        private Label _pageLabel;

        private TextField _searchQueryField;
        private VisualElement _searchGrid;
        private Label _searchCounter;
        private Button _btnSearchPrevPage;
        private Button _btnSearchNextPage;
        private Label _searchPageLabel;
        private int _searchPage;
        private string _searchQuery = "";
        private List<LootFilterUIHelper.ObjectEntry> _searchResults = new List<LootFilterUIHelper.ObjectEntry>();

        private VisualElement _blockedGrid;
        private Label _blockedCounter;
        private Button _btnClearAll;
        private int _blockedPage = 0;
        private Button _btnBlockedPrevPage;
        private Button _btnBlockedNextPage;
        private Label _blockedPageLabel;

        private Toggle _toggleFilterActive;
        private Toggle _toggleBlockAll;
        private Toggle _toggleSpawnOnAltClick;
        private Label _labelFilterActive;
        private Label _labelBlockAll;
        private Label _labelAltClickSpawn;

        private LootFilterNotification Notification => LootFilterMod.Notification;

        public SpriteObject pointerSR;
        private static VisualElement sharedCursorEl;
        private static int cursorRefCount;
        private VisualElement cursorEl;

        private int _lastScreenWidth;
        private int _lastScreenHeight;
        private int _currentPage = 0;
        private const int ItemsPerPage = 48;
        private const int SearchItemsPerPage = 40;
        private ObjectIDCategoryDataBlock _currentCategory;
        private int _currentTabIndex = 0;
        private List<ObjectIDCategoryDataBlock> _allCategories;
        private List<LootFilterUIHelper.ObjectEntry> _allObjectEntries = new List<LootFilterUIHelper.ObjectEntry>();
        private List<LootFilterUIHelper.ObjectEntry> _filteredObjectEntries = new List<LootFilterUIHelper.ObjectEntry>();
        private List<int> _filteredBlockedIDs = new List<int>();
        private bool _objectListBuilt = false;

        public static bool IsMouseOverUI { get; private set; }
        public static bool IsUIOpen { get; private set; }

        private VisualElement _tooltipContainer;
        private Label _tooltipLabel;
        private VisualElement _tooltipLockIcon;

        void Awake()
        {
            _uiDoc = GetComponent<UIDocument>();
            LootFilterCategories.Initialize();
            FilterListConfig.Initialize();
        }

        void OnEnable()
        {
            IsUIOpen = true;
            _root = _uiDoc.rootVisualElement;
            if (_root == null) return;

            _btnExplore = _root.Q<Button>("BtnExplore");
            _btnSearch = _root.Q<Button>("BtnSearch");
            _btnBlocked = _root.Q<Button>("BtnBlocked");
            _btnSettings = _root.Q<Button>("BtnSettings");

            _allTabButtons = new List<Button> { _btnExplore, _btnSearch, _btnBlocked, _btnSettings };

            _subCategoryScroll = _root.Q<ScrollView>("SubCategoryScroll");

            _exploreGrid = _root.Q<VisualElement>("ExploreGrid");
            _exploreCounter = _root.Q<Label>("ExploreCounter");
            _btnPrevPage = _root.Q<Button>("BtnPrevPage");
            _btnNextPage = _root.Q<Button>("BtnNextPage");
            _pageLabel = _root.Q<Label>("PageLabel");

            _searchQueryField = _root.Q<TextField>("SearchQueryField");
            _searchGrid = _root.Q<VisualElement>("SearchGrid");
            _searchCounter = _root.Q<Label>("SearchCounter");
            _btnSearchPrevPage = _root.Q<Button>("BtnSearchPrevPage");
            _btnSearchNextPage = _root.Q<Button>("BtnSearchNextPage");
            _searchPageLabel = _root.Q<Label>("SearchPageLabel");

            _blockedGrid = _root.Q<VisualElement>("BlockedGrid");
            _blockedCounter = _root.Q<Label>("BlockedCounter");
            _btnClearAll = _root.Q<Button>("BtnClearAll");
            _btnBlockedPrevPage = _root.Q<Button>("BtnBlockedPrevPage");
            _btnBlockedNextPage = _root.Q<Button>("BtnBlockedNextPage");
            _blockedPageLabel = _root.Q<Label>("BlockedPageLabel");

            _toggleFilterActive = _root.Q<Toggle>("ToggleFilterActive");
            _toggleBlockAll = _root.Q<Toggle>("ToggleBlockAll");
            _toggleSpawnOnAltClick = _root.Q<Toggle>("ToggleSpawnOnAltClick");

            _exploreTitleLabel = _root.Q<Label>("ExploreTitleLabel");
            if (_exploreTitleLabel != null)
                _exploreTitleLabel.text = API.Localization.GetLocalizedTerm("LootFilter/Explore");
            _searchTitleLabel = _root.Q<Label>("SearchTitleLabel");
            if (_searchTitleLabel != null)
                _searchTitleLabel.text = API.Localization.GetLocalizedTerm("LootFilter/Search");
            _blockedTitleLabel = _root.Q<Label>("BlockedTitleLabel");
            if (_blockedTitleLabel != null)
                _blockedTitleLabel.text = API.Localization.GetLocalizedTerm("LootFilter/Blocked");
            _settingsTitleLabel = _root.Q<Label>("SettingsTitleLabel");
            if (_settingsTitleLabel != null)
                _settingsTitleLabel.text = API.Localization.GetLocalizedTerm("LootFilter/Settings");

            _searchQueryField.textEdition.placeholder = API.Localization.GetLocalizedTerm("LootFilter/SearchPlaceholder");
            _btnClearAll.text = API.Localization.GetLocalizedTerm("LootFilter/ClearAll");
            _labelFilterActive = _root.Q<Label>("LabelFilterActive");
            if (_labelFilterActive != null)
                _labelFilterActive.text = API.Localization.GetLocalizedTerm("LootFilter/FilterActive");
            _labelBlockAll = _root.Q<Label>("LabelBlockAll");
            if (_labelBlockAll != null)
                _labelBlockAll.text = API.Localization.GetLocalizedTerm("LootFilter/BlockAll");
            _labelAltClickSpawn = _root.Q<Label>("LabelAltClickSpawn");
            if (_labelAltClickSpawn != null)
                _labelAltClickSpawn.text = API.Localization.GetLocalizedTerm("LootFilter/AltClickSpawn");

            foreach (var btn in _allTabButtons) btn.focusable = false;

            _btnExplore.clicked += () => SelectTab(0);
            _btnSearch.clicked += () => SelectTab(1);
            _btnBlocked.clicked += () => SelectTab(2);
            _btnSettings.clicked += () => SelectTab(3);

            _searchQueryField.RegisterValueChangedCallback(evt =>
            {
                _searchQuery = evt.newValue.Trim().ToLower();
                _searchPage = 0;
                BuildObjectListIfNeeded();

                if (string.IsNullOrEmpty(_searchQuery))
                {
                    _searchResults.Clear();
                }
                else
                {
                    _searchResults = _allObjectEntries
                        .Where(entry => LootFilterTextHelper.GetLocalizedItemName(entry.ObjectID).ToLower().Contains(_searchQuery))
                        .ToList();
                }

                RefreshSearchGrid();
                UpdateSubCategoriesForSearch();
            });

            if (!string.IsNullOrEmpty(_searchQuery))
            {
                _searchQueryField.SetValueWithoutNotify(_searchQuery);
                BuildObjectListIfNeeded();
                _searchResults = _allObjectEntries
                    .Where(entry => LootFilterTextHelper.GetLocalizedItemName(entry.ObjectID).ToLower().Contains(_searchQuery))
                    .ToList();
            }

            _btnPrevPage.clicked += () => { if (_currentPage > 0) { _currentPage--; RefreshExploreGrid(); LootFilterSounds.PlayNavigation(transform.position); } };
            _btnNextPage.clicked += () =>
            {
                int totalPages = Mathf.CeilToInt((float)_filteredObjectEntries.Count / ItemsPerPage);
                if (_currentPage < totalPages - 1) { _currentPage++; RefreshExploreGrid(); LootFilterSounds.PlayNavigation(transform.position); }
            };

            _btnSearchPrevPage.clicked += () => { if (_searchPage > 0) { _searchPage--; RefreshSearchGrid(); LootFilterSounds.PlayNavigation(transform.position); } };
            _btnSearchNextPage.clicked += () =>
            {
                int totalPages = Mathf.CeilToInt((float)_searchResults.Count / SearchItemsPerPage);
                if (_searchPage < totalPages - 1) { _searchPage++; RefreshSearchGrid(); LootFilterSounds.PlayNavigation(transform.position); }
            };

            _btnBlockedPrevPage.clicked += () => { if (_blockedPage > 0) { _blockedPage--; RefreshBlockedGrid(); LootFilterSounds.PlayNavigation(transform.position); } };
            _btnBlockedNextPage.clicked += () =>
            {
                int totalPages = Mathf.CeilToInt((float)_filteredBlockedIDs.Count / ItemsPerPage);
                if (_blockedPage < totalPages - 1) { _blockedPage++; RefreshBlockedGrid(); LootFilterSounds.PlayNavigation(transform.position); }
            };

            _toggleFilterActive.value = FilterListConfig.FilterActive;
            _toggleFilterActive.SetEnabled(!FilterListConfig.BlockAll);
            _toggleFilterActive.RegisterValueChangedCallback(evt =>
            {
                FilterListConfig.FilterActive = evt.newValue;
                LootFilterSounds.PlayFilterToggle(transform.position);
            });

            _toggleBlockAll.value = FilterListConfig.BlockAll;
            _toggleBlockAll.RegisterValueChangedCallback(evt =>
            {
                bool newValue = evt.newValue;
                FilterListConfig.BlockAll = newValue;
                if (newValue)
                {
                    FilterListConfig.FilterActive = true;
                    _toggleFilterActive.value = true;
                    _toggleFilterActive.SetEnabled(false);
                }
                else
                {
                    _toggleFilterActive.SetEnabled(true);
                }
                LootFilterSounds.PlayFilterToggle(transform.position);
            });

            _toggleSpawnOnAltClick.value = FilterListConfig.SpawnOnAltClick;
            _toggleSpawnOnAltClick.RegisterValueChangedCallback(evt =>
            {
                FilterListConfig.SpawnOnAltClick = evt.newValue;
                LootFilterSounds.PlayFilterToggle(transform.position);
            });

            _btnClearAll.clicked += () =>
            {
                FilterListConfig.ClearBlockedIDs();
                _blockedPage = 0;
                RefreshAll();
                if (_currentTabIndex == 2) UpdateSubCategoriesForBlocked();
                LootFilterSounds.PlayNavigation(transform.position);
            };

            FilterListConfig.OnListChanged += HandleListChanged;

            _tooltipContainer = new VisualElement();
            _tooltipContainer.AddToClassList("TooltipContainer");
            _tooltipContainer.pickingMode = PickingMode.Ignore;

            _tooltipLockIcon = new VisualElement();
            _tooltipLockIcon.AddToClassList("TooltipLockIcon");
            _tooltipLockIcon.pickingMode = PickingMode.Ignore;
            _tooltipContainer.Add(_tooltipLockIcon);

            _tooltipLabel = new Label();
            _tooltipLabel.AddToClassList("TooltipLabel");
            _tooltipLabel.pickingMode = PickingMode.Ignore;
            _tooltipContainer.Add(_tooltipLabel);

            _root.Add(_tooltipContainer);

            _root.RegisterCallback<PointerDownEvent>(evt => _tooltipContainer.RemoveFromClassList("TooltipVisible"));

            BuildSubCategories();
            SelectTab(0);
            SetupCursor(_root);
            RefreshAll();
        }

        void OnDisable()
        {
            FilterListConfig.OnListChanged -= HandleListChanged;
            IsUIOpen = false;
            IsMouseOverUI = false;
            TeardownCursor();
            FilterListConfig.Save();
        }

        void Update()
        {
            var liveRoot = _uiDoc?.rootVisualElement;
            if (cursorEl == null || liveRoot?.panel == null) { IsMouseOverUI = false; return; }

            if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
            {
                _lastScreenWidth = Screen.width;
                _lastScreenHeight = Screen.height;
            }

            Vector2 mousePos = Input.mousePosition;
            Vector2 localMousePos = RuntimePanelUtils.ScreenToPanel(liveRoot.panel,
                new Vector2(mousePos.x, Screen.height - mousePos.y));

            cursorEl.style.display = DisplayStyle.Flex;
            cursorEl.style.left = localMousePos.x;
            cursorEl.style.top = localMousePos.y;
            cursorEl.BringToFront();

            VisualElement elementUnderMouse = liveRoot.panel.Pick(localMousePos);
            IsMouseOverUI = elementUnderMouse != null && elementUnderMouse != liveRoot
                && elementUnderMouse.pickingMode != PickingMode.Ignore;

            FilterListConfig.Update();
        }

        void LateUpdate()
        {
            var liveRoot = _uiDoc?.rootVisualElement;
            if (cursorEl == null || liveRoot?.panel == null) return;

            float desired = GetGameCursorPixelWidth();
            if (desired <= 0f) desired = 31f;
            if (pointerSR != null) desired *= Mathf.Max(pointerSR.transform.lossyScale.x, 1f);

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
                if (LootFilterMod.CursorSprite != null)
                {
                    cursorEl.style.backgroundImage = new StyleBackground(LootFilterMod.CursorSprite);
                    cursorEl.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(BackgroundSizeType.Contain));
                }
                cursorEl.style.display = DisplayStyle.None;
                root.Add(cursorEl);
                sharedCursorEl = cursorEl;
            }
            else
            {
                cursorEl = sharedCursorEl;
                if (!root.Contains(cursorEl)) root.Add(cursorEl);
            }
            cursorRefCount++;
            if (pointerSR != null) pointerSR.enabled = false;
            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;
        }

        private void TeardownCursor()
        {
            IsMouseOverUI = false;
            cursorRefCount--;
            if (cursorRefCount <= 0) { cursorEl?.RemoveFromHierarchy(); sharedCursorEl = null; }
            cursorEl = null;
            if (pointerSR != null) pointerSR.enabled = true;
        }

        private float GetGameCursorPixelWidth()
        {
            if (pointerSR == null) return 0f;
            SpriteRenderer sr = pointerSR.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null) return 0f;
            if (Manager.ui?.UICamera == null) return 0f;

            Camera uiCam = Manager.ui.UICamera.GetComponent<Camera>();
            if (uiCam == null) return 0f;

            bool wasEnabled = pointerSR.enabled;
            pointerSR.enabled = true;
            Vector3 min = uiCam.WorldToScreenPoint(sr.bounds.min);
            Vector3 max = uiCam.WorldToScreenPoint(sr.bounds.max);
            if (!wasEnabled) pointerSR.enabled = false;

            return Mathf.Abs(max.x - min.x);
        }

        private void HandleListChanged()
        {
            if (_currentTabIndex == 0)
            {
                RefreshExploreGrid();
            }
            else if (_currentTabIndex == 1)
            {
                RefreshSearchGrid();
            }
            else if (_currentTabIndex == 2)
            {
                _blockedPage = 0;
                RefreshBlockedGrid();
                if (_currentCategory != null && _filteredBlockedIDs.Count == 0)
                {
                    _currentCategory = null;
                    RefreshBlockedGrid();
                }
                UpdateSubCategoriesForBlocked();
            }
        }

        private void RefreshAll() { RefreshExploreGrid(); RefreshBlockedGrid(); }

        private void BuildSubCategories()
        {
            _allCategories = LootFilterCategories.GetCategories().ToList();
            ShowCategories(_allCategories);
            SelectActiveCategoryButton();
        }

        private void ShowCategories(List<ObjectIDCategoryDataBlock> categories)
        {
            _subCategoryScroll.contentContainer.Clear();
            _subCategoryButtons.Clear();

            foreach (var category in categories)
            {
                var btn = CreateSubCategoryButton(category);
                _subCategoryScroll.contentContainer.Add(btn);
                _subCategoryButtons.Add(btn);
            }
        }

        private Button CreateSubCategoryButton(ObjectIDCategoryDataBlock category)
        {
            var btn = new Button();
            btn.focusable = false;
            btn.AddToClassList("SubCategoryButton");
            btn.userData = category;

            btn.clicked += () =>
            {
                if (_currentTabIndex != 1 && _currentTabIndex != 2)
                    SelectTab(0);

                _currentCategory = category;
                _currentPage = 0;
                SetActiveSubCategoryButton(btn);

                if (_currentTabIndex == 1)
                {
                    _searchPage = 0;
                    RefreshSearchGrid();
                    UpdateSubCategoriesForSearch();
                }
                else if (_currentTabIndex == 2)
                {
                    _blockedPage = 0;
                    RefreshBlockedGrid();
                    UpdateSubCategoriesForBlocked();
                }
                else
                {
                    RefreshExploreGrid();
                    SelectActiveCategoryButton();
                }

                LootFilterSounds.PlayNavigation(transform.position);
            };

            var icon = new VisualElement();
            icon.AddToClassList("SubCategoryIcon");
            if (category != null)
            {
                Sprite sprite = category.icon;
                if (sprite != null)
                    LootFilterUIHelper.SetSubCategoryIcon(icon, sprite);
                else
                    icon.style.display = DisplayStyle.None;
            }
            else
            {
                icon.AddToClassList("AllIcon");
                icon.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(28f, 28f));
                icon.style.backgroundPositionX = new StyleBackgroundPosition(new BackgroundPosition(BackgroundPositionKeyword.Center));
                icon.style.backgroundPositionY = new StyleBackgroundPosition(new BackgroundPosition(BackgroundPositionKeyword.Center));
                icon.style.backgroundRepeat = new StyleBackgroundRepeat(new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat));
            }
            btn.Add(icon);

            var label = new Label();
            label.AddToClassList("SubCategoryName");
            label.text = LootFilterCategories.GetDisplayName(category);
            label.tooltip = label.text;
            btn.Add(label);

            return btn;
        }

        private void SetActiveSubCategoryButton(Button activeButton)
        {
            if (_activeSubCategoryButton != null)
                _activeSubCategoryButton.RemoveFromClassList("SubCategoryActive");
            _activeSubCategoryButton = activeButton;
            activeButton.AddToClassList("SubCategoryActive");
        }

        private void SelectActiveCategoryButton()
        {
            Button targetBtn = null;
            if (_currentCategory != null)
            {
                targetBtn = _subCategoryButtons.FirstOrDefault(b => object.Equals(b.userData, _currentCategory));
            }
            if (targetBtn == null)
            {
                _currentCategory = null;
                targetBtn = _subCategoryButtons.FirstOrDefault();
            }
            if (targetBtn != null)
                SetActiveSubCategoryButton(targetBtn);
        }

        private void SelectTab(int tabIndex)
        {
            if (tabIndex != _currentTabIndex)
                LootFilterSounds.PlayNavigation(transform.position);

            _currentTabIndex = tabIndex;
            foreach (var btn in _allTabButtons)
                btn.EnableInClassList("TabActive", false);
            _allTabButtons[tabIndex].EnableInClassList("TabActive", true);

            var tabContents = new[] { "ExploreContent", "SearchContent", "BlockedContent", "SettingsContent" };
            for (int i = 0; i < tabContents.Length; i++)
            {
                var content = _root.Q<VisualElement>(tabContents[i]);
                if (content != null)
                    content.style.display = i == tabIndex ? DisplayStyle.Flex : DisplayStyle.None;
            }

            var subCategoryPanel = _root.Q<VisualElement>("SubCategoryPanel");
            if (subCategoryPanel != null)
            {
                subCategoryPanel.style.display = DisplayStyle.Flex;

                if (tabIndex == 1)
                {
                    _currentCategory = null;
                    _activeSubCategoryButton = null;
                    RefreshSearchGrid();
                    UpdateSubCategoriesForSearch();
                }
                else if (tabIndex == 2)
                {
                    _currentCategory = null;
                    _activeSubCategoryButton = null;
                    _blockedPage = 0;
                    RefreshBlockedGrid();
                    UpdateSubCategoriesForBlocked();
                }
                else if (tabIndex == 0)
                {
                    _currentCategory = null;
                    _currentPage = 0;
                    ShowCategories(_allCategories);
                    SelectActiveCategoryButton();
                    RefreshExploreGrid();
                }
                else
                {
                    _currentCategory = null;
                    _activeSubCategoryButton = null;
                    ShowCategories(_allCategories);
                    SelectActiveCategoryButton();
                }
            }
        }

        private void RefreshExploreGrid()
        {
            _tooltipContainer.RemoveFromClassList("TooltipVisible");
            BuildObjectListIfNeeded();
            if (_exploreGrid == null) return;
            _exploreGrid.Clear();

            _filteredObjectEntries = _allObjectEntries.Where(PassesExploreFilter).ToList();

            int blockedCount = FilterListConfig.BlockedIDs.Count();
            if (_exploreCounter != null)
            {
                string itemsFormat = API.Localization.GetLocalizedTerm("LootFilter/ShowingItems") ?? "Showing {0} items";
                string blockedFormat = API.Localization.GetLocalizedTerm("LootFilter/BlockedCount") ?? "{0} blocked";
                _exploreCounter.text = string.Format(itemsFormat, _filteredObjectEntries.Count)
                    + " · " + string.Format(blockedFormat, blockedCount);
            }

            int totalPages = Mathf.CeilToInt((float)_filteredObjectEntries.Count / ItemsPerPage);
            _currentPage = Mathf.Clamp(_currentPage, 0, Mathf.Max(0, totalPages - 1));

            int startIndex = _currentPage * ItemsPerPage;
            int endIndex = Mathf.Min(startIndex + ItemsPerPage, _filteredObjectEntries.Count);

            if (_pageLabel != null)
                _pageLabel.text = $"{_currentPage + 1}/{Mathf.Max(1, totalPages)}";

            _btnPrevPage.SetEnabled(_currentPage > 0);
            _btnNextPage.SetEnabled(_currentPage < totalPages - 1);

            for (int i = startIndex; i < endIndex; i++)
                _exploreGrid.Add(CreateExploreSlot(_filteredObjectEntries[i]));
        }

        private bool PassesExploreFilter(LootFilterUIHelper.ObjectEntry entry)
        {
            ObjectID id = entry.ObjectID;

            if (_currentCategory != null && !LootFilterCategories.ObjectHasCategory(id, _currentCategory))
                return false;

            return true;
        }

        private VisualElement CreateExploreSlot(LootFilterUIHelper.ObjectEntry entry)
        {
            ObjectID objectID = entry.ObjectID;
            int variation = entry.Variation;

            var slot = new Button();
            slot.focusable = false;
            slot.AddToClassList("ItemSlot");
            bool isBlocked = FilterListConfig.IsBlocked((int)objectID, variation);
            if (isBlocked) slot.AddToClassList("BlockedSlot");
            slot.userData = entry;

            var icon = new VisualElement();
            icon.AddToClassList("SlotIcon");
            LootFilterUIHelper.SetItemIcon(icon, objectID, variation);
            slot.Add(icon);

            if (!isBlocked)
            {
                var objectInfo = PugDatabase.GetObjectInfo(objectID, variation);
                if (objectInfo != null)
                {
                    var rarityBorder = new VisualElement();
                    rarityBorder.AddToClassList("RarityBorder");
                    LootFilterUIHelper.ApplyRarityBorder(rarityBorder, objectInfo.rarity);
                    slot.Add(rarityBorder);
                }
            }

            var blockedIndicator = new VisualElement();
            blockedIndicator.AddToClassList("BlockedIndicator");
            if (isBlocked)
            {
                blockedIndicator.AddToClassList("Active");
                var lockIcon = new VisualElement();
                lockIcon.AddToClassList("BlockedIndicatorIcon");
                blockedIndicator.Add(lockIcon);
            }
            slot.Add(blockedIndicator);

            var highlight = new VisualElement();
            highlight.AddToClassList("SlotHighlight");
            slot.Add(highlight);

            slot.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    if (evt.altKey && FilterListConfig.SpawnOnAltClick)
                    {
                        SpawnItem(objectID, variation);
                    }
                    else
                    {
                        ToggleBlock((int)objectID, variation);
                    }
                    evt.StopPropagation();
                }
            });

            slot.tooltip = LootFilterTextHelper.GetLocalizedItemName(objectID);

            bool isBlockedLocal = isBlocked;
            string itemName = LootFilterTextHelper.GetLocalizedItemName(objectID);
            slot.RegisterCallback<MouseEnterEvent>(evt =>
            {
                UpdateTooltip(isBlockedLocal, itemName, slot);
            });
            slot.RegisterCallback<MouseLeaveEvent>(evt =>
            {
                _tooltipContainer.RemoveFromClassList("TooltipVisible");
            });

            return slot;
        }

        private void UpdateSubCategoriesForSearch()
        {
            if (_searchResults == null || _searchResults.Count == 0)
            {
                ShowCategories(new List<ObjectIDCategoryDataBlock> { null });
                SelectActiveCategoryButton();
                return;
            }

            var categorySet = new HashSet<ObjectIDCategoryDataBlock>();
            foreach (var entry in _searchResults)
            {
                foreach (var cat in _allCategories)
                {
                    if (cat == null) continue;
                    if (LootFilterCategories.ObjectHasCategory(entry.ObjectID, cat))
                        categorySet.Add(cat);
                }
            }

            var list = new List<ObjectIDCategoryDataBlock> { null };
            list.AddRange(categorySet.OrderBy(c => c.category));
            ShowCategories(list);
            SelectActiveCategoryButton();
        }

        private void UpdateSubCategoriesForBlocked()
        {
            var blockedObjectIDs = new HashSet<ObjectID>();
            foreach (int key in FilterListConfig.BlockedIDs)
            {
                FilterListConfig.DecodeKey(key, out int objID, out _);
                blockedObjectIDs.Add((ObjectID)objID);
            }

            if (blockedObjectIDs.Count == 0)
            {
                ShowCategories(new List<ObjectIDCategoryDataBlock> { null });
                SelectActiveCategoryButton();
                return;
            }

            var categorySet = new HashSet<ObjectIDCategoryDataBlock>();
            foreach (var id in blockedObjectIDs)
            {
                foreach (var cat in _allCategories)
                {
                    if (cat == null) continue;
                    if (LootFilterCategories.ObjectHasCategory(id, cat))
                        categorySet.Add(cat);
                }
            }

            var list = new List<ObjectIDCategoryDataBlock> { null };
            list.AddRange(categorySet.OrderBy(c => c.category));
            ShowCategories(list);
            SelectActiveCategoryButton();
        }

        private void RefreshSearchGrid()
        {
            _tooltipContainer.RemoveFromClassList("TooltipVisible");
            if (_searchGrid == null) return;
            _searchGrid.Clear();

            var filteredResults = _searchResults;
            if (_currentCategory != null)
            {
                filteredResults = _searchResults
                    .Where(entry => LootFilterCategories.ObjectHasCategory(entry.ObjectID, _currentCategory))
                    .ToList();
            }

            if (_searchCounter != null)
            {
                string format = API.Localization.GetLocalizedTerm("LootFilter/ShowingItems") ?? "Showing {0} items";
                _searchCounter.text = string.Format(format, filteredResults.Count);
            }

            int totalPages = Mathf.CeilToInt((float)filteredResults.Count / SearchItemsPerPage);
            _searchPage = Mathf.Clamp(_searchPage, 0, Mathf.Max(0, totalPages - 1));

            int startIndex = _searchPage * SearchItemsPerPage;
            int endIndex = Mathf.Min(startIndex + SearchItemsPerPage, filteredResults.Count);

            if (_searchPageLabel != null)
                _searchPageLabel.text = $"{_searchPage + 1}/{Mathf.Max(1, totalPages)}";

            _btnSearchPrevPage.SetEnabled(_searchPage > 0);
            _btnSearchNextPage.SetEnabled(_searchPage < totalPages - 1);

            for (int i = startIndex; i < endIndex; i++)
                _searchGrid.Add(CreateExploreSlot(filteredResults[i]));
        }

        private void RefreshBlockedGrid()
        {
            _tooltipContainer.RemoveFromClassList("TooltipVisible");
            if (_blockedGrid == null) return;
            _blockedGrid.Clear();

            _filteredBlockedIDs = FilterListConfig.BlockedIDs
                .Where(key =>
                {
                    FilterListConfig.DecodeKey(key, out int objID, out _);
                    return PassesBlockedFilter((ObjectID)objID);
                })
                .ToList();

            int totalItems = _filteredBlockedIDs.Count;
            int totalPages = Mathf.CeilToInt((float)totalItems / ItemsPerPage);
            _blockedPage = Mathf.Clamp(_blockedPage, 0, Mathf.Max(0, totalPages - 1));

            int startIndex = _blockedPage * ItemsPerPage;
            int endIndex = Mathf.Min(startIndex + ItemsPerPage, totalItems);

            if (_blockedCounter != null)
            {
                string format = API.Localization.GetLocalizedTerm("LootFilter/ShowingBlocked") ?? "Showing {0} blocked items";
                _blockedCounter.text = string.Format(format, totalItems);
            }

            if (_blockedPageLabel != null)
                _blockedPageLabel.text = $"{_blockedPage + 1}/{Mathf.Max(1, totalPages)}";

            _btnBlockedPrevPage.SetEnabled(_blockedPage > 0);
            _btnBlockedNextPage.SetEnabled(_blockedPage < totalPages - 1);

            for (int i = startIndex; i < endIndex; i++)
                _blockedGrid.Add(CreateBlockedSlot(_filteredBlockedIDs[i]));
        }

        private bool PassesBlockedFilter(ObjectID id)
        {
            if (_currentCategory != null && !LootFilterCategories.ObjectHasCategory(id, _currentCategory))
                return false;
            return true;
        }

        private VisualElement CreateBlockedSlot(int key)
        {
            FilterListConfig.DecodeKey(key, out int objIdInt, out int variation);
            ObjectID objectID = (ObjectID)objIdInt;

            var slot = new Button();
            slot.focusable = false;
            slot.AddToClassList("ItemSlot");
            slot.AddToClassList("BlockedSlot");
            slot.userData = key;

            var icon = new VisualElement();
            icon.AddToClassList("SlotIcon");
            LootFilterUIHelper.SetItemIcon(icon, objectID, variation);
            slot.Add(icon);

            var blockedIndicator = new VisualElement();
            blockedIndicator.AddToClassList("BlockedIndicator");
            blockedIndicator.AddToClassList("Active");
            var lockIcon = new VisualElement();
            lockIcon.AddToClassList("BlockedIndicatorIcon");
            blockedIndicator.Add(lockIcon);
            slot.Add(blockedIndicator);

            var highlight = new VisualElement();
            highlight.AddToClassList("SlotHighlight");
            slot.Add(highlight);

            slot.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    if (evt.altKey && FilterListConfig.SpawnOnAltClick)
                    {
                        SpawnItem(objectID, variation);
                    }
                    else
                    {
                        FilterListConfig.RemoveBlockedID(objIdInt, variation);
                        LootFilterSounds.PlayUnblock(transform.position);
                    }
                    evt.StopPropagation();
                }
            });

            slot.tooltip = LootFilterTextHelper.GetLocalizedItemName(objectID);

            bool isBlockedLocal = true;
            string itemName = LootFilterTextHelper.GetLocalizedItemName(objectID);
            slot.RegisterCallback<MouseEnterEvent>(evt =>
            {
                UpdateTooltip(isBlockedLocal, itemName, slot);
            });
            slot.RegisterCallback<MouseLeaveEvent>(evt =>
            {
                _tooltipContainer.RemoveFromClassList("TooltipVisible");
            });

            return slot;
        }

        private void UpdateTooltip(bool isBlocked, string itemName, VisualElement slot)
        {
            _tooltipLockIcon.ClearClassList();
            _tooltipLockIcon.AddToClassList("TooltipLockIcon");
            _tooltipLockIcon.AddToClassList(isBlocked ? "Red" : "Green");

            _tooltipLabel.text = itemName;

            _tooltipContainer.AddToClassList("TooltipVisible");
            _root.MarkDirtyRepaint();

            _tooltipContainer.schedule.Execute(() =>
            {
                float tooltipWidth = _tooltipContainer.resolvedStyle.width;
                float tooltipHeight = _tooltipContainer.resolvedStyle.height;
                if (tooltipWidth <= 0) tooltipWidth = 200f;
                if (tooltipHeight <= 0) tooltipHeight = 30f;

                Rect slotBounds = slot.worldBound;
                var panel = _root.panel;

                float desiredX = slotBounds.center.x - tooltipWidth / 2f;
                float desiredY = slotBounds.yMin - tooltipHeight - 6f;

                float panelWidth = panel.visualTree.layout.width;
                if (desiredX < 5f) desiredX = 5f;
                if (desiredX + tooltipWidth > panelWidth - 5f)
                    desiredX = panelWidth - tooltipWidth - 5f;
                if (desiredY < 5f)
                    desiredY = slotBounds.yMax + 6f;

                _tooltipContainer.style.left = desiredX;
                _tooltipContainer.style.top = desiredY;
            }).StartingIn(0);
        }

        private void ToggleBlock(int objectID, int variation)
        {
            _tooltipContainer.RemoveFromClassList("TooltipVisible");
            if (FilterListConfig.IsBlocked(objectID, variation))
            {
                FilterListConfig.RemoveBlockedID(objectID, variation);
                LootFilterSounds.PlayUnblock(transform.position);
            }
            else
            {
                FilterListConfig.AddBlockedID(objectID, variation);
                LootFilterSounds.PlayBlock(transform.position);
            }
        }

        private void SpawnItem(ObjectID objectID, int variation)
        {
            PlayerController player = Manager.main.player;
            if (player == null || player.playerCommandSystem == null || objectID == ObjectID.None) return;

            ObjectInfo info = PugDatabase.GetObjectInfo(objectID, variation);
            int amount = (info != null && info.isStackable) ? 9999 : 1;

            player.playerCommandSystem.CreateAndDropEntity(
                objectID,
                player.WorldPosition,
                amount,
                player.entity,
                variation
            );

            AudioManager.Sfx(SfxID.twitch, transform.position, 0.1f, 0.55f, 0.1f, true,
                AudioManager.MixerGroupEnum.EFFECTS, false, true, false, 16f, 10f, true, true,
                                                    false, false, 0f, false, 0, 1f, 0f, 1f, 0f);

            string itemName = LootFilterTextHelper.GetLocalizedItemName(objectID);
            Sprite itemSprite = LootFilterUIHelper.GetItemSprite(objectID, variation);
            Notification?.ShowSpawn(itemName, amount, itemSprite);
        }

        private void BuildObjectListIfNeeded()
        {
            if (_objectListBuilt) return;
            _allObjectEntries = LootFilterUIHelper.BuildCreativeObjectList();
            _objectListBuilt = true;
        }
    }
}