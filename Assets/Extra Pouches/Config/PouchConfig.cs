using PugMod;

namespace ExtraPouches.Config
{
    public static class PouchConfig
    {
        public const ObjectCategoryTag CircuitTag = ObjectCategoryTag.MelodyListener;
        public const ObjectCategoryTag ArtTag = ObjectCategoryTag.MusicSheet;

        public static readonly ObjectID[] FoodForceIncludeItems = new[]
        {
            ObjectID.TentacleJerky, ObjectID.CavelingCrunch, ObjectID.FoodRation,
            ObjectID.CavelingBread, ObjectID.KelpDumpling, ObjectID.CosmicCheese,
            ObjectID.GlazedHeartberry, ObjectID.JingleJamCookie, ObjectID.AFDrink1,
            ObjectID.AFDrink2, ObjectID.AFDrink3, ObjectID.AFDrink4, ObjectID.AFDrink5,
            ObjectID.AFDrink6, ObjectID.HotPunch, ObjectID.HotChocolate, ObjectID.FruitBread,
            ObjectID.WinterDinner, ObjectID.WinterCookies, ObjectID.ChewyConeCandy, 
            ObjectID.EvilEyeCandy, ObjectID.SpookyPopCandy, ObjectID.BoxOfChocolates,
            ObjectID.DistilledSlime
        };

        public static readonly ObjectID[] CircuitExcludeItems = new[]
        {
            ObjectID.WayPoint, ObjectID.PrimitiveGoKart, ObjectID.RenegadeGoKart,
            ObjectID.SpeederGoKart, ObjectID.PulseCircuit
        };

        public static readonly ObjectID[] CircuitForceIncludeItems = new[]
        {
            ObjectID.Sprinkler, ObjectID.GalaxiteTrap
        };

        public static readonly ObjectID[] ExplosiveForceIncludeItems = new[]
        {
            ObjectID.Grenade, ObjectID.StunGrenade, ObjectID.FireGrenade,
            ObjectID.PoisonGrenade, ObjectID.CharmGrenade, ObjectID.OilGrenade,
            ObjectID.BigGrenade
        };

        public static readonly ObjectID[] ArtForceIncludeItems = new[]
        {
            ObjectID.PaintBrushRed, ObjectID.PaintBrushYellow, ObjectID.PaintBrushGreen,
            ObjectID.PaintBrushPurple, ObjectID.PaintBrushBlue, ObjectID.PaintBrushBrown,
            ObjectID.PaintBrushWhite, ObjectID.PaintBrushBlack, ObjectID.PaintBrushOrange,
            ObjectID.PaintBrushCyan, ObjectID.PaintBrushPink, ObjectID.PaintBrushGrey,
            ObjectID.PaintBrushPeach, ObjectID.PaintBrushTeal
        };
    }
}