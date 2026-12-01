using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Collections;
using PugMod;
using TreasureNet.Blobs;

namespace TreasureNet.Loot
{
    public static class LootTableTreasure
    {
        private static BlobAssetReference<LootTableBlob> s_CurrentBlob;
        private static readonly List<LootItem> s_TempItems = new();

        public static BlobAssetReference<LootTableBlob> CurrentBlob => s_CurrentBlob;

        public static void Initialize()
        {
            if (s_CurrentBlob.IsCreated)
                s_CurrentBlob.Dispose();

            s_TempItems.Clear();
            s_TempItems.AddRange(GetPermanentItems());

            using var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<LootTableBlob>();

            int count = s_TempItems.Count;
            var itemsArray = builder.Allocate(ref root.items, count);
            var cumulativeWeightsArray = builder.Allocate(ref root.cumulativeWeights, count);

            int cumulative = 0;
            for (int i = 0; i < count; i++)
            {
                itemsArray[i] = s_TempItems[i];
                cumulative += s_TempItems[i].weight;
                cumulativeWeightsArray[i] = cumulative;
            }
            root.totalWeight = cumulative;

            s_CurrentBlob = builder.CreateBlobAssetReference<LootTableBlob>(Allocator.Persistent);
        }

        public static bool TryGetRandomLoot(ref RandomCD random, out LootItem result)
        {
            return TryGetRandomLoot(s_CurrentBlob, ref random, out result);
        }

        public static bool TryGetRandomLoot(in BlobAssetReference<LootTableBlob> blob, ref RandomCD random, out LootItem result)
        {
            result = default;

            if (!blob.IsCreated)
                return false;

            ref var b = ref blob.Value;
            if (b.items.Length == 0 || b.totalWeight <= 0)
                return false;

            int roll = random.Value.NextInt(b.totalWeight);

            int low = 0;
            int high = b.cumulativeWeights.Length - 1;
            int index = high;

            while (low <= high)
            {
                int mid = (low + high) / 2;
                if (b.cumulativeWeights[mid] > roll)
                {
                    index = mid;
                    high = mid - 1;
                }
                else
                {
                    low = mid + 1;
                }
            }

            if (index >= b.items.Length)
                index = b.items.Length - 1;

            result = b.items[index];
            return true;
        }

        public static void Shutdown()
        {
            if (s_CurrentBlob.IsCreated)
                s_CurrentBlob.Dispose();
        }

