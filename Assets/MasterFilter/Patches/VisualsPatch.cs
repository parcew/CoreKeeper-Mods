using System.Collections.Generic;
using HarmonyLib;
using MasterFilter.Components;
using MasterFilter.UI;
using MasterFilter.Utilities;
using Unity.Entities;
using UnityEngine;

namespace MasterFilter.Patches
{
    public static class FilterVisualsRegistry
    {
        private static readonly Dictionary<Entity, ItemCollector> ItemCollectors = new();
        private static readonly Dictionary<Entity, RobotArm> RobotArms = new();
        private static readonly Dictionary<Entity, bool> DisplayState = new();

        public static void Register(Entity entity, ItemCollector instance) => ItemCollectors[entity] = instance;

        public static void Register(Entity entity, RobotArm instance) => RobotArms[entity] = instance;

        public static void Clear()
        {
            ItemCollectors.Clear();
            RobotArms.Clear();
            DisplayState.Clear();
        }

        public static bool GetDisplayState(Entity entity, bool defaultValue)
        {
            return DisplayState.TryGetValue(entity, out var value) ? value : defaultValue;
        }

        public static void SetDisplayState(Entity entity, bool value)
        {
            DisplayState[entity] = value;
        }

        public static void ForceRefresh(Entity entity)
        {
            if (ItemCollectors.TryGetValue(entity, out var collector))
            {
                if (collector != null)
                    ItemCollectorVisualsPatch.Apply(collector);
                else
                    ItemCollectors.Remove(entity);
            }

            if (RobotArms.TryGetValue(entity, out var arm))
            {
                if (arm != null)
                    RobotArmVisualsPatch.Apply(arm);
                else
                    RobotArms.Remove(entity);
            }
        }
    }

    [HarmonyPatch(typeof(ItemCollector), "OnSpawn")]
    public static class ItemCollectorOccupiedPatch
    {
        static void Postfix(ItemCollector __instance)
        {
            if (__instance.entity != Entity.Null && __instance.world != null)
                MasterFilterUI.RequestFreshFilterDataStatic(__instance.entity, __instance.world);
        }
    }

    [HarmonyPatch(typeof(RobotArm), "OnSpawn")]
    public static class RobotArmOccupiedPatch
    {
        static void Postfix(RobotArm __instance)
        {
            if (__instance.entity != Entity.Null && __instance.world != null)
                MasterFilterUI.RequestFreshFilterDataStatic(__instance.entity, __instance.world);
        }
    }

    [HarmonyPatch(typeof(ItemCollector), "UpdateFilteringVisuals")]
    public static class ItemCollectorVisualsPatch
    {
        static bool Prefix(ItemCollector __instance)
        {
            Apply(__instance);
            return false;
        }

        public static void Apply(ItemCollector __instance)
        {
            if (__instance == null || __instance.entity == Entity.Null || __instance.world == null)
                return;

            FilterVisualsRegistry.Register(__instance.entity, __instance);

            var cached = MasterFilterUI.GetCachedMultiFilter(__instance.entity);
            bool vanillaActive = cached.filterType0 != FilterType.None && cached.filterObject0 != ObjectID.None;
            bool hasAdditional = HasActiveExtraFilter(cached);

            bool shouldShow = vanillaActive || hasAdditional;
            bool filteringDisplayed = FilterVisualsRegistry.GetDisplayState(__instance.entity, true);

            if (shouldShow == filteringDisplayed)
                return;

            FilterVisualsRegistry.SetDisplayState(__instance.entity, shouldShow);

            if (__instance.filterSprite == null)
                return;

            if (shouldShow)
            {
                var defaultColor = __instance.GetValue<Color>("_defaultFilteringEnabledColor");
                var defaultEmission = __instance.GetValue<Color>("_defaultFilteringEnabledEmission");
                __instance.filterSprite.color = defaultColor;
                __instance.filterSprite.emissiveColor = defaultEmission;
            }
            else
            {
                __instance.filterSprite.color = new Color(0f, 0f, 0f, 0f);
                __instance.filterSprite.emissiveColor = Color.black;
            }
        }

        private static bool HasActiveExtraFilter(MultiFilterCD filterData)
        {
            return filterData.filterObject1 != ObjectID.None
                || filterData.filterObject2 != ObjectID.None
                || filterData.filterObject3 != ObjectID.None
                || filterData.filterObject4 != ObjectID.None
                || filterData.filterObject5 != ObjectID.None;
        }
    }

    [HarmonyPatch(typeof(RobotArm), "UpdateFilteringVisuals")]
    public static class RobotArmVisualsPatch
    {
        static bool Prefix(RobotArm __instance)
        {
            Apply(__instance);
            return false;
        }

        public static void Apply(RobotArm __instance)
        {
            if (__instance == null || __instance.entity == Entity.Null || __instance.world == null)
                return;

            FilterVisualsRegistry.Register(__instance.entity, __instance);

            var cached = MasterFilterUI.GetCachedMultiFilter(__instance.entity);
            bool vanillaActive = cached.filterType0 != FilterType.None && cached.filterObject0 != ObjectID.None;
            bool hasAdditional = HasActiveExtraFilter(cached);

            bool shouldShow = vanillaActive || hasAdditional;
            bool filteringDisplayed = FilterVisualsRegistry.GetDisplayState(__instance.entity, true);

            if (shouldShow == filteringDisplayed)
                return;

            FilterVisualsRegistry.SetDisplayState(__instance.entity, shouldShow);

            if (__instance.armSprite == null)
                return;

            if (shouldShow)
            {
                var defaultEmission = __instance.GetValue<Color>("_defaultFilteringEnabledEmission");
                __instance.armSprite.emissiveColor = defaultEmission;
            }
            else
            {
                __instance.armSprite.emissiveColor = Color.black;
            }
        }

        private static bool HasActiveExtraFilter(MultiFilterCD filterData)
        {
            return filterData.filterObject1 != ObjectID.None
                || filterData.filterObject2 != ObjectID.None
                || filterData.filterObject3 != ObjectID.None
                || filterData.filterObject4 != ObjectID.None
                || filterData.filterObject5 != ObjectID.None;
        }
    }
}