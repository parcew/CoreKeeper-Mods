using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.UIElements;
using I2.Loc;
using PugMod;
using Inventory;
using MasterCooking.Definitions;

namespace MasterCooking.Helpers
{
    public static class TooltipHelper
    {
        public static void ShowIngredientTooltip(
            IngredientEntry entry,
            VisualElement slot,
            CookSubCategory currentSubCategory,
            VisualElement tooltipElement,
            VisualElement tooltipIcon,
            Label tooltipName,
            Label tooltipCategory,
            Label tooltipStatLine,
            Label tooltipDuration)
        {
            tooltipIcon.ClearClassList();
            tooltipIcon.AddToClassList("TooltipIcon");
            tooltipIcon.AddToClassList("SubIcon" + currentSubCategory.ToString());

            tooltipName.text = GetIngredientNameStatic(entry.ingredientId);
            var info = PugDatabase.GetObjectInfo(entry.ingredientId, 0);
            if (info != null)
            {
                Color rarityColor = Manager.text.GetRarityColor(info.rarity);
                tooltipName.style.color = new StyleColor(rarityColor);
            }

            tooltipCategory.text = TextFormatHelper.GetLocalizedSubCategoryName(currentSubCategory);

            string statLabel = "";
            string statValue = "";

            if (entry.percent > 0)
            {
                statLabel = TextFormatHelper.GetLocalizedTerm("MasterCooking/Percent", "Percent");
                statValue = TextFormatHelper.FormatStatValue(entry.percent) + "%";
            }
            else if (entry.value > 0)
            {
                statLabel = TextFormatHelper.GetLocalizedTerm("MasterCooking/Value", "Value");
                statValue = TextFormatHelper.FormatStatValue(entry.value);
            }
            else if (!string.IsNullOrEmpty(entry.text))
            {
                statLabel = TextFormatHelper.GetLocalizedTerm("MasterCooking/Effect", "Effect");
                statValue = entry.text;
            }

            if (!string.IsNullOrEmpty(statLabel))
            {
                tooltipStatLine.text = $"{statLabel}: {statValue}";
                tooltipStatLine.style.display = DisplayStyle.Flex;
            }
            else
            {
                tooltipStatLine.style.display = DisplayStyle.None;
            }

            if (entry.duration > 0)
            {
                string durationLabel = TextFormatHelper.GetLocalizedTerm("MasterCooking/Duration", "Duration");
                tooltipDuration.text = $"{durationLabel}: {entry.duration} min";
                tooltipDuration.style.display = DisplayStyle.Flex;
            }
            else
            {
                tooltipDuration.style.display = DisplayStyle.None;
            }

            float margin = 6f;
            tooltipElement.style.visibility = Visibility.Visible;
            tooltipElement.BringToFront();

            tooltipElement.schedule.Execute(() =>
            {
                float tooltipWidth = tooltipElement.resolvedStyle.width;
                float tooltipHeight = tooltipElement.resolvedStyle.height;
                float panelWidth = tooltipElement.panel.visualTree.layout.width;
                float panelHeight = tooltipElement.panel.visualTree.layout.height;

                float left = slot.worldBound.xMax + margin;
                float top = slot.worldBound.yMax + margin;

                if (top + tooltipHeight > panelHeight)
                    top = slot.worldBound.yMin - tooltipHeight - margin;
                if (left + tooltipWidth > panelWidth)
                    left = slot.worldBound.xMin - tooltipWidth - margin;

                tooltipElement.style.left = left;
                tooltipElement.style.top = top;
            }).StartingIn(0);
        }

        public static void HideIngredientTooltip(VisualElement tooltipElement)
        {
            tooltipElement.style.visibility = Visibility.Hidden;
        }

