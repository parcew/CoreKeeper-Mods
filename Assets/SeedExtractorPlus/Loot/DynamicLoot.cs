using PugMod;

namespace SeedExtractorPlus.Loot
{
    public static class DynamicLoot
    {
        public static readonly (ObjectID markerID, (ObjectID id, int weight)[] weightedItems)[] Definitions =
        {
            (API.Authoring.GetObjectID("SeedExtractorPlusCavelingBread"), new (ObjectID, int)[]
            {
                (ObjectID.PetDogEgg, 3),
                (ObjectID.PetSlimeBlobEgg, 3),
                (ObjectID.PetCatEgg, 3),
                (ObjectID.PetBirdEgg, 3),
                (ObjectID.PetWarlockEgg, 3),
                (ObjectID.PetPrinceSlimeBlobEgg, 3),
                (ObjectID.PetElectricEgg, 3),
                (ObjectID.PetMothEgg, 3),
                (ObjectID.PetBunnyEgg, 3),
                (ObjectID.PetMagicEgg, 3),
                (ObjectID.PetPoisonSlimeBlobEgg, 3),
                (ObjectID.PetSlipperySlimeBlobEgg, 3),
                (ObjectID.PetLavaSlimeBlobEgg, 3),
                (ObjectID.PetTardigradeEgg, 3),
                (ObjectID.PetBirdBossEgg, 3),
                (ObjectID.PetFrogEgg, 3),
                (ObjectID.PetMeleeCatEgg, 3),
                (ObjectID.PetCandy, 29),
                (ObjectID.PetCandyRare, 25),
                (ObjectID.PetCandyEpic, 18),
                (ObjectID.ShroomanBruteTrophy, 2),
                (ObjectID.ChineseCoin, 2),
                (ObjectID.CavelingBruteTrophy, 2)
            })
        };

        public static readonly (ObjectID inputID, ObjectID outputID, int amount)[] ExtractableEntries =
        {
            (ObjectID.Fiber, ObjectID.GrubKapokSeed, 2),
            (ObjectID.Wood, ObjectID.RootSeed, 1),
            (ObjectID.CoralWood, ObjectID.CoralRootSeed, 1),
            (ObjectID.GleamWood, ObjectID.GleamRootSeed, 1),
            (ObjectID.CavelingBread, API.Authoring.GetObjectID("SeedExtractorPlusCavelingBread"), 1)
        };
    }
}