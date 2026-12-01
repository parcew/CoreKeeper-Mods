using Unity.Entities;

namespace SeedExtractorPlus.Blobs
{
    public struct WeightedLootEntry
    {
        public int ObjectID;
    }

    public struct WeightedLootBlob
    {
        public int TotalWeight;
        public BlobArray<int> CumulativeWeights;
        public BlobArray<WeightedLootEntry> Entries;
    }
}