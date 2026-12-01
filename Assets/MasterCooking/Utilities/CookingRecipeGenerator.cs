using System.Collections.Generic;
using MasterCooking.Helpers;

namespace MasterCooking.Utilities
{
    public static class CookingRecipeGenerator
    {
        private static List<DiscoveredObjectData> _allRecipes;
        private static bool _isInitialized;

        public static IReadOnlyList<DiscoveredObjectData> AllRecipes
        {
            get
            {
                Initialize();
                return _allRecipes;
            }
        }

        private static void Initialize()
        {
            if (_isInitialized) return;

            _allRecipes = new List<DiscoveredObjectData>();
            var validIngredients = GetValidIngredients();
            var uniqueRecipeKeys = new HashSet<string>();

            foreach (var ingredientA in validIngredients)
            {
                foreach (var ingredientB in validIngredients)
                {
                    var primary = CookedFoodCD.GetPrimaryIngredient(ingredientA, ingredientB);
                    var secondary = CookedFoodCD.GetSecondaryIngredient(ingredientA, ingredientB);

                    if (!PugDatabase.HasComponent<CookingIngredientCD>(primary, 0))
                        continue;

                    var primaryIngredient = PugDatabase.GetComponent<CookingIngredientCD>(primary, 0);
                    if (primaryIngredient.turnsIntoFood == ObjectID.None)
                        continue;

                    var variation = CookedFoodCD.GetFoodVariation(primary, secondary);
                    var foodObjectID = primaryIngredient.turnsIntoFood;

                    string foodName = foodObjectID.ToString();
                    if (foodName.EndsWith("Epic")) continue;

                    if (CookedFoodCD.IsIngredientObsolete(primary) || CookedFoodCD.IsIngredientObsolete(secondary))
                        continue;

                    var primaryInfo = PugDatabase.GetObjectInfo(primary, 0);
                    var secondaryInfo = PugDatabase.GetObjectInfo(secondary, 0);
                    if (primaryInfo == null || secondaryInfo == null) continue;

                    string primaryName = primary.ToString();
                    string secondaryName = secondary.ToString();

                    if (!IsValidRarityCombo(primaryInfo, secondaryInfo, primaryName, secondaryName, foodName)) continue;

                    string recipeKey = foodName + primaryName + secondaryName;
                    if (!uniqueRecipeKeys.Add(recipeKey)) continue;

                    var recipe = new DiscoveredObjectData
                    {
                        objectID = foodObjectID,
                        variation = variation
                    };

                    _allRecipes.Add(recipe);
                }
            }

            _isInitialized = true;
            UnityEngine.Debug.Log($"[MasterCooking] {_allRecipes.Count} recipes.");
        }

        private static HashSet<ObjectID> GetValidIngredients()
        {
            var ingredients = new HashSet<ObjectID>();
            foreach (var kvp in PugDatabase.objectsByType)
            {
                var id = kvp.Key.objectID;
                if (PugDatabase.HasComponent<CookingIngredientCD>(id, 0) && !CookedFoodCD.IsIngredientObsolete(id))
                    ingredients.Add(id);
            }
            return ingredients;
        }

        public static void ForceInitialize()
        {
            _ = AllRecipes;
        }

        public static bool CanCraftRecipe(DiscoveredObjectData recipe)
        {
            if (Manager.main == null || Manager.main.player == null || Manager.main.player.playerInventoryHandler == null)
                return false;

            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);

            if (primary == secondary)
            {
                int total = Manager.main.player.playerInventoryHandler.GetExistingAmountOfObject(primary)
                           + TooltipHelper.GetChestAmount(primary);
                return total >= 2;
            }

            int primaryTotal = Manager.main.player.playerInventoryHandler.GetExistingAmountOfObject(primary)
                               + TooltipHelper.GetChestAmount(primary);
            int secondaryTotal = Manager.main.player.playerInventoryHandler.GetExistingAmountOfObject(secondary)
                                 + TooltipHelper.GetChestAmount(secondary);

            return primaryTotal >= 1 && secondaryTotal >= 1;
        }

        public static int GetFilteredDiscoveredCount()
        {
            List<DiscoveredObjectData> discoveredFoods = Manager.saves.GetDiscoveredCookedFoods();
            if (discoveredFoods == null) return 0;

            HashSet<string> uniqueKeys = new HashSet<string>();
            int count = 0;

            foreach (var food in discoveredFoods)
            {
                string foodName = food.objectID.ToString();
                if (foodName.EndsWith("Epic")) continue;

                ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(food.variation);
                ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(food.variation);

                if (CookedFoodCD.IsIngredientObsolete(primary) || CookedFoodCD.IsIngredientObsolete(secondary))
                    continue;

                string primaryName = primary.ToString();
                string secondaryName = secondary.ToString();

                ObjectInfo primaryInfo = PugDatabase.GetObjectInfo(primary, 0);
                ObjectInfo secondaryInfo = PugDatabase.GetObjectInfo(secondary, 0);
                if (primaryInfo == null || secondaryInfo == null) continue;

                if (!IsValidRarityCombo(primaryInfo, secondaryInfo, primaryName, secondaryName, foodName)) continue;

                string key = foodName + primaryName + secondaryName;
                if (uniqueKeys.Add(key))
                    count++;
            }

            return count;
        }

        public static bool ShouldShowInCookBook(DiscoveredObjectData recipe)
        {
            string foodName = recipe.objectID.ToString();
            if (foodName.EndsWith("Epic")) return false;

            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(recipe.variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(recipe.variation);

            if (CookedFoodCD.IsIngredientObsolete(primary) || CookedFoodCD.IsIngredientObsolete(secondary))
                return false;

            string primaryName = primary.ToString();
            string secondaryName = secondary.ToString();

            ObjectInfo primaryInfo = PugDatabase.GetObjectInfo(primary, 0);
            ObjectInfo secondaryInfo = PugDatabase.GetObjectInfo(secondary, 0);
            if (primaryInfo == null || secondaryInfo == null) return false;

            return IsValidRarityCombo(primaryInfo, secondaryInfo, primaryName, secondaryName, foodName);
        }

        private static bool IsValidRarityCombo(ObjectInfo primaryInfo, ObjectInfo secondaryInfo, string primaryName, string secondaryName, string foodName)
        {
            bool primaryRare = primaryName.EndsWith("Rare");
            bool secondaryRare = secondaryName.EndsWith("Rare");
            bool foodIsRare = foodName.EndsWith("Rare");

            if (!((!primaryRare && !secondaryRare) || foodIsRare))
                return false;

            if (!(primaryRare || secondaryRare || primaryInfo.rarity == Rarity.Legendary ||
                  secondaryInfo.rarity == Rarity.Legendary || !foodIsRare))
                return false;

            return true;
        }
    }
}