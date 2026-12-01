namespace ShredderPlus.Modifiers
{
    internal static class ShredderRecipeModifier
    {
        public static void Apply()
        {
            var shredderInfo = PugDatabase.GetObjectInfo(ObjectID.Shredder, 0);
            if (shredderInfo == null) return;

            shredderInfo.requiredObjectsToCraft.Clear();

            shredderInfo.requiredObjectsToCraft.Add(new CraftingObject
            {
                objectID = ObjectID.CopperBar,
                amount = 25
            });
        }
    }
}