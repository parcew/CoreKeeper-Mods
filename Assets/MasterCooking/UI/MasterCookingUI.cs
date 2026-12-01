using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.UIElements;
using Pug.Sprite;
using PugMod;
using Inventory;
using MasterCooking.Config;
using MasterCooking.Definitions;
using MasterCooking.Helpers;
using MasterCooking.Utilities;

namespace MasterCooking.UI
{
    [DefaultExecutionOrder(500)]
    public class MasterCookingUI : MonoBehaviour
    {
        private ScrollView _subCategoryScroll;
        private VisualElement _ingredientsRow;
        private VisualElement _ingredientsTitleRow;
        private VisualElement _recipesTitleRow;
        private ScrollView _recipesGrid;
        private Label _recipesTitleLabel;

        private Button _btnHealth;
        private Button _btnMagic;
        private Button _btnDefense;
        private Button _btnOffense;
        private Button _btnUtility;
        private Button _btnFavorites;
        private Button _btnSettings;

        private List<Button> _allTabButtons;
        private Dictionary<CookCategory, Button> _buttonByCategory;

        private CookCategory _currentCategory = CookCategory.Health;
        private bool _showingFavorites;
        private Button _activeSubCategoryButton;
        private Button _activeIngredientSlot;

        public SpriteObject pointerSR;

        private static VisualElement sharedCursorEl;
        private static int cursorRefCount;

        private VisualElement cursorEl;
        private UIDocument _uiDoc;

        private int _lastScreenWidth;
        private int _lastScreenHeight;

        public static bool IsMouseOverUI { get; private set; }
        public static bool IsUIOpen { get; private set; }

        private VisualElement _tooltipElement;
        private VisualElement _tooltipIcon;
        private Label _tooltipName;
        private Label _tooltipCategory;
        private Label _tooltipDuration;
        private Label _tooltipStatLine;
        private CookSubCategory _currentSubCategory;

        private VisualElement _recipeTooltipElement;
        private Label _recipeTooltipName;
        private VisualElement _recipeTooltipIcon;
        private VisualElement _ingredient1Icon;
        private Label _ingredient1Name;
        private Label _ingredient1Value;
        private VisualElement _ingredient2Icon;
        private Label _ingredient2Name;
        private Label _ingredient2Value;
        private Dictionary<ObjectID, IngredientEntry> _currentIngredientDict;
        private bool _successSoundPlayedThisFrame;

        private VisualElement _filterDiscoveredBtn;
        private VisualElement _filterIngredientsBtn;

        private VisualElement _feedbackImage;
        private Sprite _potSuccessSprite;
        private Sprite _potFailSprite;

        private CookSubCategory? _activeFavoriteSubCategory;

        private VisualElement _settingsContainer;
        private Toggle _toggleInstantCooking;
        private Toggle _toggleHideRarity;
        private Toggle _toggleMaxCookingQuality;
        private Toggle _toggleInstantFood;
        private Toggle _toggleCookingExpMultiplier;
        private Toggle _toggleUnlockAllRecipes;
        private Label _labelInstantCooking;
        private Label _labelHideRarity;
        private Label _labelMaxCookingQuality;
        private Label _labelInstantFood;
        private Label _labelCookingExpMultiplier;
        private Label _labelUnlockAll;

        void Awake()
        {
            _uiDoc = GetComponent<UIDocument>();
            FilterOptions.Initialize();
            FavoritesManager.Initialize();
            ModConfig.Initialize();
            LoadFeedbackSprites();
        }

