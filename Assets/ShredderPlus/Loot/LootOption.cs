namespace ShredderPlus.Loot
{
    public struct LootOption
    {
        public ObjectID objectID;
        public int minAmount;
        public int maxAmount;
        public int? variation;
        public bool useMaxDurability;
        public float weight;
    }
}