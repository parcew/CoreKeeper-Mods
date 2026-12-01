using System;
using UnityEngine;

namespace TreasureNet.Loot
{
    public static class LootTableSeason
    {
        public static LootItem[] GetSeasonalItems(Season season)
        {
            if (season == Season.None)
                return null;

            switch (season)
            {
                case Season.Christmas: return ChristmasItems;
                case Season.LunarNewYear: return LunarNewYearItems;
                case Season.Valentine: return ValentineItems;
                case Season.Anniversary: return AnniversaryItems;
                case Season.CherryBlossom: return CherryBlossomItems;
                case Season.Easter: return EasterItems;
                case Season.Halloween: return HalloweenItems;
                default: return null;
            }
        }

        private static readonly LootItem[] ChristmasItems = new LootItem[]
        {
            new LootItem { id = ObjectID.CookiesAndMilk, minAmount = 1, maxAmount = 5, weight = 8 },
            new LootItem { id = ObjectID.ChristmasPresent, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.ChristmasLuxuryPresent, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.HotPunch, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.HotChocolate, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.FruitBread, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.WinterDinner, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.WinterCookies, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.GoldenChocolate, minAmount = 1, maxAmount = 1, weight = 2 },  
            new LootItem { id = ObjectID.WallSnowBlock, minAmount = 1, maxAmount = 1, weight = 4 },    
            new LootItem { id = ObjectID.GingerbreadChest, minAmount = 1, maxAmount = 1, weight = 3 },   
            new LootItem { id = ObjectID.ChristmasTree, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.ChristmasSnowman, minAmount = 1, maxAmount = 1, weight = 3 },  
            new LootItem { id = ObjectID.ChristmasWallDecorationA, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ChristmasWallDecorationB, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ChristmasWallDecorationC, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ChristmasWallDecorationD, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.ChristmasWallDecorationE, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ChristmasLightDecorationMix, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ChristmasLightDecorationPaintable, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.WinterBell, minAmount = 1, maxAmount = 1, weight = 3 },  
            new LootItem { id = ObjectID.SnowmanHelm, minAmount = 1, maxAmount = 1, weight = 2 },  
            new LootItem { id = ObjectID.SantaHelm, minAmount = 1, maxAmount = 1, weight = 2 },  
            new LootItem { id = ObjectID.GingerbreadHoodHelm, minAmount = 1, maxAmount = 1, weight = 2 },  
            new LootItem { id = ObjectID.GingerbreadManHelm, minAmount = 1, maxAmount = 1, weight = 2 },  
            new LootItem { id = ObjectID.GingerbreadBreastArmor, minAmount = 1, maxAmount = 1, weight = 2 },   
            new LootItem { id = ObjectID.GingerbreadPantsArmor, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },  
            new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },   
            new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 6 }
        };

        private static readonly LootItem[] LunarNewYearItems = new LootItem[]
        {
            new LootItem { id = ObjectID.ChineseCoin, minAmount = 1, maxAmount = 5, weight = 5 },
            new LootItem { id = ObjectID.RedEnvelope, minAmount = 1, maxAmount = 1, weight = 5 },
            new LootItem { id = ObjectID.ChineseLantern, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.ChineseWallLantern, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.ChineseKnot, minAmount = 1, maxAmount = 1, weight = 3 },
            new LootItem { id = ObjectID.DragonMaskHelm, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.LuckyCat, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 6 }
        };

        private static readonly LootItem[] ValentineItems = new LootItem[]
        {
            new LootItem { id = ObjectID.ValentineLetter, minAmount = 1, maxAmount = 1, weight = 5 },
            new LootItem { id = ObjectID.ValentinePresent, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.DistilledSlime, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.BoxOfChocolates, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ValentineRug, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ValentineFloorPetals, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.ValentineChest, minAmount = 1, maxAmount = 1, weight = 4 },   
            new LootItem { id = ObjectID.ValentinePlushie, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.ValentineWallHearts, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.ValentinePainting, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.CupidBreastArmor, minAmount = 1, maxAmount = 1, weight = 3 },  
            new LootItem { id = ObjectID.ValentineNecklace, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.ValentineRing, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.CupidBow, minAmount = 1, maxAmount = 1, weight = 3 },
            new LootItem { id = ObjectID.RoseWater, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.HeartOfGold, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.EnchantedRose, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 6 }
        };

        private static readonly LootItem[] AnniversaryItems = new LootItem[]
        {
            new LootItem { id = ObjectID.AnniversaryCake, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.AnniversaryPartyHatGreen, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.AnniversaryPartyHatRed, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.AnniversaryPartyHatBlue, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.AnniversaryPartyHatPurple, minAmount = 1, maxAmount = 1, weight = 4 },
            new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 6 }
        };

        private static readonly LootItem[] CherryBlossomItems = new LootItem[]
        {
            new LootItem { id = ObjectID.WhiteCherryFlower, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.PinkCherryFlower, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.WhiteCherryTree, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.PinkCherryTree, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 6 }
        };

        private static readonly LootItem[] EasterItems = new LootItem[]
        {
            new LootItem { id = ObjectID.EasterEggDirt, minAmount = 1, maxAmount = 1, weight = 6 }, 
            new LootItem { id = ObjectID.EasterEggClay, minAmount = 1, maxAmount = 1, weight = 6 }, 
            new LootItem { id = ObjectID.EasterEggStone, minAmount = 1, maxAmount = 1, weight = 6 }, 
            new LootItem { id = ObjectID.EasterEggNature, minAmount = 1, maxAmount = 1, weight = 6 }, 
            new LootItem { id = ObjectID.EasterDaisyFloorspread, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.EasterChickenHat, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.EasterChickenSuit, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.EasterChickenPants, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.EasterEggcellentHat, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.EasterEggcellentSuit, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.EasterEggcellentPants, minAmount = 1, maxAmount = 1, weight = 2 }, 
            new LootItem { id = ObjectID.RadicalRabbitEars, minAmount = 1, maxAmount = 1, weight = 3 },  
            new LootItem { id = ObjectID.RadicalRabbitEarsDiadem, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 6 }
        };

        private static readonly LootItem[] HalloweenItems = new LootItem[]
        {
            new LootItem { id = ObjectID.PumpkinCoin, minAmount = 1, maxAmount = 5, weight = 5 }, 
            new LootItem { id = ObjectID.HalloweenGoodieBag, minAmount = 1, maxAmount = 3, weight = 4 }, 
            new LootItem { id = ObjectID.ChewyConeCandy, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.EvilEyeCandy, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.SpookyPopCandy, minAmount = 1, maxAmount = 1, weight = 4 },  
            new LootItem { id = ObjectID.GrumpkinSeed, minAmount = 1, maxAmount = 2, weight = 4 },  
            new LootItem { id = ObjectID.EerieChest, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.CandleStack, minAmount = 1, maxAmount = 1, weight = 4 }, 
            new LootItem { id = ObjectID.SkeletonPedestal2, minAmount = 1, maxAmount = 1, weight = 3 },   
            new LootItem { id = ObjectID.VampireCapeBreastArmor, minAmount = 1, maxAmount = 1, weight = 2 },  
            new LootItem { id = ObjectID.GhostBlanketHelm, minAmount = 1, maxAmount = 1, weight = 3 },  
            new LootItem { id = ObjectID.GhostBlanketBreastArmor, minAmount = 1, maxAmount = 1, weight = 3 },  
            new LootItem { id = ObjectID.PumpkinHelm, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.FrankensteinHelm, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.PumpkinLantern, minAmount = 1, maxAmount = 1, weight = 3 }, 
            new LootItem { id = ObjectID.PlayerGrave, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.LumpOfCoal, minAmount = 1, maxAmount = 1, weight = 2 },
            new LootItem { id = ObjectID.AncientCoin, minAmount = 1, maxAmount = 50, weight = 6 }
        };
    }
}