        void OnEnable()
        {
            IsUIOpen = true;
            CookingRecipeGenerator.ForceInitialize();

            var root = _uiDoc.rootVisualElement;
            if (root == null) return;

            _subCategoryScroll = root.Q<ScrollView>("SubCategoryScroll");
            _ingredientsRow = root.Q<VisualElement>("IngredientsRow");
            _ingredientsTitleRow = root.Q<VisualElement>("TitleFilterRow");
            _recipesTitleRow = root.Q<VisualElement>("RecipesTitleRow");
            _recipesGrid = root.Q<ScrollView>("RecipesGrid");
            _recipesTitleLabel = root.Q<Label>("RecipesTitleLabel");

            _ingredientsTitleRow.Q<Label>("IngredientsTitleLabel").text = API.Localization.GetLocalizedTerm("MasterCooking/Ingredients");
            _recipesTitleLabel.text = API.Localization.GetLocalizedTerm("MasterCooking/Recipes");

            _tooltipElement = root.Q<VisualElement>("IngredientTooltip");
            _tooltipElement.pickingMode = PickingMode.Ignore;
            _tooltipIcon = _tooltipElement.Q<VisualElement>("TooltipIcon");
            _tooltipName = _tooltipElement.Q<Label>("TooltipName");
            _tooltipCategory = _tooltipElement.Q<Label>("TooltipCategory");
            _tooltipStatLine = _tooltipElement.Q<Label>("TooltipStatValue");
            _tooltipDuration = _tooltipElement.Q<Label>("TooltipDuration");

            _btnHealth = root.Q<Button>("BtnHealth");
            _btnMagic = root.Q<Button>("BtnMagic");
            _btnDefense = root.Q<Button>("BtnDefense");
            _btnOffense = root.Q<Button>("BtnOffense");
            _btnUtility = root.Q<Button>("BtnUtility");
            _btnFavorites = root.Q<Button>("BtnFavorites");
            _btnSettings = root.Q<Button>("BtnSettings");

            _recipeTooltipElement = root.Q<VisualElement>("RecipeTooltip");
            _recipeTooltipName = _recipeTooltipElement.Q<Label>("RecipeTooltipName");
            _recipeTooltipIcon = _recipeTooltipElement.Q<VisualElement>("RecipeTooltipIcon");
            _ingredient1Icon = _recipeTooltipElement.Q<VisualElement>("Ingredient1Icon");
            _ingredient1Name = _recipeTooltipElement.Q<Label>("Ingredient1Name");
            _ingredient1Value = _recipeTooltipElement.Q<Label>("Ingredient1Value");
            _ingredient2Icon = _recipeTooltipElement.Q<VisualElement>("Ingredient2Icon");
            _ingredient2Name = _recipeTooltipElement.Q<Label>("Ingredient2Name");
            _ingredient2Value = _recipeTooltipElement.Q<Label>("Ingredient2Value");

            _filterDiscoveredBtn = root.Q<VisualElement>("FilterDiscoveredBtn");
            _filterIngredientsBtn = root.Q<VisualElement>("FilterIngredientsBtn");

            _settingsContainer = root.Q<VisualElement>("SettingsContainer");

            _btnHealth.focusable = false;
            _btnMagic.focusable = false;
            _btnDefense.focusable = false;
            _btnOffense.focusable = false;
            _btnUtility.focusable = false;
            _btnFavorites.focusable = false;
            _btnSettings.focusable = false;
            _filterDiscoveredBtn.focusable = false;
            _filterIngredientsBtn.focusable = false;

            _filterDiscoveredBtn.EnableInClassList("FilterActive", FilterOptions.OnlyUndiscovered);
            _filterIngredientsBtn.EnableInClassList("FilterActive", FilterOptions.OnlyCraftable);

            _filterDiscoveredBtn.RegisterCallback<ClickEvent>(evt => {
                Sounds.PlayFilterToggle(transform.position);
                FilterOptions.OnlyUndiscovered = !FilterOptions.OnlyUndiscovered;
                _filterDiscoveredBtn.EnableInClassList("FilterActive", FilterOptions.OnlyUndiscovered);
                RefreshRecipes();
            });

            _filterIngredientsBtn.RegisterCallback<ClickEvent>(evt => {
                Sounds.PlayFilterToggle(transform.position);
                FilterOptions.OnlyCraftable = !FilterOptions.OnlyCraftable;
                _filterIngredientsBtn.EnableInClassList("FilterActive", FilterOptions.OnlyCraftable);
                RefreshRecipes();
            });

            FavoritesManager.OnFavoritesChanged += HandleFavoritesChanged;

            _allTabButtons = new List<Button>
            {
                _btnHealth,
                _btnMagic,
                _btnDefense,
                _btnOffense,
                _btnUtility,
                _btnFavorites,
                _btnSettings
            };

            _buttonByCategory = new Dictionary<CookCategory, Button>
            {
                { CookCategory.Health, _btnHealth },
                { CookCategory.Magic, _btnMagic },
                { CookCategory.Defense, _btnDefense },
                { CookCategory.Offense, _btnOffense },
                { CookCategory.Utility, _btnUtility }
            };

            _btnHealth.clicked += () => SelectCategoryTab(_btnHealth, CookCategory.Health);
            _btnMagic.clicked += () => SelectCategoryTab(_btnMagic, CookCategory.Magic);
            _btnDefense.clicked += () => SelectCategoryTab(_btnDefense, CookCategory.Defense);
            _btnOffense.clicked += () => SelectCategoryTab(_btnOffense, CookCategory.Offense);
            _btnUtility.clicked += () => SelectCategoryTab(_btnUtility, CookCategory.Utility);

            _btnFavorites.clicked += () => {
                _showingFavorites = true;
                _activeFavoriteSubCategory = null;
                SetActiveTab(_btnFavorites);
                ShowFavorites();
            };

            _btnSettings.clicked += () => {
                SetActiveTab(_btnSettings);
                ShowSettings();
            };

            var buttonToSelect = _buttonByCategory.TryGetValue(_currentCategory, out var btn) ? btn : _btnHealth;
            SelectCategoryTab(buttonToSelect, _currentCategory, false);

            _toggleInstantCooking = root.Q<Toggle>("ToggleInstantCooking");
            _toggleHideRarity = root.Q<Toggle>("ToggleHideRarity");
            _toggleMaxCookingQuality = root.Q<Toggle>("ToggleMaxCookingQuality");
            _toggleInstantFood = root.Q<Toggle>("ToggleInstantFood");
            _toggleCookingExpMultiplier = root.Q<Toggle>("ToggleCookingExpMultiplier");
            _toggleUnlockAllRecipes = root.Q<Toggle>("ToggleUnlockAllRecipes");
            _labelInstantCooking = root.Q<Label>("LabelInstantCooking");
            _labelHideRarity = root.Q<Label>("LabelHideRarity");
            _labelMaxCookingQuality = root.Q<Label>("LabelMaxCookingQuality");
            _labelInstantFood = root.Q<Label>("LabelInstantFood");
            _labelCookingExpMultiplier = root.Q<Label>("LabelCookingExpMultiplier");
            _labelUnlockAll = root.Q<Label>("LabelUnlockAll");
            _labelInstantCooking.text = API.Localization.GetLocalizedTerm("MasterCooking/InstantCooking");
            _labelHideRarity.text = API.Localization.GetLocalizedTerm("MasterCooking/HideRarityBorders");
            _labelMaxCookingQuality.text = API.Localization.GetLocalizedTerm("MasterCooking/MaxCookingQuality");
            _labelInstantFood.text = API.Localization.GetLocalizedTerm("MasterCooking/InstantFood");
            _labelCookingExpMultiplier.text = API.Localization.GetLocalizedTerm("MasterCooking/CookingExpMultiplier");
            _labelUnlockAll.text = API.Localization.GetLocalizedTerm("MasterCooking/UnlockAllRecipes");

            if (!MasterCookingMod.CanModifyOptions)
            {
                _toggleInstantCooking.SetEnabled(false);
                _toggleInstantCooking.SetValueWithoutNotify(false);
                ModConfig.InstantCooking = false;
            }
            else
            {
                _toggleInstantCooking.value = ModConfig.InstantCooking;
                _toggleInstantCooking.RegisterValueChangedCallback(evt => ModConfig.InstantCooking = evt.newValue);
            }

            _toggleHideRarity.value = ModConfig.HideRarityBorders;
            _toggleHideRarity.RegisterValueChangedCallback(evt => ModConfig.HideRarityBorders = evt.newValue);

            _toggleMaxCookingQuality.value = ModConfig.MaxCookingQuality;
            _toggleMaxCookingQuality.RegisterValueChangedCallback(evt => ModConfig.MaxCookingQuality = evt.newValue);

            _toggleInstantFood.value = ModConfig.InstantFood;
            _toggleInstantFood.RegisterValueChangedCallback(evt => ModConfig.InstantFood = evt.newValue);

            _toggleCookingExpMultiplier.value = ModConfig.CookingExpMultiplier;
            _toggleCookingExpMultiplier.RegisterValueChangedCallback(evt => ModConfig.CookingExpMultiplier = evt.newValue);

            _toggleUnlockAllRecipes.SetValueWithoutNotify(false);
            _toggleUnlockAllRecipes.SetEnabled(true);

            _toggleUnlockAllRecipes.RegisterValueChangedCallback(evt =>
            {
                if (!evt.newValue) return;

                ConfigHelper.UnlockAllCookedRecipes();
                UpdateRecipeCounter(_uiDoc.rootVisualElement);
            });

            root.pickingMode = PickingMode.Position;
            root.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());

