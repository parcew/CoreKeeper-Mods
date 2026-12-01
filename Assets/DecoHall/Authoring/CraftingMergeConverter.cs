using Unity.Mathematics;
using UnityEngine;
using Pug.Conversion;
using PugMod;

namespace DecoHall.Authoring
{
    public class CraftingMergeConverter : SingleAuthoringComponentConverter<CraftingMergeAuthoring>
    {
        protected override void Convert(CraftingMergeAuthoring authoring)
        {
            if (authoring.includedBuildings.Count == 0) return;

            var mainCrafting = authoring.GetComponent<CraftingAuthoring>();
            var mainObjectAuth = authoring.GetComponent<ObjectAuthoring>();
            if (mainCrafting == null || mainObjectAuth == null) return;

            ObjectID mainObjectID = API.Authoring.GetObjectID(mainObjectAuth.objectName);
            if (mainObjectID == ObjectID.None) return;

            EnsureHasBuffer<IncludedCraftingBuildingsBuffer>();
            AddToBuffer(new IncludedCraftingBuildingsBuffer
            {
                objectID = mainObjectID,
                amountOfCraftingOptions = mainCrafting.canCraftObjects.Count
            });

            EnsureHasBuffer<CanCraftObjectsBuffer>();

            foreach (GameObject otherPrefab in authoring.includedBuildings)
            {
                if (otherPrefab == null) continue;

                ObjectAuthoring otherAuth = otherPrefab.GetComponent<ObjectAuthoring>();
                CraftingAuthoring otherCrafting = otherPrefab.GetComponent<CraftingAuthoring>();

                if (otherAuth == null || otherCrafting == null) continue;

                ObjectID foreignObjectID = API.Authoring.GetObjectID(otherAuth.objectName);

                if (foreignObjectID == ObjectID.None) continue;
                if (foreignObjectID == mainObjectID) continue;

                AddToBuffer(new IncludedCraftingBuildingsBuffer
                {
                    objectID = foreignObjectID,
                    amountOfCraftingOptions = otherCrafting.canCraftObjects.Count
                });

                foreach (var recipe in otherCrafting.canCraftObjects)
                {
                    ObjectID recipeObjectID = recipe.objectID;

                    if (recipeObjectID == ObjectID.None && !string.IsNullOrEmpty(recipe.moddedObjectID))
                    {
                        ObjectID resolvedID = API.Authoring.GetObjectID(recipe.moddedObjectID);
                        if (resolvedID != ObjectID.None)
                        {
                            recipeObjectID = resolvedID;
                        }
                    }

                    AddToBuffer(new CanCraftObjectsBuffer
                    {
                        objectID = recipeObjectID,
                        amount = math.max(1, recipe.amount),
                        entityAmountToConsume = recipe.craftingConsumesEntityAmount ? recipe.entityAmountToConsume : 0,
                        allowCraftingNone = recipe.allowCraftingNone,
                        craftingTimeOverride = recipe.craftingTime
                    });
                }
            }
        }
    }
}