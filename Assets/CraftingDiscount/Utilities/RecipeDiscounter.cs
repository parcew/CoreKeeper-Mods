using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using Pug.Automation;
using PugMod;

namespace CraftingDiscount.Utilities
{
    internal static class RecipeDiscounter
    {
        private static readonly HashSet<ObjectID> TablesToPatch = new()
        {
            ObjectID.CopperWorkbench, ObjectID.CopperAnvil,
            ObjectID.TinWorkbench, ObjectID.TinAnvil,
            ObjectID.IronWorkBench, ObjectID.IronAnvil,
            ObjectID.ScarletWorkBench, ObjectID.ScarletAnvil,
            ObjectID.OctarineWorkbench, ObjectID.OctarineAnvil,
            ObjectID.GalaxiteWorkbench, ObjectID.GalaxiteAnvil,
            ObjectID.SolariteWorkbench, ObjectID.SolariteAnvil,

            ObjectID.WoodenWorkBench,
            ObjectID.ElectronicsTable,
            ObjectID.Carpenter,
            ObjectID.AlchemyTable,
            ObjectID.JewelryWorkBench,
            ObjectID.RailwayForge,
            ObjectID.PaintersTable,
            ObjectID.AutomationTable,
            ObjectID.DistilleryTable,
            ObjectID.FishingWorkBench,
            ObjectID.AdvancedJewelryWorkBench,
            ObjectID.BoatWorkbench,
            ObjectID.KeyCraftingTable,
            ObjectID.GoKartWorkbench,
            ObjectID.LoomSpinningWheel,
            ObjectID.MusicWorkbench,
            ObjectID.GlassWorkbench,
            ObjectID.CattleWorkbench,
            ObjectID.PouchWorkbench,
            ObjectID.LaboratoryWorkbench,
            ObjectID.AdvancedAutomationTable,

            ObjectID.AncientHologramPod,
            ObjectID.ChristmasWorkbench,
            ObjectID.ValentineWorkbench,
            ObjectID.HalloweenWorkbench,
            ObjectID.EasterWorkbench,
            ObjectID.HydraWorkbench,
            ObjectID.VoidAltarWorkbench,
            ObjectID.ExcavationWorkbench,
            ObjectID.PassageCraftingStatue,

            ObjectID.LarvaBossStatue,
            ObjectID.SlimeBossStatue,
            ObjectID.LarvaHiveBossStatue,
            ObjectID.NatureBossStatue,
            ObjectID.SeaBossStatue,
            ObjectID.DesertBossStatue,
            ObjectID.HydraBossStatue,
            ObjectID.PassageBossStatue,
            ObjectID.ExcavationBossStatue,
        };

        private static readonly HashSet<ObjectID> ItemsToPatch = new()
        {
            ObjectID.LegendarySword,
            ObjectID.LegendaryMiningPick,
            ObjectID.LegendaryBow
        };

        private static bool _applied;
        private static float _discountMultiplier;
        private static readonly HashSet<ObjectID> _patchedRecipes = new();
        private static Dictionary<ObjectID, int[]> _originalAmounts;

        public static void ApplyAllDiscounts()
        {
            if (_applied) return;

            try
            {
                _discountMultiplier = Mathf.Clamp01(CraftingDiscountMod.DiscountAmount);
                _originalAmounts = new Dictionary<ObjectID, int[]>();
                _patchedRecipes.Clear();

                API.Authoring.OnObjectTypeAdded += OnObjectTypeAdded;
                _applied = true;

                Debug.Log($"[{CraftingDiscountMod.Name}] RecipeDiscounter initialized.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{CraftingDiscountMod.Name}] Failed to initialize crafting discounts:\n{ex}");
            }
        }

        private static void OnObjectTypeAdded(Entity entity, GameObject authoringData, EntityManager entityManager)
        {
            if (!authoringData.TryGetComponent<IEntityMonoBehaviourData>(out var data)) return;
            var objectInfo = data.ObjectInfo;
            if (objectInfo == null) return;

            var objectID = objectInfo.objectID;

            if (TablesToPatch.Contains(objectID))
            {
                if (authoringData.TryGetComponent<CraftingAuthoring>(out var crafting))
                {
                    foreach (var craftable in crafting.canCraftObjects)
                    {
                        PatchRecipe(craftable.objectID);
                    }
                }
            }

            if (ItemsToPatch.Contains(objectID))
            {
                PatchRecipe(objectID);
            }
        }

        private static void PatchRecipe(ObjectID itemID)
        {
            if (itemID == ObjectID.None) return;
            if (!_patchedRecipes.Add(itemID)) return;

            var info = PugDatabase.GetObjectInfo(itemID, 0);
            if (info?.requiredObjectsToCraft == null) return;

            var ingredients = info.requiredObjectsToCraft;
            int ingredientCount = ingredients.Count;
            if (ingredientCount == 0) return;

            var originals = new int[ingredientCount];
            for (int i = 0; i < ingredientCount; i++)
                originals[i] = ingredients[i].amount;

            _originalAmounts[itemID] = originals;

            for (int i = 0; i < ingredientCount; i++)
            {
                var ingredient = ingredients[i];
                ingredients[i] = new CraftingObject
                {
                    objectID = ingredient.objectID,
                    amount = Mathf.Max(1, Mathf.RoundToInt(originals[i] * _discountMultiplier))
                };
            }
        }

        public static void Cleanup()
        {
            if (!_applied) return;

            API.Authoring.OnObjectTypeAdded -= OnObjectTypeAdded;

            if (_originalAmounts != null)
            {
                foreach (var kvp in _originalAmounts)
                {
                    var info = PugDatabase.GetObjectInfo(kvp.Key, 0);
                    if (info?.requiredObjectsToCraft == null) continue;

                    var ingredients = info.requiredObjectsToCraft;
                    int count = Math.Min(ingredients.Count, kvp.Value.Length);
                    for (int i = 0; i < count; i++)
                    {
                        ingredients[i] = new CraftingObject
                        {
                            objectID = ingredients[i].objectID,
                            amount = kvp.Value[i]
                        };
                    }
                }
                _originalAmounts.Clear();
            }

            _patchedRecipes.Clear();
            _applied = false;
        }
    }
}