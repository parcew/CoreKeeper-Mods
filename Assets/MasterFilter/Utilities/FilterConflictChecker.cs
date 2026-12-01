using Unity.Entities;
using MasterFilter.Persistence;
using MasterFilter.UI;

namespace MasterFilter.Utilities
{
    public static class FilterConflictChecker
    {
        public static bool IsDuplicate(EntityManager em, Entity entity, int slotIndex, ObjectID objectID, int variation)
        {
            var cached = MasterFilterUI.GetCachedMultiFilter(entity);

            if (slotIndex != 0 && cached.filterObject0 != ObjectID.None && cached.filterObject0 == objectID && cached.filterVariation0 == variation)
                return true;

            if (cached.filterObject1 != ObjectID.None && slotIndex != 1 && cached.filterObject1 == objectID && cached.filterVariation1 == variation) return true;
            if (cached.filterObject2 != ObjectID.None && slotIndex != 2 && cached.filterObject2 == objectID && cached.filterVariation2 == variation) return true;
            if (cached.filterObject3 != ObjectID.None && slotIndex != 3 && cached.filterObject3 == objectID && cached.filterVariation3 == variation) return true;
            if (cached.filterObject4 != ObjectID.None && slotIndex != 4 && cached.filterObject4 == objectID && cached.filterVariation4 == variation) return true;
            if (cached.filterObject5 != ObjectID.None && slotIndex != 5 && cached.filterObject5 == objectID && cached.filterVariation5 == variation) return true;

            if (em.HasBuffer<DescriptionBuffer>(entity))
            {
                var buffer = em.GetBuffer<DescriptionBuffer>(entity);
                if (buffer.Length > 0)
                {
                    var bytes = new byte[buffer.Length];
                    for (int i = 0; i < buffer.Length; i++)
                        bytes[i] = buffer[i].Value;

                    if (MultiFilterCodec.TryDecode(bytes, out var data))
                    {
                        if (slotIndex != 0 && data.filterObject0 != ObjectID.None && data.filterObject0 == objectID && data.filterVariation0 == variation) return true;
                        if (slotIndex != 1 && data.filterObject1 == objectID && data.filterVariation1 == variation) return true;
                        if (slotIndex != 2 && data.filterObject2 == objectID && data.filterVariation2 == variation) return true;
                        if (slotIndex != 3 && data.filterObject3 == objectID && data.filterVariation3 == variation) return true;
                        if (slotIndex != 4 && data.filterObject4 == objectID && data.filterVariation4 == variation) return true;
                        if (slotIndex != 5 && data.filterObject5 == objectID && data.filterVariation5 == variation) return true;
                    }
                }
            }

            return false;
        }

        public static bool IsFilterTypeAllowed(EntityManager em, Entity entity, int slotIndex)
        {
            bool isWhitelistSlot = slotIndex <= 2;
            if (isWhitelistSlot)
                return !HasAnyBlacklistActive(em, entity);
            else
                return !HasAnyWhitelistActive(em, entity);
        }

        private static bool HasAnyWhitelistActive(EntityManager em, Entity entity)
        {
            var cached = MasterFilterUI.GetCachedMultiFilter(entity);
            if (cached.filterType0 == FilterType.Whitelist && cached.filterObject0 != ObjectID.None) return true;
            if (cached.filterType1 == FilterType.Whitelist && cached.filterObject1 != ObjectID.None) return true;
            if (cached.filterType2 == FilterType.Whitelist && cached.filterObject2 != ObjectID.None) return true;
            return false;
        }

        private static bool HasAnyBlacklistActive(EntityManager em, Entity entity)
        {
            var cached = MasterFilterUI.GetCachedMultiFilter(entity);
            if (cached.filterType3 == FilterType.Blacklist && cached.filterObject3 != ObjectID.None) return true;
            if (cached.filterType4 == FilterType.Blacklist && cached.filterObject4 != ObjectID.None) return true;
            if (cached.filterType5 == FilterType.Blacklist && cached.filterObject5 != ObjectID.None) return true;
            return false;
        }
    }
}