namespace MasterFishing.Helpers
{
    public static class FishingRodXpHelper
    {
        public const int MaxBonus = 7;

        public static int GetRodXpBonus(ObjectID rod) => rod switch
        {
            ObjectID.TinFishingRod => 1,
            ObjectID.IronFishingRod => 2,
            ObjectID.ScarletFishingRod => 3,
            ObjectID.OctarineFishingRod => 4,
            ObjectID.GalaxiteFishingRod => 5,
            ObjectID.SolariteFishingRod => 7,
            _ => 0
        };
    }
}