        public static void ShowRecipeTooltip(
            DiscoveredObjectData recipe,
            VisualElement slot,
            Dictionary<ObjectID, IngredientEntry> currentIngredientDict,
            VisualElement recipeTooltipElement,
            Label recipeTooltipName,
            VisualElement recipeTooltipIcon,
            VisualElement ingredient1Icon,
            Label ingredient1Name,
            Label ingredient1Value,
            VisualElement ingredient2Icon,
            Label ingredient2Name,
            Label ingredient2Value)
        {
            recipeTooltipName.text = GetCookedFoodName(recipe.objectID, recipe.variation);

            var objectInfo = PugDatabase.GetObjectInfo(recipe.objectID, recipe.variation);
            if (objectInfo != null)
            {
                Color rarityColor = Manager.text.GetRarityColor(objectInfo.rarity);
                recipeTooltipName.style.color = new StyleColor(rarityColor);
            }

            var whenEatenHeader = recipeTooltipElement.Q<Label>("WhenEatenHeader");
            whenEatenHeader.text = API.Localization.GetLocalizedTerm("whenEaten");

            var benefitsContainer = recipeTooltipElement.Q<VisualElement>("RecipeBenefitsContainer");
            benefitsContainer.Clear();

            var permanentHeader = recipeTooltipElement.Q<Label>("PermanentWhenEatenHeader");
            permanentHeader.text = API.Localization.GetLocalizedTerm("permanentWhenEaten");

            var permanentBenefitsContainer = recipeTooltipElement.Q<VisualElement>("PermanentBenefitsContainer");
            permanentBenefitsContainer.Clear();
            bool hasPermanentBenefits = false;

            var benefits = CalculateRecipeBenefits(recipe);

            foreach (var benefit in benefits)
            {
                var label = new Label(benefit.Text);
                label.AddToClassList("RecipeBenefitLabel");
                label.AddToClassList("FontNumbers");

                if (benefit.IsPermanentOrUnique)
                {
                    if (benefit.IsAlreadyActive)
                        label.style.color = new StyleColor(new Color(0.5f, 0.5f, 0.5f, 0.2f));
                    else
                        label.style.color = new StyleColor(Color.green);
                }

                if (benefit.IsPermanent)
                {
                    permanentBenefitsContainer.Add(label);
                    hasPermanentBenefits = true;
                }
                else
                {
                    benefitsContainer.Add(label);
                }
            }

            permanentHeader.style.display = hasPermanentBenefits ? DisplayStyle.Flex : DisplayStyle.None;
            permanentBenefitsContainer.style.display = hasPermanentBenefits ? DisplayStyle.Flex : DisplayStyle.None;

            var ingredientsHeader = recipeTooltipElement.Q<Label>("IngredientsHeader");
            ingredientsHeader.text = API.Localization.GetLocalizedTerm("ingredients");

            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);

            FillIngredientInfo(primary, ingredient1Icon, ingredient1Name);
            FillIngredientInfo(secondary, ingredient2Icon, ingredient2Name);

            SetIngredientAvailability(recipeTooltipElement, "Ingredient1Availability", "Ingredient1ChestIcon", "Ingredient1Value", primary);
            SetIngredientAvailability(recipeTooltipElement, "Ingredient2Availability", "Ingredient2ChestIcon", "Ingredient2Value", secondary);

            float margin = 6f;
            recipeTooltipElement.style.visibility = Visibility.Visible;
            recipeTooltipElement.BringToFront();

            recipeTooltipElement.schedule.Execute(() =>
            {
                float tooltipWidth = recipeTooltipElement.resolvedStyle.width;
                float tooltipHeight = recipeTooltipElement.resolvedStyle.height;
                float panelWidth = recipeTooltipElement.panel.visualTree.layout.width;
                float panelHeight = recipeTooltipElement.panel.visualTree.layout.height;

                float left = slot.worldBound.xMax + margin;
                float top = slot.worldBound.yMax + margin;

                if (top + tooltipHeight > panelHeight)
                    top = slot.worldBound.yMin - tooltipHeight - margin;
                if (left + tooltipWidth > panelWidth)
                    left = slot.worldBound.xMin - tooltipWidth - margin;

                recipeTooltipElement.style.left = left;
                recipeTooltipElement.style.top = top;
            }).StartingIn(0);
        }

