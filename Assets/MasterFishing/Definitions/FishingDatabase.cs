using System.Collections.Generic;

namespace MasterFishing.Definitions
{
    public enum FishingBiome
    {
        Dirt,
        Clay,
        Stone,
        Azeos,
        Mold,
        SunkenSea,
        Desert,
        Molten,
        Shimmering,
        Passage
    }

    public struct EncyclopediaItem
    {
        public ObjectID itemId;
        public float dropChance;

        public EncyclopediaItem(ObjectID itemId, float dropChance)
        {
            this.itemId = itemId;
            this.dropChance = dropChance;
        }
    }
    public static class FishingDatabase
    {
        public static Dictionary<FishingBiome, List<EncyclopediaItem>> EncyclopediaData { get; private set; }

        public static void InitializeData()
        {
            EncyclopediaData = new Dictionary<FishingBiome, List<EncyclopediaItem>>();

            EncyclopediaData[FishingBiome.Dirt] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.OrangeCaveGuppy, 37.0f),
                new EncyclopediaItem(ObjectID.BlueCaveGuppy, 29.0f),
                new EncyclopediaItem(ObjectID.RockJaw, 21.0f),
                new EncyclopediaItem(ObjectID.GemCrab, 13.0f),
                new EncyclopediaItem(ObjectID.GreenKelp, 18.86f),
                new EncyclopediaItem(ObjectID.ScrapPart, 16.84f),
                new EncyclopediaItem(ObjectID.CopperOre, 20.2f),
                new EncyclopediaItem(ObjectID.Fiber, 11.78f),
                new EncyclopediaItem(ObjectID.Wood, 8.42f),
                new EncyclopediaItem(ObjectID.RustySpoon, 8.42f),
                new EncyclopediaItem(ObjectID.AmberFishEgg, 1.68f),
                new EncyclopediaItem(ObjectID.CaveGuppyNecklace, 3.37f),
                new EncyclopediaItem(ObjectID.DiverPantsArmor, 2.02f),
                new EncyclopediaItem(ObjectID.GoldenStarfish, 0.84f),
                new EncyclopediaItem(ObjectID.CopperKey, 2.36f),
                new EncyclopediaItem(ObjectID.LockedCopperChest, 2.36f),
                new EncyclopediaItem(ObjectID.SmallBomb, 1.68f),
                new EncyclopediaItem(ObjectID.FishPouch, 1.18f)
            };

