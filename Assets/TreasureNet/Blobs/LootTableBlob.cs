using Unity.Entities;
using TreasureNet.Loot;

namespace TreasureNet.Blobs
{
    public struct LootTableBlob
    {
        public BlobArray<LootItem> items;
        public BlobArray<int> cumulativeWeights;
        public int totalWeight;
    }
}