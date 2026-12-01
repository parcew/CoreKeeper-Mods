using UnityEngine;
using UnityEngine.UIElements;
using MasterCooking.Config;
using MasterCooking.Utilities;

namespace MasterCooking.Helpers
{
    public static class ConfigHelper
    {
        public static bool IsInstantCookingEnabled() => ModConfig.InstantCooking;
        public static bool ShouldHideRarityBorders() => ModConfig.HideRarityBorders;
        public static bool IsMaxCookingQualityEnabled() => ModConfig.MaxCookingQuality;
        public static bool IsInstantFoodEnabled() => ModConfig.InstantFood;
        public static bool IsCookingExpMultiplierEnabled() => ModConfig.CookingExpMultiplier;
        public static bool IsUnlockAllRecipesEnabled() => ModConfig.UnlockAllRecipes;
        public static bool _isUnlockingRecipes = false;

        public static void ApplyRarityBorder(VisualElement borderElement, Rarity rarity)
        {
            if (ShouldHideRarityBorders()) return;

            Color rarityColor = Manager.ui.GetSlotBorderRarityColor(rarity, false, Color.white);
            borderElement.style.borderLeftWidth = 2;
            borderElement.style.borderRightWidth = 2;
            borderElement.style.borderTopWidth = 2;
            borderElement.style.borderBottomWidth = 2;
            borderElement.style.borderLeftColor = new StyleColor(rarityColor);
            borderElement.style.borderRightColor = new StyleColor(rarityColor);
            borderElement.style.borderTopColor = new StyleColor(rarityColor);
            borderElement.style.borderBottomColor = new StyleColor(rarityColor);
        }

        public static int GiveInstantFood(DiscoveredObjectData recipe, Vector3 position)
        {
            if (!IsInstantFoodEnabled()) return 0;

            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);
            if (!PugDatabase.HasComponent<CookingIngredientCD>(primary, 0) ||
                !PugDatabase.HasComponent<CookingIngredientCD>(secondary, 0)) return 0;

            PlayerController player = Manager.main.player;
            if (player == null || player.playerCommandSystem == null) return 0;

            ObjectID objectToSpawn = recipe.objectID;
            int variationToSpawn = recipe.variation;

            if (IsMaxCookingQualityEnabled() && PugDatabase.HasComponent<CookedFoodCD>(recipe.objectID, 0))
            {
                CookedFoodCD cookedFood = PugDatabase.GetComponent<CookedFoodCD>(recipe.objectID, 0);
                ObjectID bestVersion = cookedFood.epicVersion;

                if (bestVersion == ObjectID.None || !PugDatabase.HasComponent<CookedFoodCD>(bestVersion, 0))
                    bestVersion = cookedFood.rareVersion;

                if (bestVersion != ObjectID.None && PugDatabase.HasComponent<CookedFoodCD>(bestVersion, 0))
                    objectToSpawn = bestVersion;
            }

            player.playerCommandSystem.CreateAndDropEntity(
                objectToSpawn,
                player.WorldPosition,
                9999,
                player.entity,
                variationToSpawn
            );

            AudioManager.Sfx(SfxID.twitch, position, 0.7f, 0.55f, 0.1f, true, AudioManager.MixerGroupEnum.EFFECTS, false, true, false, 16f, 10f, true, true, false, false, 0f, false, 0, 1f, 0f, 1f, 0f);

            return 9999;
        }

        public static void UnlockAllCookedRecipes()
        {
            if (!ModConfig.UnlockAllRecipes) return;

            var recipes = CookingRecipeGenerator.AllRecipes;
            if (recipes == null || recipes.Count == 0) return;

            bool addedAny = false;

            foreach (var recipe in recipes)
            {
                if (!Manager.saves.HasDiscoveredObject(recipe.objectID, recipe.variation))
                {
                    Manager.saves.SetObjectAsDiscovered(new ObjectDataCD
                    {
                        objectID = recipe.objectID,
                        variation = recipe.variation
                    });
                    addedAny = true;
                }
            }

            if (!addedAny) return;

            Manager.saves.WriteCharacter();

            if (Manager.achievements != null && !Manager.achievements.HasTriggeredAchievement(AchievementID.Discover100CookBookRecipes))
            {
                int totalDiscovered = CookingRecipeGenerator.GetFilteredDiscoveredCount();
                if (totalDiscovered >= 100)
                    Manager.achievements.TriggerAchievement(AchievementID.Discover100CookBookRecipes);
            }
        }
    }
}