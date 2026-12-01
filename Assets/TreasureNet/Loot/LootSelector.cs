namespace TreasureNet.Loot
{
    public enum FishingLootType { Fish, NormalLoot, Kelp, Treasure, Valuable }

    public static class LootSelector
    {
        public static FishingLootType RollLootType(float roll, bool fish, bool normal, bool kelp, bool treasure)
        {
            const float fishWeight = 37.5f;
            const float normalWeight = 37.5f;
            const float kelpWeight = 10f;
            const float treasureWeight = 15f;
            const float treasureSoloCap = 0.60f;

            int activeCount = (fish ? 1 : 0) + (normal ? 1 : 0) + (kelp ? 1 : 0) + (treasure ? 1 : 0);

            if (activeCount == 1)
            {
                if (treasure) return roll < treasureSoloCap ? FishingLootType.Treasure : FishingLootType.Valuable;
                if (fish) return FishingLootType.Fish;
                if (normal) return FishingLootType.NormalLoot;
                if (kelp) return FishingLootType.Kelp;
            }

            if (activeCount == 2 && kelp && treasure)
            {
                if (roll < 0.7f) return FishingLootType.Kelp;
                return roll < 0.7f + 0.3f * treasureSoloCap ? FishingLootType.Treasure : FishingLootType.Valuable;
            }

            float totalWeight = 0f;
            if (fish) totalWeight += fishWeight;
            if (normal) totalWeight += normalWeight;
            if (kelp) totalWeight += kelpWeight;
            if (treasure) totalWeight += treasureWeight;

            if (totalWeight <= 0f) return FishingLootType.Fish;

            float scaled = roll * totalWeight;
            float cumulative = 0f;
            FishingLootType lastActive = FishingLootType.Fish;

            if (fish) { cumulative += fishWeight; lastActive = FishingLootType.Fish; if (scaled < cumulative) return FishingLootType.Fish; }
            if (normal) { cumulative += normalWeight; lastActive = FishingLootType.NormalLoot; if (scaled < cumulative) return FishingLootType.NormalLoot; }
            if (kelp) { cumulative += kelpWeight; lastActive = FishingLootType.Kelp; if (scaled < cumulative) return FishingLootType.Kelp; }
            if (treasure)
            {
                lastActive = FishingLootType.Treasure;
                float segmentStart = cumulative;
                cumulative += treasureWeight;
                if (scaled < cumulative)
                {
                    float localRoll = (scaled - segmentStart) / treasureWeight;
                    return localRoll < treasureSoloCap ? FishingLootType.Treasure : FishingLootType.Valuable;
                }
            }

            return lastActive;
        }
    }
}