        private static List<LootItem> GetPermanentItems()
        {
            return new List<LootItem>
            {
                // Rare collectibles
                new LootItem { id = ObjectID.ContributorItem0, minAmount = 1, maxAmount = 1, weight = 1 }, 
                new LootItem { id = ObjectID.ContributorItem1, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.SkeletonPedestal,   minAmount = 1, maxAmount = 1, weight = 1 },

                // Joke items
                new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },

                // Portals
                new LootItem { id = ObjectID.AFPortal, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.Portal, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.WayPoint, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.RecallIdol, minAmount = 1, maxAmount = 1, weight = 4 },

                // Curious items
                new LootItem { id = ObjectID.SignSkull, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.AFVendingMachine, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.SignYellowWarning, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.SignRedWarning, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.SignBrute, minAmount = 1, maxAmount = 1, weight = 4 },

                // Chests
                new LootItem { id = ObjectID.GhormChest, minAmount = 1, maxAmount = 1, weight = 5 },
                new LootItem { id = ObjectID.GlurchChest, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.IvyChest, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.MorphaChest, minAmount = 1, maxAmount = 1, weight = 1 }, 
                new LootItem { id = ObjectID.HivemotherChest, minAmount = 1, maxAmount = 1, weight = 1 }, 
                new LootItem { id = ObjectID.KingSlimeChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.MalugazChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.AtlantianWormChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.CoreCommanderChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.WallBossChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.GiantCicadaChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.RobotBossChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.HydraBossVoidChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.HivemotherHalloweenChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.LavaSlimeBossChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.HydraBossNatureChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.HydraBossSeaChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.HydraBossDesertChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.UnlockedPrinceChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.UnlockedQueenChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.UnlockedKingChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.ScarabBossChest, minAmount = 1, maxAmount = 1, weight = 1 },
                new LootItem { id = ObjectID.BirdBossChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.OmorothBossChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.PassageChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.AlienChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.InventoryLavaChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.InventoryDesertBiomeChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.InventorySeaBiomeChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.InventoryMoldDungeonChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.InventoryAncientChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.InventoryLarvaHiveChest, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.InventoryExcavationBiomeChest, minAmount = 1, maxAmount = 1, weight = 5 },

                // Backpacks and bags
                new LootItem { id = ObjectID.JuteBag, minAmount = 1, maxAmount = 1, weight = 5 },
                new LootItem { id = ObjectID.CaveBag, minAmount = 1, maxAmount = 1, weight = 5 }, 
                new LootItem { id = ObjectID.ExplorerBackpack, minAmount = 1, maxAmount = 1, weight = 5 },
                new LootItem { id = ObjectID.GhormsStomachBag, minAmount = 1, maxAmount = 1, weight = 4 },
                new LootItem { id = ObjectID.ScarletShellBackpack, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.OctarineBackpack, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.ScholarBag, minAmount = 1, maxAmount = 1, weight = 2 },

                // Large pouches
                new LootItem { id = ObjectID.LargeOreAndBlockPouch, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.LargeSeedAndCropsPouch, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.LargeValuablePouch, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.LargeCritterPouch, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.LargePotionPouch, minAmount = 1, maxAmount = 1, weight = 2 },

                // Beach clothing
                new LootItem { id = ObjectID.TowelBreastArmor, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BikiniBreastArmorRed, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BikiniBreastArmorGreen, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BikiniBreastArmorBlue, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.SunglassesHelm, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.SwimingPantsArmorRed, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.SwimingPantsArmorGreen, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.SwimingPantsArmorBlue, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BikiniPantsArmorRed, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BikiniPantsArmorGreen, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BikiniPantsArmorBlue, minAmount = 1, maxAmount = 1, weight = 3 },

                // Useful accessories
                new LootItem { id = ObjectID.Lantern, minAmount = 1, maxAmount = 1, weight = 5 },
                new LootItem { id = ObjectID.SwiftFeather, minAmount = 1, maxAmount = 1, weight = 5 },
                new LootItem { id = ObjectID.GrapplingHook, minAmount = 1, maxAmount = 1, weight = 5 },
                new LootItem { id = ObjectID.AzeosSwiftFeather, minAmount = 1, maxAmount = 1, weight = 4 },
                new LootItem { id = ObjectID.RiftLensOffhand, minAmount = 1, maxAmount = 1, weight = 4 },
                new LootItem { id = ObjectID.StrongGrapplingHook, minAmount = 1, maxAmount = 1, weight = 4 },

                // Baits
                new LootItem { id = ObjectID.BaitFishBitesFaster, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BaitIncreasedChanceToGetFish, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BaitIncreasedChanceToGetFishLoot, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BaitFishStartsCloserToBeReeledIn, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BaitFishBitesFasterAndIncreasedChanceToGetFish, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BaitFishBitesFasterAndStartsCloserToBeReeledIn, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.BaitIncreaseChanceOfHigherRarityFish, minAmount = 1, maxAmount = 1, weight = 3 },

                // Basic materials and resources
                new LootItem { id = ObjectID.Wool, minAmount = 1, maxAmount = 5, weight = 5 },
                new LootItem { id = ObjectID.NatureGemstone, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.SeaGemstone, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.DesertGemstone, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.Plank, minAmount = 1, maxAmount = 1, weight = 5 }, 
                new LootItem { id = ObjectID.CoralPlank, minAmount = 1, maxAmount = 1, weight = 5 }, 
                new LootItem { id = ObjectID.GleamWoodPlank, minAmount = 1, maxAmount = 1, weight = 5 }, 
                new LootItem { id = ObjectID.MechanicalPart, minAmount = 1, maxAmount = 5, weight = 5 }, 
                new LootItem { id = ObjectID.AncientGemstone, minAmount = 1, maxAmount = 5, weight = 5 }, 

                // Food and rations
                new LootItem { id = ObjectID.FoodRation, minAmount = 1, maxAmount = 2, weight = 4 }, 
                new LootItem { id = ObjectID.CavelingBread, minAmount = 1, maxAmount = 2, weight = 4 }, 
                new LootItem { id = ObjectID.CavelingCrunch, minAmount = 1, maxAmount = 1, weight = 4 }, 

                // Potions
                new LootItem { id = ObjectID.HealingPotion, minAmount = 1, maxAmount = 3, weight = 4 }, 
                new LootItem { id = ObjectID.GreaterHealingPotion, minAmount = 1, maxAmount = 2, weight = 2 }, 
                new LootItem { id = ObjectID.GreaterManaPotion, minAmount = 1, maxAmount = 2, weight = 2 }, 
                new LootItem { id = ObjectID.ManaPotion, minAmount = 1, maxAmount = 3, weight = 4 }, 

                // Eggs
                new LootItem { id = ObjectID.PetDogEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetCatEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetBunnyEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetBirdEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetMothEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetTardigradeEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetMagicEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetElectricEgg, minAmount = 1, maxAmount = 1, weight = 4 }, 
                new LootItem { id = ObjectID.PetWarlockEgg, minAmount = 1, maxAmount = 1, weight = 4 },
                new LootItem { id = ObjectID.PetBirdBossEgg, minAmount = 1, maxAmount = 1, weight = 4 },
                new LootItem { id = ObjectID.PetFrogEgg, minAmount = 1, maxAmount = 1, weight = 4 },
                new LootItem { id = ObjectID.PetFrogEgg, minAmount = 1, maxAmount = 1, weight = 4 },

                // Coins
                new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 5 }, 

