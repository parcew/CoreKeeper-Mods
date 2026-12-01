using Unity.Entities;
using MasterFilter.Components;

namespace MasterFilter.Utilities
{
    public static class MultiFilterLogic
    {
        public static bool HasAdditionalFilters(in MultiFilterCD data)
        {
            return data.filterObject1 != ObjectID.None
                || data.filterObject2 != ObjectID.None
                || data.filterObject3 != ObjectID.None
                || data.filterObject4 != ObjectID.None
                || data.filterObject5 != ObjectID.None;
        }

        public static bool PassesAllFilters(
            ObjectID objectID,
            int variation,
            in ObjectFilteringCD vanillaFilter,
            in MultiFilterCD multiFilter,
            ComponentLookup<ObjectCategoryTagsCD> tagLookup,
            PugDatabase.DatabaseBankCD databaseBank)
        {
            bool hasWhitelist = false;
            if (vanillaFilter.filterType == FilterType.Whitelist && vanillaFilter.filterObject != ObjectID.None)
                hasWhitelist = true;
            if (multiFilter.filterObject1 != ObjectID.None)
                hasWhitelist = true;
            if (multiFilter.filterObject2 != ObjectID.None)
                hasWhitelist = true;

            if (hasWhitelist)
            {
                bool matchesAnyWhitelist = false;

                if (vanillaFilter.filterType == FilterType.Whitelist && vanillaFilter.filterObject != ObjectID.None)
                {
                    if (MatchesObject(objectID, variation, vanillaFilter.filterObject, vanillaFilter.filterVariation, tagLookup, databaseBank))
                        matchesAnyWhitelist = true;
                }

                if (!matchesAnyWhitelist && multiFilter.filterObject1 != ObjectID.None)
                {
                    if (MatchesObject(objectID, variation, multiFilter.filterObject1, multiFilter.filterVariation1, tagLookup, databaseBank))
                        matchesAnyWhitelist = true;
                }

                if (!matchesAnyWhitelist && multiFilter.filterObject2 != ObjectID.None)
                {
                    if (MatchesObject(objectID, variation, multiFilter.filterObject2, multiFilter.filterVariation2, tagLookup, databaseBank))
                        matchesAnyWhitelist = true;
                }

                if (!matchesAnyWhitelist)
                    return false;
            }

            if (vanillaFilter.filterType == FilterType.Blacklist && vanillaFilter.filterObject != ObjectID.None)
            {
                if (MatchesObject(objectID, variation, vanillaFilter.filterObject, vanillaFilter.filterVariation, tagLookup, databaseBank))
                    return false;
            }

            if (multiFilter.filterObject3 != ObjectID.None)
            {
                if (MatchesObject(objectID, variation, multiFilter.filterObject3, multiFilter.filterVariation3, tagLookup, databaseBank))
                    return false;
            }

            if (multiFilter.filterObject4 != ObjectID.None)
            {
                if (MatchesObject(objectID, variation, multiFilter.filterObject4, multiFilter.filterVariation4, tagLookup, databaseBank))
                    return false;
            }

            if (multiFilter.filterObject5 != ObjectID.None)
            {
                if (MatchesObject(objectID, variation, multiFilter.filterObject5, multiFilter.filterVariation5, tagLookup, databaseBank))
                    return false;
            }

            return true;
        }

        private static bool MatchesObject(
            ObjectID objectID,
            int variation,
            ObjectID filterObject,
            int filterVariation,
            ComponentLookup<ObjectCategoryTagsCD> tagLookup,
            PugDatabase.DatabaseBankCD databaseBank)
        {
            Entity primaryPrefabEntity = PugDatabase.GetPrimaryPrefabEntity(objectID, databaseBank.databaseBankBlob, 0);
            bool canBeUpgraded = tagLookup.HasComponent(primaryPrefabEntity) &&
                                 ObjectCategoryTagsCD.HasTag(tagLookup[primaryPrefabEntity].tagsBitMask, ObjectCategoryTag.CanBeUpgraded);

            if (canBeUpgraded)
                return objectID == filterObject;
            else
                return objectID == filterObject && variation == filterVariation;
        }
    }
}