        private static void SetIngredientAvailability(
            VisualElement tooltip,
            string availabilityName,
            string chestIconName,
            string valueLabelName,
            ObjectID ingredientId)
        {
            var availabilityLabel = tooltip.Q<Label>(availabilityName);
            var chestIcon = tooltip.Q<VisualElement>(chestIconName);
            var valueLabel = tooltip.Q<Label>(valueLabelName);

            if (availabilityLabel == null || chestIcon == null || valueLabel == null) return;

            int playerAmount = Manager.main.player.playerInventoryHandler.GetExistingAmountOfObject(ingredientId);
            var (chestAmount, chestSprite) = GetChestInfo(ingredientId);

            int totalAmount = Mathf.Clamp(playerAmount + chestAmount, 0, 9999);
            int clampedChestAmount = Mathf.Clamp(chestAmount, 0, 9999);

            availabilityLabel.text = totalAmount.ToString();
            availabilityLabel.style.display = DisplayStyle.Flex;

            if (totalAmount > 0)
            {
                availabilityLabel.RemoveFromClassList("AvailabilityBad");
                availabilityLabel.AddToClassList("AvailabilityGood");
            }
            else
            {
                availabilityLabel.RemoveFromClassList("AvailabilityGood");
                availabilityLabel.AddToClassList("AvailabilityBad");
            }

            chestIcon.style.backgroundImage = (chestSprite != null) ? new StyleBackground(chestSprite) : null;
            chestIcon.style.display = (clampedChestAmount > 0) ? DisplayStyle.Flex : DisplayStyle.None;

            if (clampedChestAmount > 0)
            {
                valueLabel.text = $"({clampedChestAmount})";
                valueLabel.style.display = DisplayStyle.Flex;
            }
            else
            {
                valueLabel.text = "";
                valueLabel.style.display = DisplayStyle.None;
            }
        }

        private static (int totalAmount, Sprite chestSprite) GetChestInfo(ObjectID ingredientId)
        {
            var player = Manager.main.player;
            if (player == null) return (0, null);

            EntityQuery physicsWorldQuery = player.querySystem.EntityManager.CreateEntityQuery(typeof(PhysicsWorldSingleton));
            CollisionWorld collisionWorld = physicsWorldQuery.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;
            physicsWorldQuery.Dispose();

            var autoTransferLookup = player.querySystem.GetComponentLookup<InventoryAutoTransferEnabledCD>(true);
            var transformLookup = player.querySystem.GetComponentLookup<LocalTransform>(true);
            var nearbyChests = new NativeList<Entity>(Allocator.Temp);

            InventoryUtility.GetNearbyChestsForCraftingByDistance(
                player.WorldPosition, collisionWorld, autoTransferLookup, transformLookup, ref nearbyChests);

            var bufferLookup = player.querySystem.GetBufferLookup<ContainedObjectsBuffer>(true);
            var objectDataLookup = player.querySystem.GetComponentLookup<ObjectDataCD>(true);
            int total = 0;
            Sprite chestSprite = null;

            for (int i = 0; i < nearbyChests.Length; i++)
            {
                Entity chest = nearbyChests[i];
                if (bufferLookup.TryGetBuffer(chest, out var items))
                {
                    for (int j = 0; j < items.Length; j++)
                    {
                        if (items[j].objectID == ingredientId)
                        {
                            total += items[j].amount;
                            if (chestSprite == null && objectDataLookup.TryGetComponent(chest, out var chestObjectData))
                            {
                                var chestInfo = PugDatabase.GetObjectInfo(chestObjectData.objectID, 0);
                                chestSprite = chestInfo?.icon ?? chestInfo?.smallIcon;
                            }
                            break;
                        }
                    }
                }
            }

            nearbyChests.Dispose();
            return (total, chestSprite);
        }

        public static void HideRecipeTooltip(VisualElement recipeTooltipElement)
        {
            var benefitsContainer = recipeTooltipElement.Q<VisualElement>("RecipeBenefitsContainer");
            if (benefitsContainer != null)
                benefitsContainer.Clear();

            var permanentBenefitsContainer = recipeTooltipElement.Q<VisualElement>("PermanentBenefitsContainer");
            if (permanentBenefitsContainer != null)
                permanentBenefitsContainer.Clear();

            recipeTooltipElement.style.visibility = Visibility.Hidden;
        }

        private static void FillIngredientInfo(
            ObjectID ingredientId,
            VisualElement icon,
            Label nameLabel)
        {
            ObjectData objectData = new ObjectData { objectID = ingredientId, variation = 0, amount = 1 };
            Sprite sprite = Manager.ui.itemOverridesTable.GetIconOverride(objectData, true);
            if (sprite == null)
            {
                var info = PugDatabase.GetObjectInfo(ingredientId, 0);
                sprite = info?.smallIcon;
            }
            if (sprite == null)
            {
                var info = PugDatabase.GetObjectInfo(ingredientId, 0);
                sprite = info?.icon;
            }
            icon.style.backgroundImage = sprite != null ? new StyleBackground(sprite) : null;

            nameLabel.text = GetIngredientNameStatic(ingredientId);
        }