                //Jewelry
                new LootItem { id = ObjectID.TowerShellNecklace, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.AncientGemNecklace, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.OceanHeartNecklace, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.AncientGemRing, minAmount = 1, maxAmount = 1, weight = 2 },

                // Oracle cards
                new LootItem { id = ObjectID.OracleCardGem, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.OracleCardCore, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.OracleCardFlower, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.OracleCardScholar, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.OracleCardCity, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.OracleCardLeader, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.OracleCardAzeos, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.OracleCardOmoroth, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.OracleCardRaAkar, minAmount = 1, maxAmount = 1, weight = 2 }, 

                // Figurines
                new LootItem { id = ObjectID.ClayWormTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.CavelingMummyTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.CicadaNymphTrophy, minAmount = 1, maxAmount = 1, weight = 2 },
                new LootItem { id = ObjectID.GoldenBombScarabTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.ShroomanBruteTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.BigLarvaTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.HiveBigLarvaTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.PurpleSlimeTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.MoldTentacleTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.BlueSlimeTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.GolemTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.LavaSlimeTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.NilipedeTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.CoreTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.CicadaNatureTrophy, minAmount = 1, maxAmount = 1, weight = 2 }, 
                new LootItem { id = ObjectID.VoidLarvaCocoonTrophy, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.VoidLarvaTrophy, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.VoidCavelingBruteTrophy, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.VoidCavelingMinerTrophy, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.VoidCavelingShamanTrophy, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.RobotMinerTrophy, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.RobotPatrollerTrophy, minAmount = 1, maxAmount = 1, weight = 3 }, 
                new LootItem { id = ObjectID.RobotSwarmerTrophy, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.WinglingTrophy, minAmount = 1, maxAmount = 1, weight = 3 },
                new LootItem { id = ObjectID.SerpentTrophy, minAmount = 1, maxAmount = 1, weight = 3 }
            };
        }
    }
}