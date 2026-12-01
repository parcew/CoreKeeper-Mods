using System.Collections.Generic;

namespace MasterCooking.Definitions
{
    public enum CookCategory
    {
        Health,
        Magic,
        Defense,
        Offense,
        Utility
    }

    public enum CookSubCategory
    {
        PermanentMaxHealth,
        HealthPerSecondFor20s,
        ManaPerSecond,
        MaxMana,
        MagicDamage,
        MagicBarrier,
        MinionDamage,
        MinionAttackSpeed,
        MinionCritHitChance,
        MoreHealingFromHealthOverTime,
        LifeOnMeleeHit,
        TemporaryMaxHealth,
        ArmorFlat,
        ArmorPercent,
        DamageFromBosses,
        DodgeChance,
        ThornsDamage,
        CriticalHitChance,
        CriticalHitDamage,
        MeleeDamage,
        MeleeAttackSpeed,
        RangeDamage,
        RangeAttackSpeed,
        MeleeAndRangeAttackSpeed,
        DamageAllTypes,
        DamageYouAndAllies,
        ExplosiveDamage,
        DamageToBosses,
        DamageDealtByPet,
        KnockbackChance,
        YellowGlow,
        BlueGlow,
        PurpleGlow,
        MoveSpeed,
        LessFoodDrainedWhenRunning,
        MiningDamage,
        MiningDamagePer,
        MiningSpeed,
        Fishing,
        Immunity
    }

    public struct IngredientEntry
    {
        public ObjectID ingredientId;
        public float value;
        public float percent;
        public string text;
        public int duration;

        public IngredientEntry(ObjectID ingredientId, int duration = 0, float value = 0, float percent = 0f, string text = "")
        {
            this.ingredientId = ingredientId;
            this.duration = duration;
            this.value = value;
            this.percent = percent;
            this.text = text;
        }
    }

    public static class CookingSubCategoryMapping
    {
        public static readonly Dictionary<CookSubCategory, CookCategory> SubToCategory = new()
        {
            { CookSubCategory.PermanentMaxHealth, CookCategory.Health },
            { CookSubCategory.HealthPerSecondFor20s, CookCategory.Health },
            { CookSubCategory.ManaPerSecond, CookCategory.Magic },
            { CookSubCategory.MaxMana, CookCategory.Magic },
            { CookSubCategory.MagicDamage, CookCategory.Magic },
            { CookSubCategory.MagicBarrier, CookCategory.Magic },
            { CookSubCategory.MinionDamage, CookCategory.Magic },
            { CookSubCategory.MinionAttackSpeed, CookCategory.Magic },
            { CookSubCategory.MinionCritHitChance, CookCategory.Magic },
            { CookSubCategory.MoreHealingFromHealthOverTime, CookCategory.Defense },
            { CookSubCategory.LifeOnMeleeHit, CookCategory.Defense },
            { CookSubCategory.TemporaryMaxHealth, CookCategory.Defense },
            { CookSubCategory.ArmorFlat, CookCategory.Defense },
            { CookSubCategory.ArmorPercent, CookCategory.Defense },
            { CookSubCategory.DamageFromBosses, CookCategory.Defense },
            { CookSubCategory.DodgeChance, CookCategory.Defense },
            { CookSubCategory.ThornsDamage, CookCategory.Defense },
            { CookSubCategory.CriticalHitChance, CookCategory.Offense },
            { CookSubCategory.CriticalHitDamage, CookCategory.Offense },
            { CookSubCategory.MeleeDamage, CookCategory.Offense },
            { CookSubCategory.MeleeAttackSpeed, CookCategory.Offense },
            { CookSubCategory.RangeDamage, CookCategory.Offense },
            { CookSubCategory.RangeAttackSpeed, CookCategory.Offense },
            { CookSubCategory.MeleeAndRangeAttackSpeed, CookCategory.Offense },
            { CookSubCategory.DamageAllTypes, CookCategory.Offense },
            { CookSubCategory.DamageYouAndAllies, CookCategory.Offense },
            { CookSubCategory.ExplosiveDamage, CookCategory.Offense },
            { CookSubCategory.DamageToBosses, CookCategory.Offense },
            { CookSubCategory.DamageDealtByPet, CookCategory.Offense },
            { CookSubCategory.KnockbackChance, CookCategory.Offense },
            { CookSubCategory.YellowGlow, CookCategory.Utility },
            { CookSubCategory.BlueGlow, CookCategory.Utility },
            { CookSubCategory.PurpleGlow, CookCategory.Utility },
            { CookSubCategory.MoveSpeed, CookCategory.Utility },
            { CookSubCategory.LessFoodDrainedWhenRunning, CookCategory.Utility },
            { CookSubCategory.MiningDamage, CookCategory.Utility },
            { CookSubCategory.MiningDamagePer, CookCategory.Utility },
            { CookSubCategory.MiningSpeed, CookCategory.Utility },
            { CookSubCategory.Fishing, CookCategory.Utility },
            { CookSubCategory.Immunity, CookCategory.Utility }
        };

