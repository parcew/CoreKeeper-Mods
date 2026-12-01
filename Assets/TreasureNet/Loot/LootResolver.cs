using Unity.Entities;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using TreasureNet.Blobs;

namespace TreasureNet.Loot
{
    [BurstCompile]
    internal static class LootResolver
    {
        internal const float FishWeight = 37.5f;
        internal const float NormalWeight = 37.5f;
        internal const float KelpWeight = 10f;
        internal const float TreasureWeight = 15f;
        internal const float TreasureSoloCap = 0.60f;

        [BurstCompile]
        internal static int RollLootType(float roll, bool fish, bool normal, bool kelp, bool treasure)
        {
            int activeCount = 0;
            if (fish) activeCount++;
            if (normal) activeCount++;
            if (kelp) activeCount++;
            if (treasure) activeCount++;

            if (activeCount == 1)
            {
                if (treasure) return roll < TreasureSoloCap ? 3 : 4;
                if (fish) return 0;
                if (normal) return 1;
                if (kelp) return 2;
            }

            if (activeCount == 2 && kelp && treasure)
            {
                if (roll < 0.7f) return 2;
                return roll < 0.7f + 0.3f * TreasureSoloCap ? 3 : 4;
            }

            float totalWeight = 0f;
            if (fish) totalWeight += FishWeight;
            if (normal) totalWeight += NormalWeight;
            if (kelp) totalWeight += KelpWeight;
            if (treasure) totalWeight += TreasureWeight;
            if (totalWeight <= 0f) return 0;

            float scaled = roll * totalWeight;
            float cumulative = 0f;
            if (fish) { cumulative += FishWeight; if (scaled < cumulative) return 0; }
            if (normal) { cumulative += NormalWeight; if (scaled < cumulative) return 1; }
            if (kelp) { cumulative += KelpWeight; if (scaled < cumulative) return 2; }
            if (treasure)
            {
                float segStart = cumulative;
                cumulative += TreasureWeight;
                if (scaled < cumulative)
                {
                    float local = (scaled - segStart) / TreasureWeight;
                    return local < TreasureSoloCap ? 3 : 4;
                }
            }

            return 0;
        }

        [BurstCompile]
        internal static bool TryPickFromBlob(in BlobAssetReference<LootTableBlob> blob, ref Random random, out LootItem item)
        {
            item = default;
            if (!blob.IsCreated) return false;
            ref var b = ref blob.Value;
            if (b.totalWeight <= 0 || b.items.Length == 0) return false;

            int roll = random.NextInt(b.totalWeight);
            int low = 0, high = b.cumulativeWeights.Length - 1, idx = high;
            while (low <= high)
            {
                int mid = (low + high) >> 1;
                if (b.cumulativeWeights[mid] > roll)
                {
                    idx = mid;
                    high = mid - 1;
                }
                else low = mid + 1;
            }
            item = b.items[idx];
            return true;
        }

        [BurstCompile]
        internal static bool TryPickNormalLoot(
            in BlobAssetReference<LootTableBankBlob> bankBlob,
            LootTableID tableId,
            ref Random random,
            in NativeArray<int> fishIds,
            out ObjectID itemId,
            out int amount)
        {
            itemId = ObjectID.None;
            amount = 1;

            if (!bankBlob.IsCreated) return false;

            int tableIdx = -1;
            for (int i = 0; i < bankBlob.Value.lootTables.Length; i++)
            {
                if (bankBlob.Value.lootTables[i].lootTableID == tableId)
                {
                    tableIdx = i;
                    break;
                }
            }
            if (tableIdx == -1) return false;

            ref var table = ref bankBlob.Value.lootTables[tableIdx];
            ref var items = ref table.lootTable;

            float validWeight = 0f;
            for (int i = 0; i < items.Length; i++)
            {
                if (fishIds.BinarySearch((int)items[i].objectID) < 0)
                    validWeight += items[i].weight;
            }

            if (validWeight <= 0f) return false;

            float roll = random.NextFloat(validWeight);
            float cumulative = 0f;
            for (int i = 0; i < items.Length; i++)
            {
                if (fishIds.BinarySearch((int)items[i].objectID) >= 0) continue;

                cumulative += items[i].weight;
                if (roll < cumulative)
                {
                    itemId = items[i].objectID;
                    amount = random.NextInt(items[i].amount.min, items[i].amount.max + 1);
                    return true;
                }
            }

            return false;
        }

        [BurstCompile]
        internal static int GetAmountForLoot(ObjectID id, int rolledAmount, in BlobAssetReference<PugDatabase.PugDatabaseBank> dbBank)
        {
            ref var info = ref PugDatabase.GetEntityObjectInfo(id, dbBank, 0);
            if (info.isStackable)
                return rolledAmount;
            return info.initialAmount;
        }
    }
}