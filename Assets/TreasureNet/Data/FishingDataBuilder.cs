using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Inventory;
using TreasureNet.Loot;
using TreasureNet.Blobs;

namespace TreasureNet.Data
{
    internal static class FishingDataBuilder
    {
        internal static NativeArray<int> BuildFishExclusionList(
            BlobAssetReference<PugDatabase.PugDatabaseBank> database,
            EntityManager entityManager)
        {
            var tempList = new NativeList<int>(Allocator.Temp);
            ref var bank = ref database.Value;
            ref var infos = ref bank.objectInfos;

            for (int i = 0; i < infos.Length; i++)
            {
                ref var info = ref infos[i];
                if (info.prefabEntities.Length == 0) continue;
                Entity prefab = info.prefabEntities[0];

                if (entityManager.HasComponent<CookingIngredientCD>(prefab))
                {
                    var ingredient = entityManager.GetComponentData<CookingIngredientCD>(prefab);
                    if (ingredient.ingredientType == IngredientType.Fish)
                        tempList.Add((int)info.objectID);
                }
            }

            tempList.Sort();
            var result = new NativeArray<int>(tempList.Length, Allocator.Persistent);
            result.CopyFrom(tempList.AsArray());
            tempList.Dispose();
            return result;
        }

        internal static BlobAssetReference<LootTableBlob> BuildValuableBlob(
            BlobAssetReference<PugDatabase.PugDatabaseBank> database,
            EntityManager entityManager)
        {
            var valuableList = new NativeList<ObjectID>(Allocator.Temp);
            ref var bank = ref database.Value;
            ref var infos = ref bank.objectInfos;

            for (int i = 0; i < infos.Length; i++)
            {
                ref var info = ref infos[i];
                if (info.prefabEntities.Length == 0) continue;
                Entity prefab = info.prefabEntities[0];

                if (entityManager.HasComponent<ObjectCategoryTagsCD>(prefab))
                {
                    var tags = entityManager.GetComponentData<ObjectCategoryTagsCD>(prefab);
                    if (ObjectCategoryTagsCD.HasTag(tags.tagsBitMask, ObjectCategoryTag.Valuable))
                        valuableList.Add(info.objectID);
                }
            }

            if (valuableList.Length == 0)
            {
                valuableList.Dispose();
                return BlobAssetReference<LootTableBlob>.Null;
            }

            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<LootTableBlob>();
            var items = builder.Allocate(ref root.items, valuableList.Length);
            var cumul = builder.Allocate(ref root.cumulativeWeights, valuableList.Length);
            int total = 0;

            for (int i = 0; i < valuableList.Length; i++)
            {
                items[i] = new LootItem { id = valuableList[i], weight = 1, minAmount = 1, maxAmount = 1 };
                total += 1;
                cumul[i] = total;
            }
            root.totalWeight = total;

            var result = builder.CreateBlobAssetReference<LootTableBlob>(Allocator.Persistent);
            builder.Dispose();
            valuableList.Dispose();
            return result;
        }

        internal static BlobAssetReference<LootTableBlob> BuildSeasonBlob(Season season)
        {
            var items = LootTableSeason.GetSeasonalItems(season);
            if (items == null || items.Length == 0) return BlobAssetReference<LootTableBlob>.Null;

            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<LootTableBlob>();
            var blobItems = builder.Allocate(ref root.items, items.Length);
            var cumul = builder.Allocate(ref root.cumulativeWeights, items.Length);
            int total = 0;
            for (int i = 0; i < items.Length; i++)
            {
                blobItems[i] = items[i];
                total += items[i].weight;
                cumul[i] = total;
            }
            root.totalWeight = total;
            var result = builder.CreateBlobAssetReference<LootTableBlob>(Allocator.Persistent);
            builder.Dispose();
            return result;
        }
    }
}