            SetupCursor(root);
            ConditionsTable.GetTable();
            UpdateRecipeCounter(root);
        }

        void OnDisable()
        {
            FavoritesManager.OnFavoritesChanged -= HandleFavoritesChanged;
            IsUIOpen = false;
            IsMouseOverUI = false;
            TeardownCursor();
            FilterOptions.Save();
            FavoritesManager.Save();
            ModConfig.Save();

            if (_feedbackImage != null)
            {
                _feedbackImage.RemoveFromHierarchy();
                _feedbackImage = null;
            }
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

            FilterOptions.Update();
            FavoritesManager.Update();
            ModConfig.Update();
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

        private void ShowSettings()
        {
            Sounds.PlayNavigation(transform.position);

            _ingredientsRow.Clear();
            _ingredientsRow.style.display = DisplayStyle.None;
            _ingredientsTitleRow.style.display = DisplayStyle.None;
            _recipesTitleRow.style.display = DisplayStyle.None;

            _recipesGrid.contentContainer.Clear();
            _recipesGrid.style.display = DisplayStyle.None;

            _activeIngredientSlot = null;

            _subCategoryScroll.contentContainer.Clear();

            foreach (var sub in System.Enum.GetValues(typeof(CookSubCategory)).Cast<CookSubCategory>())
            {
                CookCategory parentCategory = CookingSubCategoryMapping.SubToCategory[sub];

                var btn = new Button();
                btn.focusable = false;
                btn.AddToClassList("SubCategoryButton");
                btn.userData = sub;

                btn.clicked += () =>
                {
                    _settingsContainer.style.display = DisplayStyle.None;
                    if (_buttonByCategory.TryGetValue(parentCategory, out Button catBtn))
                    {
                        SelectCategoryTab(catBtn, parentCategory, true);
                        ShowIngredients(sub);
                        var subBtn = _subCategoryScroll.contentContainer.Children()
                            .OfType<Button>()
                            .FirstOrDefault(b => b.userData is CookSubCategory s && s == sub);
                        if (subBtn != null) SetActiveSubCategoryButton(subBtn);
                    }
                };

                var icon = new VisualElement();
                icon.AddToClassList("SubCategoryIcon");
                icon.AddToClassList("SubIcon" + sub.ToString());
                btn.Add(icon);

                var label = new Label();
                label.AddToClassList("SubCategoryName");
                string fullName = TextFormatHelper.GetLocalizedSubCategoryName(sub);
                label.text = fullName;
                btn.tooltip = fullName;
                btn.Add(label);

                _subCategoryScroll.contentContainer.Add(btn);
            }

            _settingsContainer.style.display = DisplayStyle.Flex;
        }

        private void LoadFeedbackSprites()
        {
            if (MasterCookingMod.AssetBundle != null)
            {
                string successPath = $"Assets/{MasterCookingMod.InternalName}/Art/cookingPot.png";
                string failPath = $"Assets/{MasterCookingMod.InternalName}/Art/cookingPotFalse.png";
                _potSuccessSprite = MasterCookingMod.AssetBundle.LoadAsset<Sprite>(successPath);
                _potFailSprite = MasterCookingMod.AssetBundle.LoadAsset<Sprite>(failPath);
            }
        }

        private void ShowFeedback(bool success, int amount = 0)
        {
            if (_feedbackImage != null)
                _feedbackImage.RemoveFromHierarchy();

            _feedbackImage = new VisualElement();
            _feedbackImage.AddToClassList("FeedbackImage");
            _feedbackImage.pickingMode = PickingMode.Ignore;

            Sprite sprite = success ? _potSuccessSprite : _potFailSprite;
            if (sprite != null)
                _feedbackImage.style.backgroundImage = new StyleBackground(sprite);

            _feedbackImage.style.position = Position.Absolute;
            _feedbackImage.style.left = Input.mousePosition.x - 40;
            _feedbackImage.style.top = Screen.height - Input.mousePosition.y - 40;

            if (amount > 0)
            {
                Label amountLabel = new Label($"+{amount}");
                amountLabel.AddToClassList("FeedbackAmount");
                amountLabel.AddToClassList("FontNumbers");
                amountLabel.pickingMode = PickingMode.Ignore;
                _feedbackImage.Add(amountLabel);
            }

            var root = _uiDoc.rootVisualElement;
            root.Add(_feedbackImage);

            _feedbackImage.schedule.Execute(() =>
            {
                _feedbackImage.AddToClassList("Visible");
            }).StartingIn(0);

            _feedbackImage.schedule.Execute(() =>
            {
                _feedbackImage.AddToClassList("Hiding");
            }).StartingIn(700);

            _feedbackImage.schedule.Execute(() =>
            {
                _feedbackImage.RemoveFromHierarchy();
                _feedbackImage = null;
            }).StartingIn(1000);
        }

        private void HandleFavoritesChanged()
        {
            if (_showingFavorites)
                ShowFavorites(false);
            else
                RefreshRecipes();
        }

        private void RefreshRecipes()
        {
            if (_showingFavorites)
            {
                HandleFavoritesChanged();
                return;
            }

            if (_activeIngredientSlot != null && _currentIngredientDict != null)
            {
                var ingredientId = ((IngredientEntry)_activeIngredientSlot.userData).ingredientId;
                ShowRecipes(ingredientId);
            }
        }

        private List<CookSubCategory> GetSubCategoriesForRecipe(DiscoveredObjectData recipe)
        {
            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);

            var matches = new List<CookSubCategory>();
            foreach (var kvp in CookingSubCategoryMapping.IngredientsBySubCategory)
            {
                if (kvp.Value.Any(e => e.ingredientId == primary || e.ingredientId == secondary))
                    matches.Add(kvp.Key);
            }
            return matches;
        }

