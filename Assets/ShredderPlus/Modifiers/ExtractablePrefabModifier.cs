using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using ShredderPlus.Loot;

namespace ShredderPlus.Modifiers
{
    internal static class ExtractablePrefabModifier
    {
        private static Dictionary<ObjectID, BlobAssetReference<ExtractableData>> dataBlobCache = new Dictionary<ObjectID, BlobAssetReference<ExtractableData>>();
        private static Dictionary<ObjectID, BlobAssetReference<BlobArray<ExtractedObjectOutputElementData>>> outputBlobCache = new Dictionary<ObjectID, BlobAssetReference<BlobArray<ExtractedObjectOutputElementData>>>();

        internal static void ModifyPrefab(Entity entity, GameObject authoring, EntityManager em)
        {
            ShredderPlusMod.EnsureLootInitialized();

            if (!authoring.TryGetComponent(out IEntityMonoBehaviourData data)) return;
            ObjectID id = data.ObjectInfo.objectID;

            if (!LootSalvaged.TryGetOutputs(id, out var outputs)) return;

            if (!em.HasComponent<ObjectCategoryTagsCD>(entity))
                em.AddComponent<ObjectCategoryTagsCD>(entity);
            var tags = em.GetComponentData<ObjectCategoryTagsCD>(entity);
            tags.tagsBitMask |= 1UL << (int)ObjectCategoryTag.CanBeSalvaged;
            em.SetComponentData(entity, tags);

            if (!dataBlobCache.TryGetValue(id, out var dataBlob))
            {
                CreateDataBlob(out dataBlob);
                dataBlobCache[id] = dataBlob;
            }
            if (!outputBlobCache.TryGetValue(id, out var outputBlob))
            {
                CreateOutputBlob(outputs, out outputBlob);
                outputBlobCache[id] = outputBlob;
            }

            if (!em.HasComponent<ExtractableCD>(entity))
                em.AddComponent<ExtractableCD>(entity);

            em.SetComponentData(entity, new ExtractableCD
            {
                extractableData = dataBlob,
                extractedObjectOutputArray = outputBlob
            });
        }

        private static void CreateDataBlob(out BlobAssetReference<ExtractableData> blob)
        {
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<ExtractableData>();
            root.extractableType = ExtractableType.SpecificObject;
            root.craftingTimeOverride = 0;
            blob = builder.CreateBlobAssetReference<ExtractableData>(Allocator.Persistent);
            builder.Dispose();
        }

        private static void CreateOutputBlob(LootSalvaged.OutputInfo[] outputs, out BlobAssetReference<BlobArray<ExtractedObjectOutputElementData>> blob)
        {
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<BlobArray<ExtractedObjectOutputElementData>>();
            var arr = builder.Allocate(ref root, outputs.Length);
            for (int i = 0; i < outputs.Length; i++)
            {
                arr[i] = new ExtractedObjectOutputElementData
                {
                    objectID = outputs[i].objectID,
                    variation = outputs[i].variation ?? 0,
                    minMaxRandomAmountOverride = new float2(outputs[i].minAmount, outputs[i].maxAmount)
                };
            }
            blob = builder.CreateBlobAssetReference<BlobArray<ExtractedObjectOutputElementData>>(Allocator.Persistent);
            builder.Dispose();
        }

        internal static void Dispose()
        {
            foreach (var kvp in dataBlobCache)
                if (kvp.Value.IsCreated) kvp.Value.Dispose();
            dataBlobCache.Clear();

            foreach (var kvp in outputBlobCache)
                if (kvp.Value.IsCreated) kvp.Value.Dispose();
            outputBlobCache.Clear();
        }
    }
}