        private static List<BenefitLine> CalculateRecipeBenefits(DiscoveredObjectData recipe)
        {
            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);

            var combined = new Dictionary<ConditionID, (int value, float duration)>();

            void ProcessIngredient(ObjectID id)
            {
                var data = new ObjectDataCD { objectID = id, variation = 0, amount = 1 };
                if (!PugDatabase.HasComponent<GivesConditionsWhenConsumedBuffer>(data))
                    return;

                DynamicBuffer<GivesConditionsWhenConsumedBuffer> buffer;
                try { buffer = PugDatabase.GetBuffer<GivesConditionsWhenConsumedBuffer>(data); }
                catch { return; }

                foreach (var entry in buffer)
                {
                    var cond = entry.conditionDataContainer.conditionDataWhenCooked;
                    if (cond.conditionID == ConditionID.None || cond.conditionID == ConditionID.HungerAddition)
                        continue;

                    int val = cond.value;
                    float dur = cond.duration;

                    if (combined.TryGetValue(cond.conditionID, out var existing))
                    {
                        if (cond.conditionID == ConditionID.IncreasedMaxHealthPermanent)
                            val += existing.value;
                        else
                            val = Mathf.Max(val, existing.value);
                    }
                    combined[cond.conditionID] = (val, dur);
                }
            }

            ProcessIngredient(primary);
            ProcessIngredient(secondary);

            var benefits = new List<BenefitLine>();
            var table = ConditionsTable.GetTable();
            if (table == null) return benefits;

            float rarityMult = 1f;
            var objectInfo = PugDatabase.GetObjectInfo(recipe.objectID, recipe.variation);
            if (objectInfo != null)
            {
                switch (objectInfo.rarity)
                {
                    case Rarity.Rare: rarityMult = 1.25f; break;
                    case Rarity.Epic: rarityMult = 1.5f; break;
                }
            }

            foreach (var kvp in combined)
            {
                ConditionInfo info = table.GetConditionInfo(kvp.Key);
                int displayValue = info.isPermanent ? kvp.Value.value : (int)Mathf.Round(kvp.Value.value * rarityMult);
                if (displayValue == 0) continue;

                string valueStr = ConditionUI.GetConditionValueString(kvp.Key, displayValue, true);

                ConditionID descId = info.useSameDescAsId != ConditionID.None ? info.useSameDescAsId : kvp.Key;
                string effectName = API.Localization.GetLocalizedTerm($"Conditions/{descId}");
                if (string.IsNullOrEmpty(effectName) || effectName == $"Conditions/{descId}")
                    effectName = API.Localization.GetLocalizedTerm($"Conditions/{kvp.Key}");
                if (string.IsNullOrEmpty(effectName) || effectName == $"Conditions/{kvp.Key}")
                    effectName = kvp.Key.ToString();

                string line = effectName.Contains("{0}") ? string.Format(effectName, valueStr) : $"{effectName} {valueStr}";

                string durationStr = TextFormatHelper.FormatDuration(kvp.Value.duration);
                if (!string.IsNullOrEmpty(durationStr))
                    line += $" ({durationStr})";

                if (info.isPermanent && info.isUnique && !info.isAdditiveWithSelf)
                {
                    string oneTimeText = API.Localization.GetLocalizedTerm("oneTimeEffect");
                    if (!string.IsNullOrEmpty(oneTimeText) && oneTimeText != "oneTimeEffect")
                        line += " " + oneTimeText;
                }

                bool isPermanentOrUnique = info.isPermanent || info.isUnique;
                bool alreadyActive = info.isPermanent && !info.isAdditiveWithSelf &&
                                     EntityUtility.GetConditionValue(info.Id, Manager.main.player.entity, Manager.main.player.world) != 0;

                benefits.Add(new BenefitLine
                {
                    Text = line,
                    IsPermanentOrUnique = isPermanentOrUnique,
                    IsAlreadyActive = alreadyActive,
                    IsPermanent = info.isPermanent
                });
            }