            EncyclopediaData[FishingBiome.Clay] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.YellowBlisterHead, 37.0f),
                new EncyclopediaItem(ObjectID.GreenBlisterHead, 29.0f),
                new EncyclopediaItem(ObjectID.DevilWorm, 21.0f),
                new EncyclopediaItem(ObjectID.VampireEel, 13.0f),
                new EncyclopediaItem(ObjectID.YellowKelp, 64.45f),
                new EncyclopediaItem(ObjectID.ScrapPart, 6.58f),
                new EncyclopediaItem(ObjectID.TinOre, 7.89f),
                new EncyclopediaItem(ObjectID.Fiber, 4.6f),
                new EncyclopediaItem(ObjectID.Wood, 3.29f),
                new EncyclopediaItem(ObjectID.MucusAmoeba, 6.58f),
                new EncyclopediaItem(ObjectID.ParasiteFossil, 0.66f),
                new EncyclopediaItem(ObjectID.RustedRing, 1.25f),
                new EncyclopediaItem(ObjectID.DiverNecklace, 0.79f),
                new EncyclopediaItem(ObjectID.GoldenCocoon, 0.33f),
                new EncyclopediaItem(ObjectID.GrubPearl, 0.16f),
                new EncyclopediaItem(ObjectID.IronKey, 0.92f),
                new EncyclopediaItem(ObjectID.LockedIronChest, 0.92f),
                new EncyclopediaItem(ObjectID.TamerNecklace, 0.92f),
                new EncyclopediaItem(ObjectID.Bomb, 0.66f),
                new EncyclopediaItem(ObjectID.AcidBeam, 0.66f)
            };

            EncyclopediaData[FishingBiome.Stone] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.DaggerFin, 37.0f),
                new EncyclopediaItem(ObjectID.PinkPalaceFish, 29.0f),
                new EncyclopediaItem(ObjectID.TealPalaceFish, 21.0f),
                new EncyclopediaItem(ObjectID.CrownSquid, 13.0f),
                new EncyclopediaItem(ObjectID.GreyKelp, 15.84f),
                new EncyclopediaItem(ObjectID.ScrapPart, 16.85f),
                new EncyclopediaItem(ObjectID.IronOre, 21.9f),
                new EncyclopediaItem(ObjectID.Fiber, 11.79f),
                new EncyclopediaItem(ObjectID.GoldOre, 8.42f),
                new EncyclopediaItem(ObjectID.SoftSponge, 8.42f),
                new EncyclopediaItem(ObjectID.AdderStone, 1.68f),
                new EncyclopediaItem(ObjectID.CavelingPerfume, 0.84f),
                new EncyclopediaItem(ObjectID.BubblePearlNecklace, 2.02f),
                new EncyclopediaItem(ObjectID.DiverRing, 2.02f),
                new EncyclopediaItem(ObjectID.EnhydroCrystal, 0.42f),
                new EncyclopediaItem(ObjectID.IronKey, 2.36f),
                new EncyclopediaItem(ObjectID.LockedIronChest, 2.36f),
                new EncyclopediaItem(ObjectID.TrenchcoatBreastArmor, 2.36f),
                new EncyclopediaItem(ObjectID.SkeletonPedestal, 0.34f),
                new EncyclopediaItem(ObjectID.LargeBomb, 2.36f),
                new EncyclopediaItem(ObjectID.GrapplingHook, 2.34f),
                new EncyclopediaItem(ObjectID.MossHelm, 2.34f),
                new EncyclopediaItem(ObjectID.MossBreastArmor, 2.34f),
                new EncyclopediaItem(ObjectID.MossPants, 2.34f)
            };

            EncyclopediaData[FishingBiome.Azeos] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.AzureFeatherFish, 37.0f),
                new EncyclopediaItem(ObjectID.EmeraldFeatherFish, 29.0f),
                new EncyclopediaItem(ObjectID.SpiritVeil, 21.0f),
                new EncyclopediaItem(ObjectID.AstralJelly, 13.0f),
                new EncyclopediaItem(ObjectID.RedKelp, 14.25f),
                new EncyclopediaItem(ObjectID.ScrapPart, 15.84f),
                new EncyclopediaItem(ObjectID.ScarletOre, 20.59f),
                new EncyclopediaItem(ObjectID.Fiber, 11.08f),
                new EncyclopediaItem(ObjectID.GoldOre, 7.92f),
                new EncyclopediaItem(ObjectID.LostPaddle, 7.92f),
                new EncyclopediaItem(ObjectID.FeatherFishScale, 1.58f),
                new EncyclopediaItem(ObjectID.CavelingMedal, 0.79f),
                new EncyclopediaItem(ObjectID.RainbowKelp, 0.4f),
                new EncyclopediaItem(ObjectID.SeaFoamRing, 1.9f),
                new EncyclopediaItem(ObjectID.ScarletKey, 2.22f),
                new EncyclopediaItem(ObjectID.LockedScarletChest, 2.22f),
                new EncyclopediaItem(ObjectID.TrenchcoatBreastArmor, 2.22f),
                new EncyclopediaItem(ObjectID.RamboHelm, 1.58f),
                new EncyclopediaItem(ObjectID.RamboPantsArmor, 1.58f),
                new EncyclopediaItem(ObjectID.RamboBreastArmor, 1.58f),
                new EncyclopediaItem(ObjectID.DrillToolScarlet, 1.58f),
                new EncyclopediaItem(ObjectID.SwampMageHelm, 1.58f),
                new EncyclopediaItem(ObjectID.SwampMageBreastArmor, 1.58f),
                new EncyclopediaItem(ObjectID.SwampMagePantsArmor, 1.58f)
            };

            EncyclopediaData[FishingBiome.Mold] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.MoldShark, 50.0f),
                new EncyclopediaItem(ObjectID.RotFish, 37.0f),
                new EncyclopediaItem(ObjectID.BlackSteelUrchin, 13.0f),
                new EncyclopediaItem(ObjectID.PaleKelp, 18.64f),
                new EncyclopediaItem(ObjectID.ScrapPart, 17.26f),
                new EncyclopediaItem(ObjectID.ScarletOre, 22.43f),
                new EncyclopediaItem(ObjectID.Fiber, 12.08f),
                new EncyclopediaItem(ObjectID.GoldOre, 8.63f),
                new EncyclopediaItem(ObjectID.GiantGerm, 8.63f),
                new EncyclopediaItem(ObjectID.MoldShell, 1.73f),
                new EncyclopediaItem(ObjectID.CeremonialFlute, 0.86f),
                new EncyclopediaItem(ObjectID.DataSlate, 0.43f),
                new EncyclopediaItem(ObjectID.DiverArmor, 2.07f),
                new EncyclopediaItem(ObjectID.ScarletKey, 2.42f),
                new EncyclopediaItem(ObjectID.LockedScarletChest, 2.42f),
                new EncyclopediaItem(ObjectID.PlagueDoctorHelm, 2.42f)
            };

            EncyclopediaData[FishingBiome.SunkenSea] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.BottomTracer, 32.0f),
                new EncyclopediaItem(ObjectID.SilverTorrentDart, 22.0f),
                new EncyclopediaItem(ObjectID.GoldenTorrentDart, 22.0f),
                new EncyclopediaItem(ObjectID.PinkCoralotl, 12.0f),
                new EncyclopediaItem(ObjectID.WhiteCoralotl, 12.0f),
                new EncyclopediaItem(ObjectID.BlueKelp, 20.12f),
                new EncyclopediaItem(ObjectID.ScrapPart, 17.65f),
                new EncyclopediaItem(ObjectID.OctarineOre, 22.95f),
                new EncyclopediaItem(ObjectID.Fiber, 12.36f),
                new EncyclopediaItem(ObjectID.GoldOre, 8.83f),
                new EncyclopediaItem(ObjectID.GiantSquidEye, 1.77f),
                new EncyclopediaItem(ObjectID.GoldenNeedle, 1.77f),
                new EncyclopediaItem(ObjectID.PolishedShell, 0.88f),
                new EncyclopediaItem(ObjectID.OpabiniaFossil, 0.44f),
                new EncyclopediaItem(ObjectID.GoldenJellyfish, 2.65f),
                new EncyclopediaItem(ObjectID.DiverHelm, 1.06f),
                new EncyclopediaItem(ObjectID.OctarineKey, 2.12f),
                new EncyclopediaItem(ObjectID.LockedOctarineChest, 2.12f),
                new EncyclopediaItem(ObjectID.OctarineSledge, 1.06f),
                new EncyclopediaItem(ObjectID.TamerPantsArmor, 1.06f),
                new EncyclopediaItem(ObjectID.PearlLantern, 1.06f),
                new EncyclopediaItem(ObjectID.CrescentNecklace, 1.06f),
                new EncyclopediaItem(ObjectID.LargeFishPouch, 1.06f),
                new EncyclopediaItem(ObjectID.PetFrogEgg, 3.94f),
                new EncyclopediaItem(ObjectID.SeaScepter, 4.6f)
            };

            EncyclopediaData[FishingBiome.Desert] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.SolidSpikeback, 26.32f),
                new EncyclopediaItem(ObjectID.SandySpikeback, 26.32f),
                new EncyclopediaItem(ObjectID.BrownDuneTail, 18.8f),
                new EncyclopediaItem(ObjectID.GreyDuneTail, 18.8f),
                new EncyclopediaItem(ObjectID.TornisKingfish, 9.77f),
                new EncyclopediaItem(ObjectID.FleshKelp, 16.53f),
                new EncyclopediaItem(ObjectID.GalaxiteOre, 17.62f),
                new EncyclopediaItem(ObjectID.ScrapPart, 13.55f),
                new EncyclopediaItem(ObjectID.Fiber, 13.55f),
                new EncyclopediaItem(ObjectID.GoldOre, 6.78f),
                new EncyclopediaItem(ObjectID.AncientFishingHook, 6.78f),
                new EncyclopediaItem(ObjectID.BrokenGourd, 6.78f),
                new EncyclopediaItem(ObjectID.BrokenToyShip, 2.71f),
                new EncyclopediaItem(ObjectID.KingfishScale, 1.36f),
                new EncyclopediaItem(ObjectID.NobleRing, 1.36f),
                new EncyclopediaItem(ObjectID.DoubleRing, 0.95f),
                new EncyclopediaItem(ObjectID.OracleCardOmoroth, 0.95f),
                new EncyclopediaItem(ObjectID.GalaxiteKey, 1.9f),
                new EncyclopediaItem(ObjectID.LockedGalaxiteChest, 1.9f),
                new EncyclopediaItem(ObjectID.PuppetRing, 1.9f),
                new EncyclopediaItem(ObjectID.DesertGuardianHelm, 1.49f),
                new EncyclopediaItem(ObjectID.DesertGuardianBreastArmor, 1.49f),
                new EncyclopediaItem(ObjectID.DesertGuardianPantsArmor, 1.49f),
                new EncyclopediaItem(ObjectID.LargeFishPouch, 0.95f)
            };

            EncyclopediaData[FishingBiome.Molten] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.DarkLavaEater, 28.17f),
                new EncyclopediaItem(ObjectID.BrightLavaEater, 28.17f),
                new EncyclopediaItem(ObjectID.VerdantDragonfish, 18.78f),
                new EncyclopediaItem(ObjectID.ElderDragonfish, 18.78f),
                new EncyclopediaItem(ObjectID.StarlightNautilus, 6.1f),
                new EncyclopediaItem(ObjectID.DarkBlueKelp, 20.45f),
                new EncyclopediaItem(ObjectID.ScrapPart, 17.48f),
                new EncyclopediaItem(ObjectID.GalaxiteOre, 22.73f),
                new EncyclopediaItem(ObjectID.GoldOre, 8.74f),
                new EncyclopediaItem(ObjectID.AncientGemstone, 8.74f),
                new EncyclopediaItem(ObjectID.AncientFishingHook, 8.74f),
                new EncyclopediaItem(ObjectID.FusionAlloy, 3.5f),
                new EncyclopediaItem(ObjectID.StarlightShards, 0.87f),
                new EncyclopediaItem(ObjectID.FusionedChunkNecklace, 1.05f),
                new EncyclopediaItem(ObjectID.CoreEye, 0.35f),
                new EncyclopediaItem(ObjectID.GalaxiteKey, 2.1f),
                new EncyclopediaItem(ObjectID.LockedGalaxiteChest, 2.1f),
                new EncyclopediaItem(ObjectID.MinerHelm, 1.05f),
                new EncyclopediaItem(ObjectID.MinerBreastArmor, 1.05f),
                new EncyclopediaItem(ObjectID.MinerPantsArmor, 1.05f)
            };

            EncyclopediaData[FishingBiome.Shimmering] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.AngleFish, 29.63f),
                new EncyclopediaItem(ObjectID.Deepstalker, 25.93f),
                new EncyclopediaItem(ObjectID.GoldenAngleFish, 18.52f),
                new EncyclopediaItem(ObjectID.GoldenDeepstalker, 14.81f),
                new EncyclopediaItem(ObjectID.CosmicForm, 11.11f),
                new EncyclopediaItem(ObjectID.CrystalKelp, 48.97f),
                new EncyclopediaItem(ObjectID.ScrapPart, 7.73f),
                new EncyclopediaItem(ObjectID.SolariteOre, 2.58f),
                new EncyclopediaItem(ObjectID.GoldOre, 2.58f),
                new EncyclopediaItem(ObjectID.CrystalBone, 5.15f),
                new EncyclopediaItem(ObjectID.TriopsFossil, 5.15f),
                new EncyclopediaItem(ObjectID.CatalystGemstone, 1.55f),
                new EncyclopediaItem(ObjectID.GleamRootSeed, 5.15f),
                new EncyclopediaItem(ObjectID.SunriceSeed, 5.67f),
                new EncyclopediaItem(ObjectID.LunacornSeed, 5.67f),
                new EncyclopediaItem(ObjectID.NinjaHelm, 1.55f),
                new EncyclopediaItem(ObjectID.NinjaBreastArmor, 1.55f),
                new EncyclopediaItem(ObjectID.NinjaPantsArmor, 1.55f),
                new EncyclopediaItem(ObjectID.SolariteKey, 2.58f),
                new EncyclopediaItem(ObjectID.LockedSolariteChest, 2.58f)
            };

            EncyclopediaData[FishingBiome.Passage] = new List<EncyclopediaItem>
            {
                new EncyclopediaItem(ObjectID.TerraTrilobite, 28.57f),
                new EncyclopediaItem(ObjectID.LithoTrilobite, 23.81f),
                new EncyclopediaItem(ObjectID.PinkhornPico, 19.05f),
                new EncyclopediaItem(ObjectID.GreenhornPico, 19.05f),
                new EncyclopediaItem(ObjectID.RiftianLampfish, 9.52f),
                new EncyclopediaItem(ObjectID.SulfurBud, 20.0f),
                new EncyclopediaItem(ObjectID.TriopsFossil, 20.0f),
                new EncyclopediaItem(ObjectID.LostPaddle, 20.0f),
                new EncyclopediaItem(ObjectID.GoldOre, 20.0f),
                new EncyclopediaItem(ObjectID.PandoriumOre, 20.0f)
            };
        }

        public static string GetBiomeLocalizeName(FishingBiome biome)
        {
            string nativeKey = "";

            switch (biome)
            {
                case FishingBiome.Dirt: nativeKey = "BiomeNames/Slime"; break;
                case FishingBiome.Clay: nativeKey = "BiomeNames/Larva"; break;
                case FishingBiome.Stone: nativeKey = "BiomeNames/Stone"; break;
                case FishingBiome.Azeos: nativeKey = "BiomeNames/Nature"; break;
                case FishingBiome.Mold: nativeKey = "ItemCategory/Environment_MoldBiome"; break;
                case FishingBiome.SunkenSea: nativeKey = "BiomeNames/Sea"; break;
                case FishingBiome.Desert: nativeKey = "BiomeNames/Desert"; break;
                case FishingBiome.Molten: nativeKey = "ItemCategory/Environment_LavaBiome"; break;
                case FishingBiome.Shimmering: nativeKey = "BiomeNames/Crystal"; break;
                case FishingBiome.Passage: nativeKey = "BiomeNames/Passage"; break;
            }

            return PugText.ProcessText(nativeKey, null, true, false, false, PugTextStyle.Capitalization.normal, false, null);
        }
    }
}