        public static readonly Dictionary<CookSubCategory, List<IngredientEntry>> IngredientsBySubCategory = new()
        {
            { CookSubCategory.PermanentMaxHealth, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GiantMushroom2, value: 25),
                    new IngredientEntry(ObjectID.AmberLarva2, value: 50),
                    new IngredientEntry(ObjectID.StarlightNautilus, value: 100),
                    new IngredientEntry(ObjectID.AtlantianWormHeart, value: 100),
                    new IngredientEntry(ObjectID.VoidHydraHeart, value: 70)
                }
            },
            { CookSubCategory.HealthPerSecondFor20s, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.BloatOat, value: 9.1f),
                    new IngredientEntry(ObjectID.PinkhornPico, value: 9.5f),
                    new IngredientEntry(ObjectID.PuffungiRare, value: 9.9f),
                    new IngredientEntry(ObjectID.PewpayaRare, value: 10.2f),
                    new IngredientEntry(ObjectID.PinegrappleRare, value: 11.2f),
                    new IngredientEntry(ObjectID.BloatOatRare, value: 15.1f),
                    new IngredientEntry(ObjectID.StarlightNautilus, value: 22.1f),
                    new IngredientEntry(ObjectID.AtlantianWormHeart, value: 20)
                }
            },
            { CookSubCategory.ManaPerSecond, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GlowingTulipFlower, duration: 10, value: 1.4f),
                    new IngredientEntry(ObjectID.BottomTracer, duration: 10, value: 2.8f),
                    new IngredientEntry(ObjectID.GlowingTulipFlowerRare, duration: 10, value: 2.9f)
                }
            },
            { CookSubCategory.MaxMana, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.EmeraldFeatherFish, duration: 10, value: 29),
                    new IngredientEntry(ObjectID.GlowingTulipFlowerRare, duration: 10, value: 31),
                    new IngredientEntry(ObjectID.PinkCoralotl, duration: 10, value: 50),
                    new IngredientEntry(ObjectID.RiftianLampfish, duration: 10, value: 58),
                    new IngredientEntry(ObjectID.LithoTrilobite, duration: 10, value: 69)
                }
            },
            { CookSubCategory.MagicDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.EmeraldFeatherFish, duration: 10, percent: 21),
                    new IngredientEntry(ObjectID.Sunrice, duration: 10, percent: 30),
                    new IngredientEntry(ObjectID.RiftianLampfish, duration: 10, percent: 34.5f),
                    new IngredientEntry(ObjectID.SunriceRare, duration: 10, percent: 54.1f)
                }
            },
            { CookSubCategory.MagicBarrier, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.BlueCaveGuppy, duration: 10, value: 13),
                    new IngredientEntry(ObjectID.PinkCoralotl, duration: 10, value: 36),
                    new IngredientEntry(ObjectID.LithoTrilobite, duration: 10, value: 43),
                    new IngredientEntry(ObjectID.SunriceRare, duration: 10, value: 61)
                }
            },
            { CookSubCategory.MinionDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.DaggerFin, duration: 10, percent: 23.3f),
                    new IngredientEntry(ObjectID.Lunacorn, duration: 10, percent: 30),
                    new IngredientEntry(ObjectID.LunacornRare, duration: 10, percent: 49.4f),
                    new IngredientEntry(ObjectID.PinkhornPico, duration: 10, percent: 52.1f)
                }
            },
            { CookSubCategory.MinionAttackSpeed, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GreenhornPico, duration: 10, percent: 36.8f),
                    new IngredientEntry(ObjectID.LunacornRare, duration: 10, percent: 69)
                }
            },
            { CookSubCategory.MinionCritHitChance, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GreenhornPico, duration: 10, percent: 12)
                }
            },
            { CookSubCategory.MoreHealingFromHealthOverTime, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.BrightLavaEater, duration: 10, percent: 21),
                    new IngredientEntry(ObjectID.Egg, duration: 10, percent: 25)
                }
            },
            { CookSubCategory.LifeOnMeleeHit, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.VampireEel, duration: 10, value: 3),
                    new IngredientEntry(ObjectID.GoldenLarvaMeat, duration: 10, value: 4),
                    new IngredientEntry(ObjectID.DarkLavaEater, duration: 10, value: 7)
                }
            },
            { CookSubCategory.TemporaryMaxHealth, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.AmberLarva2, duration: 5, value: 52),
                    new IngredientEntry(ObjectID.HeartBerry, duration: 10, value: 25),
                    new IngredientEntry(ObjectID.HeartBerryRare, duration: 10, value: 62),
                    new IngredientEntry(ObjectID.SandySpikeback, duration: 10, value: 78),
                    new IngredientEntry(ObjectID.GoldenAngleFish, duration: 10, value: 96),
                    new IngredientEntry(ObjectID.TerraTrilobite, duration: 10, value: 103),
                    new IngredientEntry(ObjectID.AngleFish, duration: 10, value: 136)
                }
            },
            { CookSubCategory.ArmorFlat, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GemCrab, duration: 10, value: 14),
                    new IngredientEntry(ObjectID.BlackSteelUrchin, duration: 10, value: 22),
                    new IngredientEntry(ObjectID.Carrock, duration: 10, value: 23),
                    new IngredientEntry(ObjectID.CarrockRare, duration: 10, value: 32),
                    new IngredientEntry(ObjectID.SolidSpikeback, duration: 10, value: 38),
                    new IngredientEntry(ObjectID.GoldenAngleFish, duration: 10, value: 45)
                }
            },
            { CookSubCategory.ArmorPercent, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.Milk, duration: 10, percent: 22.9f)
                }
            },
            { CookSubCategory.DamageFromBosses, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.Puffungi, duration: 10, percent: -6),
                    new IngredientEntry(ObjectID.PuffungiRare, duration: 10, percent: -11)
                }
            },
            { CookSubCategory.DodgeChance, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GoldenDeepstalker, duration: 10, percent: 10),
                    new IngredientEntry(ObjectID.GoldenTorrentDart, duration: 10, percent: 11),
                    new IngredientEntry(ObjectID.Deepstalker, duration: 10, percent: 13)
                }
            },
            { CookSubCategory.ThornsDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.BlackSteelUrchin, duration: 10, value: 15),
                    new IngredientEntry(ObjectID.SolidSpikeback, duration: 10, value: 50)
                }
            },
            { CookSubCategory.CriticalHitChance, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.LarvaMeat, duration: 10, percent: 6),
                    new IngredientEntry(ObjectID.StarlightNautilus, duration: 10, percent: 9),
                    new IngredientEntry(ObjectID.GoldenLarvaMeat, duration: 10, percent: 13),
                    new IngredientEntry(ObjectID.ElderDragonfish, duration: 10, percent: 14)
                }
            },
            { CookSubCategory.CriticalHitDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.SilverTorrentDart, duration: 10, percent: 31),
                    new IngredientEntry(ObjectID.VerdantDragonfish, duration: 10, percent: 41)
                }
            },
            { CookSubCategory.MeleeDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.RockJaw, duration: 10, percent: 15.9f),
                    new IngredientEntry(ObjectID.HeartBerryRare, duration: 10, percent: 21.4f),
                    new IngredientEntry(ObjectID.Pinegrapple, duration: 10, percent: 22.4f),
                    new IngredientEntry(ObjectID.PinegrappleRare, duration: 10, percent: 35.2f),
                    new IngredientEntry(ObjectID.MoldShark, duration: 10, percent: 38.6f)
                }
            },
            { CookSubCategory.MeleeAttackSpeed, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.PinkPalaceFish, duration: 10, percent: 9.2f),
                    new IngredientEntry(ObjectID.PinegrappleRare, duration: 10, percent: 10.5f),
                    new IngredientEntry(ObjectID.BombPepperRare, duration: 10, percent: 11.1f),
                    new IngredientEntry(ObjectID.GreyDuneTail, duration: 10, percent: 13.9f)
                }
            },
            { CookSubCategory.RangeDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.Pewpaya, duration: 10, percent: 22.4f),
                    new IngredientEntry(ObjectID.DevilWorm, duration: 10, percent: 22.8f),
                    new IngredientEntry(ObjectID.PewpayaRare, duration: 10, percent: 35.2f)
                }
            },
            { CookSubCategory.RangeAttackSpeed, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.TealPalaceFish, duration: 10, percent: 10.4f),
                    new IngredientEntry(ObjectID.PewpayaRare, duration: 10, percent: 10.5f),
                    new IngredientEntry(ObjectID.BrownDuneTail, duration: 10, percent: 13.9f)
                }
            },
            { CookSubCategory.MeleeAndRangeAttackSpeed, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.StarlightNautilus, duration: 10, percent: 10.6f),
                    new IngredientEntry(ObjectID.GoldenDeepstalker, duration: 10, percent: 11.3f)
                }
            },
            { CookSubCategory.ExplosiveDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GlowingMushroom, duration: 10, percent: 34)
                }
            },
            { CookSubCategory.DamageAllTypes, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.Meat, duration: 10, percent: 13.3f),
                    new IngredientEntry(ObjectID.TornisKingfish, duration: 10, percent: 50.4f)
                }
            },
            { CookSubCategory.DamageYouAndAllies, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.VoidHydraHeart, duration: 10, percent: 21.8f)
                }
            },
            { CookSubCategory.DamageToBosses, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.PuffungiRare, duration: 1, percent: 18)
                }
            },
            { CookSubCategory.DamageDealtByPet, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.CosmicForm, duration: 1, percent: 30.9f)
                }
            },
            { CookSubCategory.KnockbackChance, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.CarrockRare, duration: 2, percent: 22),
                    new IngredientEntry(ObjectID.CrownSquid, duration: 10, percent: 19)
                }
            },
            { CookSubCategory.YellowGlow, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.Sunrice, duration: 10, value: 4),
                    new IngredientEntry(ObjectID.SunriceRare, duration: 10, value: 5),
                    new IngredientEntry(ObjectID.MossMushroom, duration: 10, value: 4)
                }
            },
            { CookSubCategory.BlueGlow, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.Lunacorn, duration: 10, value: 4),
                    new IngredientEntry(ObjectID.GlowingTulipFlower, duration: 10, value: 5),
                    new IngredientEntry(ObjectID.LunacornRare, duration: 10, value: 5),
                    new IngredientEntry(ObjectID.RiftianLampfish, duration: 10, value: 5),
                    new IngredientEntry(ObjectID.GlowingTulipFlowerRare, duration: 10, value: 8)
                }
            },
            { CookSubCategory.PurpleGlow, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GlowingMushroom, duration: 10, value: 4),
                    new IngredientEntry(ObjectID.VoidHydraHeart, duration: 10, value: 6)
                }
            },
            { CookSubCategory.MoveSpeed, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.BombPepper, duration: 1, percent: 21),
                    new IngredientEntry(ObjectID.BombPepperRare, duration: 1, percent: 33.6f),
                    new IngredientEntry(ObjectID.GoldenDeepstalker, duration: 1, percent: 21.2f),
                    new IngredientEntry(ObjectID.Deepstalker, duration: 1, percent: 27),
                    new IngredientEntry(ObjectID.SpiritVeil, duration: 2, percent: 36.2f)
                }
            },
            { CookSubCategory.LessFoodDrainedWhenRunning, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.BloatOatRare, duration: 10, percent: 12.5f)
                }
            },
            { CookSubCategory.MiningDamage, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.OrangeCaveGuppy, duration: 10, value: 8),
                    new IngredientEntry(ObjectID.Grumpkin, duration: 10, value: 45),
                    new IngredientEntry(ObjectID.GrumpkinRare, duration: 10, value: 89),
                    new IngredientEntry(ObjectID.SandySpikeback, duration: 10, value: 206),
                    new IngredientEntry(ObjectID.TerraTrilobite, duration: 10, value: 344),
                }
            },
            { CookSubCategory.MiningDamagePer, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.RaptorTruffle, duration: 10, percent: 7f)
                }
            },
            { CookSubCategory.MiningSpeed, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GrumpkinRare, duration: 10, percent: 9),
                    new IngredientEntry(ObjectID.RaptorTruffle, duration: 10, percent: 12f),
                    new IngredientEntry(ObjectID.WhiteCoralotl, duration: 10, percent: 14.8f)
                }
            },
            { CookSubCategory.Fishing, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.AstralJelly, duration: 10, value: 63)
                }
            },
            { CookSubCategory.Immunity, new List<IngredientEntry>
                {
                    new IngredientEntry(ObjectID.GreenBlisterHead, duration: 10, text: "Acid"),
                    new IngredientEntry(ObjectID.YellowBlisterHead, duration: 10, text: "Slime Slow"),
                    new IngredientEntry(ObjectID.RotFish, duration: 10, text: "Mould"),
                    new IngredientEntry(ObjectID.VerdantDragonfish, duration: 10, text: "Burning"),
                    new IngredientEntry(ObjectID.ElderDragonfish, duration: 10, text: "Burning")
                }
            },
        };
    }
}