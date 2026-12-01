using System.Collections.Generic;
using Unity.Entities;
using PugMod;

namespace ShredderPlus.Loot
{
    public static class LootSalvaged
    {
        public struct OutputInfo
        {
            public ObjectID objectID;
            public int minAmount;
            public int maxAmount;
            public int? variation;
            public bool useMaxDurability;
        }

        private static readonly Dictionary<ObjectID, OutputInfo[]> Recipes = new Dictionary<ObjectID, OutputInfo[]>();

        private static readonly Dictionary<ObjectID, OutputInfo[]> ManualRecipes = new Dictionary<ObjectID, OutputInfo[]>
        {
            {
                ObjectID.CicadaBurrow,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusCicadaBurrow"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.Geode,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 2, maxAmount = 5 },
                    new OutputInfo { objectID = ObjectID.JuteBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.Lantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.CopperBar, minAmount = 5, maxAmount = 25 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 100, maxAmount = 100 },
                    new OutputInfo { objectID = ObjectID.HuntingSpear, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 5 },
                }
            },
            {
                ObjectID.GoldenStarfish,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 2, maxAmount = 5 },
                    new OutputInfo { objectID = ObjectID.JuteBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.Lantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.CopperBar, minAmount = 5, maxAmount = 25 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 100, maxAmount = 100 },
                    new OutputInfo { objectID = ObjectID.HuntingSpear, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 5 },
                }
            },
             {
                ObjectID.GrubKnot,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 2, maxAmount = 5 },
                    new OutputInfo { objectID = ObjectID.CaveBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.Lantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.WoodSpikeTrap, minAmount = 12, maxAmount = 40 },
                    new OutputInfo { objectID = ObjectID.TinBar, minAmount = 5, maxAmount = 30 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 200, maxAmount = 200 },
                    new OutputInfo { objectID = ObjectID.SwiftFeather, minAmount = 1, maxAmount = 1},
                    new OutputInfo { objectID = ObjectID.FlintlockMusket, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                }
            },
             {
                ObjectID.ParasiteFossil,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 2, maxAmount = 5 },
                    new OutputInfo { objectID = ObjectID.CaveBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.Lantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.WoodSpikeTrap, minAmount = 12, maxAmount = 40 },
                    new OutputInfo { objectID = ObjectID.TinBar, minAmount = 5, maxAmount = 30 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 200, maxAmount = 200 },
                    new OutputInfo { objectID = ObjectID.SwiftFeather, minAmount = 1, maxAmount = 1},
                    new OutputInfo { objectID = ObjectID.FlintlockMusket, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                }
            },
            {
                ObjectID.BrokenCoreIdol,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 2, maxAmount = 5 },
                    new OutputInfo { objectID = ObjectID.ExplorerBackpack, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.Lantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.ShamanBossCrystalShard, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.IronBar, minAmount = 10, maxAmount = 40 },
                    new OutputInfo { objectID = ObjectID.GoldBar, minAmount = 10, maxAmount = 25 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 300, maxAmount = 300 },
                    new OutputInfo { objectID = ObjectID.RiftLensOffhand, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.ArcaneStaff, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                }
            },
            {
                ObjectID.AdderStone,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 2, maxAmount = 5 },
                    new OutputInfo { objectID = ObjectID.ExplorerBackpack, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.Lantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.ShamanBossCrystalShard, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.IronBar, minAmount = 10, maxAmount = 40 },
                    new OutputInfo { objectID = ObjectID.GoldBar, minAmount = 10, maxAmount = 25 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 300, maxAmount = 300 },
                    new OutputInfo { objectID = ObjectID.RiftLensOffhand, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.ArcaneStaff, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                }
            },
            {
                ObjectID.FeatherFishScale,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.ScarletShellBackpack, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.OrbLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 3, maxAmount = 7 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 3, maxAmount = 7 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 3, maxAmount = 7 },
                    new OutputInfo { objectID = ObjectID.AncientFeather, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.ScarletBar, minAmount = 15, maxAmount = 55 },
                    new OutputInfo { objectID = ObjectID.Wool, minAmount = 7, maxAmount = 17 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 500, maxAmount = 500 },
                    new OutputInfo { objectID = ObjectID.AzeosSwiftFeather, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.ScarletCrossbow, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                }
            },
            {
                ObjectID.MoldShell,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.HealingPotion, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.ScarletShellBackpack, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.OrbLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 3, maxAmount = 7 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 3, maxAmount = 7 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 3, maxAmount = 7 },
                    new OutputInfo { objectID = ObjectID.AncientFeather, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.ScarletBar, minAmount = 15, maxAmount = 55 },
                    new OutputInfo { objectID = ObjectID.Wool, minAmount = 7, maxAmount = 17 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 500, maxAmount = 500 },
                    new OutputInfo { objectID = ObjectID.AzeosSwiftFeather, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.ScarletCrossbow, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                }
            },
            {
                ObjectID.BubblePearl,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GreaterHealingPotion, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.OctarineBackpack, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PearlLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.SeaShell, minAmount = 6, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.OctarineBar, minAmount = 15, maxAmount = 55 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 1200, maxAmount = 1200 },
                    new OutputInfo { objectID = ObjectID.RiftLensOffhand, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.TomeOfOrbit, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.Portal, minAmount = 1, maxAmount = 1 },
                }
            },
            {
                ObjectID.GoldenNeedle,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GreaterHealingPotion, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.OctarineBackpack, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PearlLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.SeaShell, minAmount = 6, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.OctarineBar, minAmount = 15, maxAmount = 55 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 1200, maxAmount = 1200 },
                    new OutputInfo { objectID = ObjectID.RiftLensOffhand, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.TomeOfOrbit, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.Portal, minAmount = 1, maxAmount = 1 },
                }
            },
            {
                ObjectID.AncientGoldenCoin,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GreaterHealingPotion, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.MorphaBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PearlLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 7, maxAmount = 14 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 7, maxAmount = 14 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 7, maxAmount = 14 },
                    new OutputInfo { objectID = ObjectID.ScarabWingcover, minAmount = 8, maxAmount = 15 },
                    new OutputInfo { objectID = ObjectID.GalaxiteBar, minAmount = 15, maxAmount = 65 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 2000, maxAmount = 2000 },
                    new OutputInfo { objectID = ObjectID.CoreEye, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.GalaxiteChakram, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.Portal, minAmount = 3, maxAmount = 3 },
                }
            },
            {
                ObjectID.StarlightShards,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GreaterHealingPotion, minAmount = 3, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.MorphaBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PearlLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 7, maxAmount = 14 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 7, maxAmount = 14 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 7, maxAmount = 14 },
                    new OutputInfo { objectID = ObjectID.ScarabWingcover, minAmount = 8, maxAmount = 15 },
                    new OutputInfo { objectID = ObjectID.GalaxiteBar, minAmount = 15, maxAmount = 65 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 2000, maxAmount = 2000 },
                    new OutputInfo { objectID = ObjectID.CoreEye, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.GalaxiteChakram, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.Portal, minAmount = 3, maxAmount = 3 },
                }
            },
            {
                ObjectID.DeepspaceLog,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GreaterHealingPotion, minAmount = 7, maxAmount = 18 },
                    new OutputInfo { objectID = ObjectID.MorphaBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PearlLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.RadiationCrystal, minAmount = 8, maxAmount = 15 },
                    new OutputInfo { objectID = ObjectID.SolariteBar, minAmount = 25, maxAmount = 65 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 3000, maxAmount = 3000 },
                    new OutputInfo { objectID = ObjectID.OmorothBeak, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.TomeOfRadiation, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.Portal, minAmount = 3, maxAmount = 3 },
                }
            },
            {
                ObjectID.CatalystGemstone,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GreaterHealingPotion, minAmount = 7, maxAmount = 18 },
                    new OutputInfo { objectID = ObjectID.MorphaBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PearlLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.RadiationCrystal, minAmount = 8, maxAmount = 15 },
                    new OutputInfo { objectID = ObjectID.SolariteBar, minAmount = 25, maxAmount = 65 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 3000, maxAmount = 3000 },
                    new OutputInfo { objectID = ObjectID.OmorothBeak, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.TomeOfRadiation, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.Portal, minAmount = 3, maxAmount = 3 },
                }
            },
            {
                ObjectID.ValuableExcavationTotem,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GreaterHealingPotion, minAmount = 15, maxAmount = 30 },
                    new OutputInfo { objectID = ObjectID.MorphaBag, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PearlLantern, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.KeenPotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.EnragePotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.StoneskinPotion, minAmount = 10, maxAmount = 20 },
                    new OutputInfo { objectID = ObjectID.CorruptedAlloy, minAmount = 10, maxAmount = 25 },
                    new OutputInfo { objectID = ObjectID.ReluciteBar, minAmount = 25, maxAmount = 65 },
                    new OutputInfo { objectID = ObjectID.AncientCoin, minAmount = 5000, maxAmount = 5000 },
                    new OutputInfo { objectID = ObjectID.HydraBoneTooth, minAmount = 1, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.LightningGun, minAmount = 1, maxAmount = 1, useMaxDurability = true },
                    new OutputInfo { objectID = ObjectID.RecallIdol, minAmount = 5, maxAmount = 10 },
                    new OutputInfo { objectID = ObjectID.Portal, minAmount = 3, maxAmount = 3 },
                }
            },
            {
                ObjectID.WallDirtBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallDirtBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallClayBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallClayBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallStoneBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallStoneBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallGrassBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallGrassBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallLimestoneBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallLimestoneBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallDesertBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallDesertBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallCrystalBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallCrystalBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallPassageBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallPassageBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallExcavationRockBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallExcavationRockBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.ReluciteBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.PandoriumBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.ReluciteOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.PandoriumBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.SolariteBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.PandoriumOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.SolariteBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GalaxiteBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.SolariteOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.GalaxiteBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.OctarineBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.GalaxiteOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.OctarineBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.ScarletBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.OctarineOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.ScarletBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.GoldBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.ScarletOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.GoldBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.IronBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.GoldOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.IronBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.TinBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.IronOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.TinBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.CopperBar, minAmount = 3, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 0, maxAmount = 1 },
                    new OutputInfo { objectID = ObjectID.TinOre, minAmount = 0, maxAmount = 1 },
                }
            },
            {
                ObjectID.CopperBar,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.MechanicalPart, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.AncientGemstone, minAmount = 1, maxAmount = 3 },
                    new OutputInfo { objectID = ObjectID.CopperOre, minAmount = 0, maxAmount = 1 },
                }
            },
             {
                ObjectID.StoneCavelingMoss,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = ObjectID.MossGrowth, minAmount = 1, maxAmount = 2 },
                }
            },
            {
                ObjectID.YellowFirefly,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusSeason"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.BlueFireFly,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusSeason"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.GreenFireFly,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusSeason"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.RedFireFly,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusSeason"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.PurpleFireFly,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusSeason"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.InventoryChest,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusInventoryChest"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.WallMossBlock,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusWallMossBlock"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.Mushroom,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusMushroom"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.Fiber,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusFiber"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.ShamanBossCrystalShard,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusShamanBossCrystalShard"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.AncientFeather,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusAncientFeather"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.SeaShell,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusSeaShell"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.ScarabWingcover,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusScarabWingcover"), minAmount = 1, maxAmount = 1 }
                }
            },
            {
                ObjectID.MossMushroom,
                new OutputInfo[]
                {
                    new OutputInfo { objectID = API.Authoring.GetObjectID("ShredderPlusMossMushroom"), minAmount = 1, maxAmount = 1 }
                }
            },
        };

        public static void Initialize(EntityManager em, BlobAssetReference<PugDatabase.PugDatabaseBank> bankBlob)
        {
            Recipes.Clear();

            foreach (var kvp in ManualRecipes)
            {
                var resolvedOutputs = new List<OutputInfo>();
                foreach (var output in kvp.Value)
                {
                    var resolved = output;
                    if (resolved.useMaxDurability)
                    {
                        Entity prefab = PugDatabase.GetPrimaryPrefabEntity(resolved.objectID, bankBlob, 0);
                        if (prefab != Entity.Null && em.HasComponent<DurabilityCD>(prefab))
                        {
                            var dur = em.GetComponentData<DurabilityCD>(prefab);
                            resolved.minAmount = dur.maxDurability;
                            resolved.maxAmount = dur.maxDurability;
                        }
                    }
                    resolvedOutputs.Add(resolved);
                }
                Recipes[kvp.Key] = resolvedOutputs.ToArray();
            }
        }

        public static bool TryGetOutputs(ObjectID inputID, out OutputInfo[] outputs)
        {
            return Recipes.TryGetValue(inputID, out outputs);
        }
    }
}