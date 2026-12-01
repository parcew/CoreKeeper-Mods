using UnityEngine;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using SeedExtractorPlus.Loot;

namespace SeedExtractorPlus.Modifiers
{
    internal static class ExtractablePrefabModifier
    {
        private static NativeHashMap<int, ExtractConfig> extractMap;

        private struct ExtractConfig
        {
            public ObjectID output;
            public int amount;
        }

        static ExtractablePrefabModifier()
        {
            var entries = DynamicLoot.ExtractableEntries;
            extractMap = new NativeHashMap<int, ExtractConfig>(entries.Length, Allocator.Persistent);

            for (int i = 0; i < entries.Length; i++)
            {
                var (input, output, amount) = entries[i];
                extractMap.Add((int)input, new ExtractConfig { output = output, amount = amount });
            }
        }

        internal static void Dispose()
        {
            if (extractMap.IsCreated) extractMap.Dispose();
        }

        internal static void ModifyPrefab(Entity entity, GameObject authoringData, EntityManager entityManager)
        {
            if (!authoringData.TryGetComponent(out IEntityMonoBehaviourData data)) return;

            var objectId = data.ObjectInfo.objectID;

            if (!extractMap.TryGetValue((int)objectId, out var config)) return;

            if (!TryBuildExtractable(config.output, config.amount, out var extractable)) return;

            AddTag(entity, entityManager);
            SetExtractable(entity, entityManager, extractable);
        }

        private static void AddTag(Entity entity, EntityManager em)
        {
            if (!em.HasComponent<ObjectCategoryTagsCD>(entity))
                em.AddComponent<ObjectCategoryTagsCD>(entity);

            var tags = em.GetComponentData<ObjectCategoryTagsCD>(entity);
            tags.tagsBitMask |= 1UL << (int)ObjectCategoryTag.SeedExtractable;
            em.SetComponentData(entity, tags);
        }

        private static void SetExtractable(Entity entity, EntityManager em, ExtractableCD data)
        {
            if (!em.HasComponent<ExtractableCD>(entity))
                em.AddComponent<ExtractableCD>(entity);

            em.SetComponentData(entity, data);
        }

        private static bool TryBuildExtractable(ObjectID outputId, int amount, out ExtractableCD result)
        {
            result = default;

            if (!TryCreateData(out var dataBlob)) return false;

            if (!TryCreateOutput(outputId, amount, out var outputBlob))
            {
                if (dataBlob.IsCreated) dataBlob.Dispose();
                return false;
            }

            result = new ExtractableCD
            {
                extractableData = dataBlob,
                extractedObjectOutputArray = outputBlob
            };

            return true;
        }

        private static bool TryCreateData(out BlobAssetReference<ExtractableData> blob)
        {
            blob = default;
            var builder = new BlobBuilder(Allocator.Temp);
            try
            {
                ref var data = ref builder.ConstructRoot<ExtractableData>();
                data.extractableType = ExtractableType.SpecificObject;
                data.craftingTimeOverride = 0;
                blob = builder.CreateBlobAssetReference<ExtractableData>(Allocator.Persistent);
                return true;
            }
            finally { builder.Dispose(); }
        }

        private static bool TryCreateOutput(ObjectID id, int amount, out BlobAssetReference<BlobArray<ExtractedObjectOutputElementData>> blob)
        {
            blob = default;
            var builder = new BlobBuilder(Allocator.Temp);
            try
            {
                ref var root = ref builder.ConstructRoot<BlobArray<ExtractedObjectOutputElementData>>();
                var arr = builder.Allocate(ref root, 1);
                arr[0] = new ExtractedObjectOutputElementData
                {
                    objectID = id,
                    variation = 0,
                    minMaxRandomAmountOverride = new float2(amount, amount)
                };
                blob = builder.CreateBlobAssetReference<BlobArray<ExtractedObjectOutputElementData>>(Allocator.Persistent);
                return true;
            }
            finally { builder.Dispose(); }
        }
    }
}