            return benefits;
        }

        private static string GetIngredientNameStatic(ObjectID id, int variation = 0)
        {
            if (variation != 0)
            {
                string keyWithVar = $"Items/{id}_{variation}";
                string localized = API.Localization.GetLocalizedTerm(keyWithVar);
                if (!string.IsNullOrEmpty(localized) && localized != keyWithVar)
                    return localized;
            }

            string key = $"Items/{id}";
            string loc = API.Localization.GetLocalizedTerm(key);
            if (!string.IsNullOrEmpty(loc) && loc != key)
                return loc;

            ObjectID replacementId = GetNameReplacement(id);
            if (replacementId != id)
            {
                string replacementKey = $"Items/{replacementId}";
                string replacementLoc = API.Localization.GetLocalizedTerm(replacementKey);
                if (!string.IsNullOrEmpty(replacementLoc) && replacementLoc != replacementKey)
                    return replacementLoc;
            }

            if (API.Authoring.ObjectProperties.TryGetPropertyString(id, "name", out string name))
                return name;

            return id.ToString();
        }

        private static string GetCookedFoodName(ObjectID foodID, int variation)
        {
            string baseNameKey = foodID.ToString();
            if (API.Authoring.ObjectProperties.TryGetPropertyString(foodID, "name", out string internalName))
                baseNameKey = internalName;

            if (baseNameKey.EndsWith("Rare"))
                baseNameKey = baseNameKey.Remove(baseNameKey.Length - 4);
            if (baseNameKey.EndsWith("Epic"))
                baseNameKey = baseNameKey.Remove(baseNameKey.Length - 4);

            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(variation);

            string primaryName;
            if (!API.Authoring.ObjectProperties.TryGetPropertyString(primary, "name", out primaryName))
                primaryName = primary.ToString();

            string secondaryName;
            if (!API.Authoring.ObjectProperties.TryGetPropertyString(secondary, "name", out secondaryName))
                secondaryName = secondary.ToString();

            if (primaryName.EndsWith("Rare"))
                primaryName = primaryName.Remove(primaryName.Length - 4);
            if (secondaryName.EndsWith("Rare"))
                secondaryName = secondaryName.Remove(secondaryName.Length - 4);

            ObjectInfo objectInfo = PugDatabase.GetObjectInfo(foodID, variation);
            Rarity rarity = objectInfo?.rarity ?? Rarity.Common;
            string language = LocalizationManager.GetLanguageFromCode(Manager.prefs.language, false);
            Gender gender = objectInfo?.GetLanguageGender(language) ?? Gender.Neutral;

            string genderSuffix = "";
            if (gender == Gender.Female) genderSuffix = "Female";
            else if (gender == Gender.Male) genderSuffix = "Male";

            string adjective = API.Localization.GetLocalizedTerm($"FoodAdjectives/{secondaryName}{genderSuffix}");
            string noun = API.Localization.GetLocalizedTerm($"FoodNouns/{primaryName}");
            string itemName = API.Localization.GetLocalizedTerm($"Items/{baseNameKey}");

            string foodFormat = API.Localization.GetLocalizedTerm("foodFormat");
            string formattedFood = foodFormat
                .Replace("{0}", adjective)
                .Replace("{1}", noun)
                .Replace("{2}", itemName);

            if (rarity == Rarity.Rare || rarity == Rarity.Epic)
            {
                string rarityKey = $"Rarity/{(rarity == Rarity.Rare ? "Rare" : "Epic")}{genderSuffix}";
                string rarityText = API.Localization.GetLocalizedTerm(rarityKey);

                string rareFormat = API.Localization.GetLocalizedTerm("rareItemFormat");
                formattedFood = rareFormat
                    .Replace("{0}", rarityText)
                    .Replace("{1}", formattedFood);
            }

            return formattedFood;
        }

        private static ObjectID GetNameReplacement(ObjectID id)
        {
            if (id == ObjectID.GiantMushroom2) return ObjectID.GiantMushroom;
            if (id == ObjectID.AmberLarva2) return ObjectID.AmberLarva;
            return id;
        }

        public static int GetChestAmount(ObjectID ingredientId)
        {
            return GetChestInfo(ingredientId).totalAmount;
        }
    }

    public class BenefitLine
    {
        public string Text;
        public bool IsPermanentOrUnique;
        public bool IsAlreadyActive;
        public bool IsPermanent;
    }
}