        private void ShowFavoriteRecipes(List<DiscoveredObjectData> recipes, bool playSound = true)
        {
            if (playSound)
                Sounds.PlayNavigation(transform.position);

            recipes = recipes.Where(r => CookingRecipeGenerator.ShouldShowInCookBook(r)).ToList();

            TooltipHelper.HideRecipeTooltip(_recipeTooltipElement);
            _recipesGrid.contentContainer.Clear();

            foreach (var recipe in recipes)
            {
                var slot = new Button();
                slot.focusable = false;
                slot.AddToClassList("RecipeSlot");
                slot.tooltip = GetIngredientName(recipe.objectID);

                var icon = new VisualElement();
                icon.AddToClassList("SlotIcon");
                SetIngredientIcon(icon, recipe.objectID, recipe.variation);
                slot.Add(icon);

                if (!CookingRecipeGenerator.CanCraftRecipe(recipe))
                {
                    icon.style.opacity = 0.3f;
                    icon.style.unityBackgroundImageTintColor = new StyleColor(new Color(0.5f, 0.5f, 0.5f, 1f));
                }
                else
                {
                    icon.style.opacity = 1.0f;
                    icon.style.unityBackgroundImageTintColor = new StyleColor(Color.white);
                }

                var recipeInfo = PugDatabase.GetObjectInfo(recipe.objectID, recipe.variation);

                if (recipeInfo != null)
                {
                    var rarityBorder = new VisualElement();
                    rarityBorder.AddToClassList("RarityBorder");
                    ConfigHelper.ApplyRarityBorder(rarityBorder, recipeInfo.rarity);
                    slot.Add(rarityBorder);
                }

                var highlight = new VisualElement();
                highlight.AddToClassList("SlotHighlight");
                slot.Add(highlight);

                var favStar = new VisualElement();
                favStar.AddToClassList("FavoriteStar");
                favStar.AddToClassList("Active");
                slot.Add(favStar);

                slot.RegisterCallback<ClickEvent>(evt =>
                {
                    if (evt.button == 0)
                    {
                        if (evt.altKey)
                        {
                            if (ConfigHelper.IsInstantFoodEnabled())
                            {
                                int amount = ConfigHelper.GiveInstantFood(recipe, transform.position);
                                ShowFeedback(true, amount);
                            }
                            evt.StopPropagation();
                            return;
                        }

                        if (!CookingRecipeGenerator.CanCraftRecipe(recipe))
                        {
                            Sounds.PlayFail(transform.position);
                            ShowFeedback(false);
                            evt.StopPropagation();
                            return;
                        }

                        int mult = 1;
                        if (evt.ctrlKey)
                            mult = 10;
                        else if (evt.shiftKey)
                            mult = -1;

                        TrySendRecipeToPots(recipe, mult);
                        evt.StopPropagation();
                    }
                });

                slot.RegisterCallback<PointerDownEvent>(evt =>
                {
                    if (evt.button == 2)
                    {
                        FavoritesManager.ToggleFavorite(recipe.objectID, recipe.variation);
                        bool isFavorite = FavoritesManager.IsFavorite(recipe.objectID, recipe.variation);
                        favStar.EnableInClassList("Active", isFavorite);
                        if (isFavorite)
                            Sounds.PlayFavorite(transform.position);
                        else
                            Sounds.PlayUnfavorite(transform.position);
                        evt.StopPropagation();
                    }
                });

                slot.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    TooltipHelper.ShowRecipeTooltip(recipe, slot, _currentIngredientDict,
                        _recipeTooltipElement, _recipeTooltipName,
                        _recipeTooltipIcon,
                        _ingredient1Icon, _ingredient1Name, _ingredient1Value,
                        _ingredient2Icon, _ingredient2Name, _ingredient2Value);
                });

                slot.RegisterCallback<PointerLeaveEvent>(evt =>
                {
                    TooltipHelper.HideRecipeTooltip(_recipeTooltipElement);
                });

