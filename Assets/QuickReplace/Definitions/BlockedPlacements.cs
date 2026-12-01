using System.Collections.Generic;

namespace QuickReplace.Definitions
{
    public static class BlockedPlacements
    {
        private static readonly HashSet<ObjectID> BlockedObjectIDs = new HashSet<ObjectID>
        {
            ObjectID.FungalGrowth,
            ObjectID.ClayCavelingMoss,
            ObjectID.Chrysalis,
            ObjectID.GroundAcidSlime,
            ObjectID.WinglingMoss,
            ObjectID.GroundSlime,
            ObjectID.StoneCavelingMoss,
            ObjectID.MossGrowth,
            ObjectID.NatureCavelingMoss,
            ObjectID.GroundSlipperySlime,
            ObjectID.CityCavelingMoss,
            ObjectID.DesertCavelingMoss,
            ObjectID.GroundLavaSlime,
            ObjectID.CrystalCrust,
            ObjectID.ExcavationVoidMoss,
            ObjectID.Stalagmite,
        };

        public static bool IsBlocked(ObjectID objectID) => BlockedObjectIDs.Contains(objectID);
    }
}