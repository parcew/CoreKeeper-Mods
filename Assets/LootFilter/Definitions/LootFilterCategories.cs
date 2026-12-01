using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using PugMod;

namespace LootFilter.Definitions
{
    public static class LootFilterCategories
    {
        private const int VanillaIdThreshold = 30000;

        private static readonly HashSet<string> AllowedParentCategoryNames = new HashSet<string>
        {
            "Building", "Consumable", "Environment", "Equipment", "Material",
            "Music", "Other", "Seasonal", "Technology", "Tool", "Valuable", "Weapon"
        };

        private static readonly HashSet<string> AllowedSubCategoryNames = new HashSet<string>
        {
            "Building_BaseBuilding", "Building_Chest", "Building_CraftingStation",
            "Building_MerchantItem", "Building_ProcessingStation", "Building_Structure",
            "Consumable_Fish", "Consumable_Food", "Consumable_Ingredient",
            "Consumable_PetCandy", "Consumable_Potion",
            "Environment_AbioticFactorBiome", "Environment_Block", "Environment_CityBiome",
            "Environment_ClayBiome", "Environment_CrystalBiome", "Environment_DesertBiome",
            "Environment_DirtBiome", "Environment_ExcavationBiome", "Environment_LavaBiome",
            "Environment_MeadowBiome", "Environment_MoldBiome", "Environment_MultiBiome",
            "Environment_NatureBiome", "Environment_OasisBiome", "Environment_OreBoulder",
            "Environment_PassageBiome", "Environment_PitObject", "Environment_PottedPlant",
            "Environment_SeaBiome", "Environment_StoneBiome",
            "Equipment_Bag", "Equipment_Bait", "Equipment_BreastArmor", "Equipment_Helm",
            "Equipment_Lantern", "Equipment_Necklace", "Equipment_Offhand",
            "Equipment_PantsArmor", "Equipment_Pouch", "Equipment_Ring",
            "Material_RawMaterial", "Material_RefinedMaterial", "Material_UniqueMaterial",
            "Music_Instrument", "Music_MusicSheet",
            "Other_Currency", "Other_KeyItem", "Other_OracleCard", "Other_Recipe",
            "Other_Scanners", "Other_Seed", "Other_SummoningItem", "Other_Trophy",
            "Seasonal_Anniversary", "Seasonal_CherryBlossom", "Seasonal_Christmas",
            "Seasonal_Easter", "Seasonal_Halloween", "Seasonal_Lunar", "Seasonal_Valentine",
            "Technology_Automation", "Technology_Boat", "Technology_DefensiveBuilding",
            "Technology_Electronics", "Technology_Railway", "Technology_Utility", "Technology_Vehicle",
            "Tool_Digging", "Tool_Fishing", "Tool_Gardening", "Tool_Mining", "Tool_Other", "Tool_Painting",
            "Valuable_CityBiome", "Valuable_ClayBiome", "Valuable_CrystalBiome",
            "Valuable_DesertBiome", "Valuable_DirtBiome", "Valuable_ExcavationBiome",
            "Valuable_LavaBiome", "Valuable_MoldBiome", "Valuable_NatureBiome",
            "Valuable_Other", "Valuable_SeaBiome", "Valuable_StoneBiome",
            "Weapon_Explosives", "Weapon_Magic", "Weapon_Melee", "Weapon_Ranged", "Weapon_Summoning"
        };

        private static List<ObjectIDCategoryDataBlock> _vanillaCategories;
        private static HashSet<ObjectID> _vanillaObjectIDs;
        private static Dictionary<ObjectIDCategoryDataBlock, HashSet<ObjectID>> _filteredIdsByCategory;
        private static bool _initialized;

        public static bool IsInitialized => _initialized;

        public static void Initialize()
        {
            if (_initialized) return;

            _vanillaObjectIDs = new HashSet<ObjectID>();
            _filteredIdsByCategory = new Dictionary<ObjectIDCategoryDataBlock, HashSet<ObjectID>>();

            var allowedParents = new List<ObjectIDCategoryDataBlock>();
            foreach (var parent in ObjectIDCategoryCache.ParentCategories)
            {
                if (!AllowedParentCategoryNames.Contains(parent.name)) continue;

                var vanillaIds = new HashSet<ObjectID>(parent.ObjectIds.Where(id => (int)id < VanillaIdThreshold));
                if (vanillaIds.Count == 0) continue;

                allowedParents.Add(parent);
                _filteredIdsByCategory[parent] = vanillaIds;
                foreach (var id in vanillaIds) _vanillaObjectIDs.Add(id);
            }

            var subsByParent = new Dictionary<ObjectIDCategoryDataBlock, List<ObjectIDCategoryDataBlock>>();
            foreach (var sub in ObjectIDCategoryCache.SubCategories)
            {
                if (!AllowedSubCategoryNames.Contains(sub.name)) continue;
                if (sub.ParentCategory == null) continue;
                if (!allowedParents.Contains(sub.ParentCategory)) continue;

                var vanillaIds = new HashSet<ObjectID>(sub.ObjectIds.Where(id => (int)id < VanillaIdThreshold));
                if (vanillaIds.Count == 0) continue;

                _filteredIdsByCategory[sub] = vanillaIds;
                foreach (var id in vanillaIds) _vanillaObjectIDs.Add(id);

                if (!subsByParent.TryGetValue(sub.ParentCategory, out var list))
                {
                    list = new List<ObjectIDCategoryDataBlock>();
                    subsByParent[sub.ParentCategory] = list;
                }
                list.Add(sub);
            }

            _vanillaCategories = new List<ObjectIDCategoryDataBlock> { null };
            foreach (var parent in allowedParents)
            {
                _vanillaCategories.Add(parent);
                if (subsByParent.TryGetValue(parent, out var subs))
                    _vanillaCategories.AddRange(subs.OrderBy(s => s.category));
            }

            _initialized = true;
        }

        public static List<ObjectIDCategoryDataBlock> GetCategories() => _vanillaCategories ?? new List<ObjectIDCategoryDataBlock> { null };
        public static HashSet<ObjectID> GetVanillaObjectIDs() => _vanillaObjectIDs ?? new HashSet<ObjectID>();

        public static string GetDisplayName(ObjectIDCategoryDataBlock category)
        {
            if (category == null)
                return API.Localization.GetLocalizedTerm("LootFilter/All");

            string key = $"ItemCategory/{category.name}";
            string localized = API.Localization.GetLocalizedTerm(key);
            if (!string.IsNullOrEmpty(localized) && localized != key)
                return localized;

            return category.category;
        }

        public static Sprite GetIcon(ObjectIDCategoryDataBlock category) => category?.icon;

        public static bool ObjectHasCategory(ObjectID id, ObjectIDCategoryDataBlock category)
        {
            if (category == null) return GetVanillaObjectIDs().Contains(id);
            return _filteredIdsByCategory.TryGetValue(category, out var ids) && ids.Contains(id);
        }
    }
}