                _recipesGrid.contentContainer.Add(slot);
            }

            _recipesGrid.contentContainer.MarkDirtyRepaint();
        }

        private void ShowFavorites(bool playSound = true)
        {
            _settingsContainer.style.display = DisplayStyle.None;

            if (playSound)
                Sounds.PlayNavigation(transform.position);

            _ingredientsRow.Clear();
            _ingredientsRow.style.display = DisplayStyle.None;
            _ingredientsTitleRow.style.display = DisplayStyle.None;
            _recipesGrid.style.display = DisplayStyle.Flex;
            _recipesTitleRow.style.display = DisplayStyle.Flex;
            _ingredientsTitleRow.AddToClassList("NoBottomBorder");

            TooltipHelper.HideRecipeTooltip(_recipeTooltipElement);
            _recipesGrid.contentContainer.Clear();
            _activeIngredientSlot = null;

            var favorites = FavoritesManager.GetFavoriteRecipes();

            var subCategories = new HashSet<CookSubCategory>();
            foreach (var recipe in favorites)
            {
                foreach (var sub in GetSubCategoriesForRecipe(recipe))
                    subCategories.Add(sub);
            }

            _subCategoryScroll.contentContainer.Clear();

            var allButton = new Button();
            allButton.focusable = false;
            allButton.AddToClassList("SubCategoryButton");
            allButton.userData = null;
            allButton.tooltip = "All Favorites";

            allButton.clicked += () => {
                SetActiveSubCategoryButton(allButton);
                _activeFavoriteSubCategory = null;
                ShowFavoriteRecipes(favorites);
            };

            var allIcon = new VisualElement();
            allIcon.AddToClassList("SubCategoryIcon");
            allIcon.AddToClassList("SubIconFavorites");
            allButton.Add(allIcon);

            var allLabel = new Label();
            allLabel.AddToClassList("SubCategoryName");
            allLabel.text = "All Favorites";
            allButton.Add(allLabel);

            _subCategoryScroll.contentContainer.Add(allButton);

            foreach (var sub in subCategories)
            {
                var btn = new Button();
                btn.focusable = false;
                btn.AddToClassList("SubCategoryButton");
                btn.userData = sub;

                btn.clicked += () => {
                    SetActiveSubCategoryButton(btn);
                    _activeFavoriteSubCategory = sub;
                    var filtered = favorites.Where(r => GetSubCategoriesForRecipe(r).Contains(sub)).ToList();
                    ShowFavoriteRecipes(filtered);
                };

                var icon = new VisualElement();
                icon.AddToClassList("SubCategoryIcon");
                icon.AddToClassList("SubIcon" + sub.ToString());
                btn.Add(icon);

                var label = new Label();
                label.AddToClassList("SubCategoryName");
                string fullName = TextFormatHelper.GetLocalizedSubCategoryName(sub);
                label.text = fullName;
                btn.tooltip = fullName;
                btn.Add(label);

                _subCategoryScroll.contentContainer.Add(btn);
            }

            if (_subCategoryScroll.contentContainer.childCount > 0)
            {
                Button buttonToActivate = null;

                if (_activeFavoriteSubCategory.HasValue)
                {
                    buttonToActivate = _subCategoryScroll.contentContainer.Children()
                        .OfType<Button>()
                        .FirstOrDefault(b => b.userData is CookSubCategory sc && sc == _activeFavoriteSubCategory.Value);
                }

                buttonToActivate ??= _subCategoryScroll.contentContainer.Children().First() as Button;

                SetActiveSubCategoryButton(buttonToActivate);

                var recipesToShow = buttonToActivate.userData is CookSubCategory activeSub
                    ? favorites.Where(r => GetSubCategoriesForRecipe(r).Contains(activeSub)).ToList()
                    : favorites;

                ShowFavoriteRecipes(recipesToShow, playSound);
            }
        }

        private void SelectCategoryTab(Button button, CookCategory category, bool playSound = true)
        {
            _settingsContainer.style.display = DisplayStyle.None;
            _showingFavorites = false;
            _currentCategory = category;
            _activeSubCategoryButton = null;
            _activeIngredientSlot = null;

            _ingredientsRow.style.display = DisplayStyle.Flex;
            _ingredientsTitleRow.style.display = DisplayStyle.Flex;
            _recipesTitleRow.style.display = DisplayStyle.Flex;
            _recipesGrid.style.display = DisplayStyle.Flex;
            _ingredientsTitleRow.RemoveFromClassList("NoBottomBorder");

            _ingredientsRow.Clear();
            if (_recipesGrid != null)
                _recipesGrid.contentContainer.Clear();

            SetActiveTab(button);
            ShowSubCategories(category);
            if (playSound)
                Sounds.PlayNavigation(transform.position);
        }

        private void SetActiveTab(Button activeButton)
        {
            foreach (var btn in _allTabButtons)
            {
                btn.EnableInClassList("TabActive", btn == activeButton);
            }
        }

        private void ShowSubCategories(CookCategory category)
        {
            _subCategoryScroll.contentContainer.Clear();

            foreach (var sub in System.Enum.GetValues(typeof(CookSubCategory)).Cast<CookSubCategory>())
            {
                if (CookingSubCategoryMapping.SubToCategory[sub] != category) continue;

                var btn = new Button();
                btn.focusable = false;
                btn.AddToClassList("SubCategoryButton");
                btn.userData = sub;
                btn.clicked += () => {
                    ShowIngredients(sub);
                    SetActiveSubCategoryButton(btn);
                };

                var icon = new VisualElement();
                icon.AddToClassList("SubCategoryIcon");
                icon.AddToClassList("SubIcon" + sub.ToString());
                btn.Add(icon);

                var label = new Label();
                label.AddToClassList("SubCategoryName");

                string fullName = TextFormatHelper.GetLocalizedSubCategoryName(sub);
                label.text = fullName;
                btn.tooltip = fullName;

                btn.Add(label);

                _subCategoryScroll.contentContainer.Add(btn);
            }

            if (_subCategoryScroll.contentContainer.childCount > 0)
            {
                var firstButton = _subCategoryScroll.contentContainer.Children().First() as Button;
                if (firstButton != null)
                {
                    var firstSub = (CookSubCategory)firstButton.userData;
                    ShowIngredients(firstSub, false);
                    SetActiveSubCategoryButton(firstButton);
                }
            }
        }

        private void SetActiveSubCategoryButton(Button activeButton)
        {
            if (_activeSubCategoryButton != null)
                _activeSubCategoryButton.RemoveFromClassList("SubCategoryActive");

            _activeSubCategoryButton = activeButton;
            activeButton.AddToClassList("SubCategoryActive");
        }

        private void ShowIngredients(CookSubCategory sub, bool playSound = true)
        {
            _currentSubCategory = sub;
            _ingredientsRow.Clear();
            if (_recipesGrid != null)
                _recipesGrid.contentContainer.Clear();
            _activeIngredientSlot = null;

            if (playSound)
                Sounds.PlayNavigation(transform.position);

            if (!CookingSubCategoryMapping.IngredientsBySubCategory.TryGetValue(sub, out var entries)) return;

            _currentIngredientDict = entries.ToDictionary(e => e.ingredientId);

            foreach (var entry in entries)
            {
                var slot = new Button();
                slot.focusable = false;
                slot.userData = entry;
                slot.AddToClassList("IngredientSlot");
                slot.tooltip = $"{GetIngredientName(entry.ingredientId)}: {FormatValue(entry)}";

                var icon = new VisualElement();
                icon.AddToClassList("SlotIcon");
                SetIngredientIcon(icon, entry.ingredientId, 0);
                slot.Add(icon);

                var ingredientInfo = PugDatabase.GetObjectInfo(entry.ingredientId, 0);
                if (ingredientInfo != null)
                {
                    var rarityBorder = new VisualElement();
                    rarityBorder.AddToClassList("RarityBorder");
                    ConfigHelper.ApplyRarityBorder(rarityBorder, ingredientInfo.rarity);
                    slot.Add(rarityBorder);
                }

                var highlight = new VisualElement();
                highlight.AddToClassList("SlotHighlight");
                slot.Add(highlight);

                var activeBorder = new VisualElement();
                activeBorder.AddToClassList("ActiveBorder");
                slot.Add(activeBorder);

                slot.clicked += () =>
                {
                    SetActiveIngredientSlot(slot);
                    Sounds.PlayNavigation(transform.position);
                    ShowRecipes(entry.ingredientId);
                };

                slot.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    TooltipHelper.ShowIngredientTooltip(entry, slot, _currentSubCategory,
                        _tooltipElement, _tooltipIcon, _tooltipName, _tooltipCategory,
                        _tooltipStatLine, _tooltipDuration);
                });

                slot.RegisterCallback<PointerLeaveEvent>(evt =>
                {
                    TooltipHelper.HideIngredientTooltip(_tooltipElement);
                });

                _ingredientsRow.Add(slot);
            }

            if (entries.Count > 0)
            {
                var firstSlot = _ingredientsRow.Children().FirstOrDefault() as Button;
                if (firstSlot != null)
                {
                    SetActiveIngredientSlot(firstSlot);
                    ShowRecipes(entries[0].ingredientId, playSound);
                }
            }
        }

        private void SetActiveIngredientSlot(Button slot)
        {
            if (_activeIngredientSlot != null)
                _activeIngredientSlot.RemoveFromClassList("IngredientSlotActive");

            _activeIngredientSlot = slot;
            slot.AddToClassList("IngredientSlotActive");
        }

        private void ShowRecipes(ObjectID ingredientId, bool playSound = true)
        {
            if (_recipesGrid == null) return;
            TooltipHelper.HideRecipeTooltip(_recipeTooltipElement);
            _recipesGrid.contentContainer.Clear();

            if (_recipesGrid.verticalScroller != null)
                _recipesGrid.verticalScroller.value = 0;

            var recipes = GetRecipesByIngredient(ingredientId);

            recipes = recipes.Where(r => CookingRecipeGenerator.ShouldShowInCookBook(r)).ToList();

            if (FilterOptions.OnlyUndiscovered)
            {
                List<DiscoveredObjectData> discovered = Manager.saves.GetDiscoveredCookedFoods() ?? new List<DiscoveredObjectData>();
                recipes = recipes
                    .Where(r => !discovered.Any(d => d.objectID == r.objectID && d.variation == r.variation))
                    .ToList();
            }

            if (FilterOptions.OnlyCraftable)
                recipes = recipes.Where(r => CookingRecipeGenerator.CanCraftRecipe(r)).ToList();

            if (recipes.Count == 0)
            {
                if (playSound)
                    Sounds.PlayFilterEmpty(transform.position);
                return;
            }

            foreach (var recipe in recipes)
            {
                var slot = new Button();
                slot.focusable = false;
                slot.AddToClassList("RecipeSlot");
                slot.tooltip = GetIngredientName(recipe.objectID);

                var icon = new VisualElement();
                icon.AddToClassList("SlotIcon");
                SetIngredientIcon(icon, recipe.objectID, recipe.variation);
                slot.Add(icon);

                if (!CookingRecipeGenerator.CanCraftRecipe(recipe))
                {
                    icon.style.opacity = 0.3f;
                    icon.style.unityBackgroundImageTintColor = new StyleColor(new Color(0.5f, 0.5f, 0.5f, 1f));
                }
                else
                {
                    icon.style.opacity = 1.0f;
                    icon.style.unityBackgroundImageTintColor = new StyleColor(Color.white);
                }

                var recipeInfo = PugDatabase.GetObjectInfo(recipe.objectID, recipe.variation);
                if (recipeInfo != null)
                {
                    var rarityBorder = new VisualElement();
                    rarityBorder.AddToClassList("RarityBorder");
                    ConfigHelper.ApplyRarityBorder(rarityBorder, recipeInfo.rarity);
                    slot.Add(rarityBorder);
                }

                var highlight = new VisualElement();
                highlight.AddToClassList("SlotHighlight");
                slot.Add(highlight);

                var favStar = new VisualElement();
                favStar.AddToClassList("FavoriteStar");
                if (FavoritesManager.IsFavorite(recipe.objectID, recipe.variation))
                    favStar.AddToClassList("Active");
                slot.Add(favStar);

                slot.RegisterCallback<ClickEvent>(evt =>
                {
                    if (evt.button == 0)
                    {
                        if (evt.altKey)
                        {
                            if (ConfigHelper.IsInstantFoodEnabled())
                            {
                                int amount = ConfigHelper.GiveInstantFood(recipe, transform.position);
                                ShowFeedback(true, amount);
                            }
                            evt.StopPropagation();
                            return;
                        }

                        if (!CookingRecipeGenerator.CanCraftRecipe(recipe))
                        {
                            Sounds.PlayFail(transform.position);
                            ShowFeedback(false);
                            evt.StopPropagation();
                            return;
                        }

                        int mult = 1;
                        if (evt.ctrlKey)
                            mult = 10;
                        else if (evt.shiftKey)
                            mult = -1;

                        TrySendRecipeToPots(recipe, mult);
                        evt.StopPropagation();
                    }
                });

                slot.RegisterCallback<PointerDownEvent>(evt =>
                {
                    if (evt.button == 2)
                    {
                        FavoritesManager.ToggleFavorite(recipe.objectID, recipe.variation);
                        bool isFavorite = FavoritesManager.IsFavorite(recipe.objectID, recipe.variation);
                        favStar.EnableInClassList("Active", isFavorite);
                        if (isFavorite)
                            Sounds.PlayFavorite(transform.position);
                        else
                            Sounds.PlayUnfavorite(transform.position);
                        evt.StopPropagation();
                    }
                });

                slot.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    TooltipHelper.ShowRecipeTooltip(recipe, slot, _currentIngredientDict,
                        _recipeTooltipElement, _recipeTooltipName,
                        _recipeTooltipIcon,
                        _ingredient1Icon, _ingredient1Name, _ingredient1Value,
                        _ingredient2Icon, _ingredient2Name, _ingredient2Value);
                });

                slot.RegisterCallback<PointerLeaveEvent>(evt =>
                {
                    TooltipHelper.HideRecipeTooltip(_recipeTooltipElement);
                });

                _recipesGrid.contentContainer.Add(slot);
            }

            _recipesGrid.contentContainer.MarkDirtyRepaint();
        }

        private List<DiscoveredObjectData> GetRecipesByIngredient(ObjectID ingredientId)
        {
            return CookingRecipeGenerator.AllRecipes
                .Where(recipe =>
                {
                    var primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
                    var secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);
                    return primary == ingredientId || secondary == ingredientId;
                })
                .ToList();
        }

        private void SetIngredientIcon(VisualElement iconElement, ObjectID id, int variation = 0)
        {
            Sprite coloredSprite = CookedFoodIconRenderer.GetIcon(id, variation);
            if (coloredSprite != null)
            {
                iconElement.style.width = 34;
                iconElement.style.height = 34;
                iconElement.style.backgroundImage = new StyleBackground(coloredSprite);
                return;
            }

            ObjectData objectData = new ObjectData { objectID = id, variation = variation, amount = 1 };
            Sprite icon = Manager.ui.itemOverridesTable.GetIconOverride(objectData, false);
            if (icon == null)
            {
                var info = PugDatabase.GetObjectInfo(id, variation);
                icon = info?.icon;
            }
            if (icon == null)
            {
                var infoBase = PugDatabase.GetObjectInfo(id, 0);
                icon = infoBase?.icon;
            }

            iconElement.style.width = 34;
            iconElement.style.height = 34;
            iconElement.style.backgroundImage = icon != null ? new StyleBackground(icon) : null;
        }

        private string GetIngredientName(ObjectID id)
        {
            string key = $"Items/{id}";
            string localized = API.Localization.GetLocalizedTerm(key);
            if (!string.IsNullOrEmpty(localized) && localized != key)
                return localized;

            if (API.Authoring.ObjectProperties.TryGetPropertyString(id, "name", out string name))
                return name;

            return id.ToString();
        }

        private string FormatValue(IngredientEntry entry)
        {
            if (!string.IsNullOrEmpty(entry.text))
                return entry.text;
            if (entry.percent > 0f)
                return entry.percent + "%";
            if (entry.value > 0f)
                return entry.value.ToString("F1");
            return "";
        }

        private void UpdateRecipeCounter(VisualElement root)
        {
            var counterLabel = root.Q<Label>("RecipeCounterLabel");
            if (counterLabel == null) return;

            int totalRecipes = CookingRecipeGenerator.AllRecipes.Count;
            int discoveredCount = CookingRecipeGenerator.GetFilteredDiscoveredCount();

            counterLabel.text = $"{discoveredCount}/{totalRecipes}";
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
                if (MasterCookingMod.CursorSprite != null)
                {
                    cursorEl.style.backgroundImage = new StyleBackground(MasterCookingMod.CursorSprite);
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

        private void TrySendRecipeToPots(DiscoveredObjectData recipe, int multiplier)
        {
            PlayerController player = Manager.main.player;
            if (player == null) return;

            _successSoundPlayedThisFrame = false;

            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);
            bool sameIngredient = primary == secondary;

            Vector3 playerPos = player.transform.position;
            CookingPot[] pots = Object.FindObjectsByType<CookingPot>(FindObjectsSortMode.None);

            List<CraftingHandler> potHandlers = new List<CraftingHandler>();
            List<Vector3> potPositions = new List<Vector3>();
            List<float> potDistances = new List<float>();

            foreach (CookingPot pot in pots)
            {
                float dist = Vector3.Distance(pot.transform.position, playerPos);
                if (dist <= 6f)
                {
                    CraftingBuilding building = pot.GetComponent<CraftingBuilding>();
                    if (building != null && EntityUtility.HasComponentData<CraftingCD>(building.entity, building.world))
                    {
                        CraftingCD craftingCD = EntityUtility.GetComponentData<CraftingCD>(building.entity, building.world);
                        if (craftingCD.craftingType == CraftingType.Cooking)
                        {
                            CraftingHandler handler = new CraftingHandler(building, building.world, false);
                            potHandlers.Add(handler);
                            potPositions.Add(pot.transform.position);
                            potDistances.Add(dist);
                        }
                    }
                }
            }

            if (potHandlers.Count == 0)
            {
                Sounds.PlayFail(playerPos);
                ShowFeedback(false);
                return;
            }

            for (int i = 0; i < potHandlers.Count - 1; i++)
                for (int j = i + 1; j < potHandlers.Count; j++)
                    if (potDistances[i] > potDistances[j])
                    {
                        (potHandlers[i], potHandlers[j]) = (potHandlers[j], potHandlers[i]);
                        (potPositions[i], potPositions[j]) = (potPositions[j], potPositions[i]);
                        (potDistances[i], potDistances[j]) = (potDistances[j], potDistances[i]);
                    }

            List<InventoryHandler> sourceInventories = new List<InventoryHandler> { player.playerInventoryHandler };
            HashSet<Entity> addedChestEntities = new HashSet<Entity>();

            EntityQuery physicsWorldQuery = player.querySystem.EntityManager.CreateEntityQuery(typeof(PhysicsWorldSingleton));
            CollisionWorld collisionWorld = physicsWorldQuery.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;
            physicsWorldQuery.Dispose();

            var autoTransferLookup = player.querySystem.GetComponentLookup<InventoryAutoTransferEnabledCD>(true);
            var transformLookup = player.querySystem.GetComponentLookup<LocalTransform>(true);
            var nearbyChests = new NativeList<Entity>(Allocator.Temp);

            InventoryUtility.GetNearbyChestsForCraftingByDistance(
                player.WorldPosition, collisionWorld, autoTransferLookup, transformLookup, ref nearbyChests);

            for (int i = 0; i < nearbyChests.Length; i++)
            {
                Entity chestEntity = nearbyChests[i];
                if (!addedChestEntities.Add(chestEntity)) continue;

                EntityMonoBehaviour mono = Manager.memory.GetEntityMono(chestEntity);
                if (mono == null) continue;

                InventoryHandler inv = new InventoryHandler(mono, player.world, false, 0, false);
                if (inv.size > 0)
                    sourceInventories.Add(inv);
            }

            nearbyChests.Dispose();

            Dictionary<int, Dictionary<int, int>> reserved = new Dictionary<int, Dictionary<int, int>>();

            int GetReserved(int srcIndex, int slotIndex)
            {
                if (reserved.TryGetValue(srcIndex, out var slotMap) && slotMap.TryGetValue(slotIndex, out int amt))
                    return amt;
                return 0;
            }

            void AddReserved(int srcIndex, int slotIndex, int amount)
            {
                if (!reserved.TryGetValue(srcIndex, out var slotMap))
                {
                    slotMap = new Dictionary<int, int>();
                    reserved[srcIndex] = slotMap;
                }
                slotMap.TryGetValue(slotIndex, out int cur);
                slotMap[slotIndex] = cur + amount;
            }

            int GetTotalAvailable(ObjectID objectID)
            {
                int total = 0;
                for (int si = 0; si < sourceInventories.Count; si++)
                {
                    InventoryHandler src = sourceInventories[si];
                    for (int i = 0; i < src.size; i++)
                    {
                        ObjectDataCD data = src.GetObjectData(i);
                        if (data.objectID != objectID) continue;
                        total += data.amount - GetReserved(si, i);
                    }
                }
                return total;
            }

            int MoveAmountFromSources(ObjectID ingredient, int amountNeeded, InventoryHandler dest, int destSlotIndex)
            {
                int remaining = amountNeeded;
                for (int si = 0; si < sourceInventories.Count && remaining > 0; si++)
                {
                    InventoryHandler src = sourceInventories[si];
                    for (int i = 0; i < src.size && remaining > 0; i++)
                    {
                        ObjectDataCD data = src.GetObjectData(i);
                        if (data.objectID != ingredient) continue;

                        int available = data.amount - GetReserved(si, i);
                        if (available <= 0) continue;

                        int take = Mathf.Min(remaining, available);
                        src.TryMoveTo(player, i, dest, destSlotIndex, take);
                        AddReserved(si, i, take);
                        remaining -= take;
                    }
                }
                return amountNeeded - remaining;
            }

            int totalPrimaryAvailable = GetTotalAvailable(primary);
            int totalSecondaryAvailable = sameIngredient ? totalPrimaryAvailable : GetTotalAvailable(secondary);
            int maxSets = sameIngredient ? totalPrimaryAvailable / 2 : Mathf.Min(totalPrimaryAvailable, totalSecondaryAvailable);

            if (maxSets <= 0)
            {
                Sounds.PlayFail(playerPos);
                ShowFeedback(false);
                return;
            }

            int setsToSend = multiplier < 0 ? Mathf.Min(100, maxSets) : Mathf.Min(multiplier, maxSets);
            int setsSent = 0;

            for (int idx = 0; idx < potHandlers.Count; idx++)
            {
                if (setsSent >= setsToSend) break;
                CraftingHandler handler = potHandlers[idx];
                Vector3 actualPotPos = potPositions[idx];
                InventoryHandler potInv = handler.inventoryHandler;

                if (handler.outputInventoryHandler != null && handler.outputInventoryHandler.HasObject(0)) continue;

                bool potHasForeignIngredients = false;
                int primarySlotIndex = -1;
                int secondarySlotIndex = -1;

                for (int slot = 0; slot < potInv.size; slot++)
                {
                    ObjectID objInSlot = potInv.GetObjectData(slot).objectID;
                    if (objInSlot != ObjectID.None && objInSlot != primary && objInSlot != secondary)
                    {
                        potHasForeignIngredients = true;
                        break;
                    }
                    if (objInSlot == primary && primarySlotIndex == -1)
                        primarySlotIndex = slot;
                    else if (objInSlot == secondary && secondarySlotIndex == -1 && slot != primarySlotIndex)
                        secondarySlotIndex = slot;
                }

                if (potHasForeignIngredients) continue;

                if (primarySlotIndex == -1)
                {
                    for (int s = 0; s < potInv.size; s++)
                    {
                        if (potInv.GetObjectData(s).objectID == ObjectID.None)
                        {
                            primarySlotIndex = s;
                            break;
                        }
                    }
                }

                if (secondarySlotIndex == -1)
                {
                    for (int s = 0; s < potInv.size; s++)
                    {
                        if (s != primarySlotIndex && potInv.GetObjectData(s).objectID == ObjectID.None)
                        {
                            secondarySlotIndex = s;
                            break;
                        }
                    }
                }

                if (primarySlotIndex == -1 || secondarySlotIndex == -1) continue;

                int setsRemainingToSend = setsToSend - setsSent;
                int remainingPrimaryStock = GetTotalAvailable(primary);
                int remainingSecondaryStock = sameIngredient ? remainingPrimaryStock : GetTotalAvailable(secondary);
                int maxSetsForThisPot = sameIngredient
                    ? Mathf.Min(setsRemainingToSend, remainingPrimaryStock / 2)
                    : Mathf.Min(setsRemainingToSend, Mathf.Min(remainingPrimaryStock, remainingSecondaryStock));

                if (maxSetsForThisPot <= 0) continue;

                int primaryMoved = MoveAmountFromSources(primary, maxSetsForThisPot, potInv, primarySlotIndex);
                int secondaryMoved = MoveAmountFromSources(secondary, maxSetsForThisPot, potInv, secondarySlotIndex);
                int actualSets = Mathf.Min(primaryMoved, secondaryMoved);

                if (actualSets > 0)
                {
                    setsSent += actualSets;
                    if (!_successSoundPlayedThisFrame)
                    {
                        Sounds.PlaySuccess(playerPos);
                        _successSoundPlayedThisFrame = true;
                    }
                }
                else
                {
                    Sounds.PlayFail(actualPotPos);
                }
            }

            if (setsSent > 0)
                ShowFeedback(true);
            else
            {
                Sounds.PlayFail(playerPos);
                ShowFeedback(false);
            }
        }
    }
}