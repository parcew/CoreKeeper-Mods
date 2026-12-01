using System.Collections.Generic;
using Unity.Mathematics;

namespace MasterFishing.Helpers
{
    public static class DropRequestHelper
    {
        private static readonly List<DropRequest> pendingDrops = new List<DropRequest>();

        public static void RequestDrop(int objectId, int amount, float3 position)
        {
            pendingDrops.Add(new DropRequest
            {
                ObjectId = objectId,
                Amount = amount,
                Position = position
            });
        }

        public static List<DropRequest> GetPendingDrops()
        {
            var copy = new List<DropRequest>(pendingDrops);
            pendingDrops.Clear();
            return copy;
        }

        public struct DropRequest
        {
            public int ObjectId;
            public int Amount;
            public float3 Position;
        }
    }
}