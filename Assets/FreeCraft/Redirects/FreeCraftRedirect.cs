namespace FreeCraft.Redirects
{
    internal static class FreeCraftRedirect
    {
        internal static bool TryRedirect(int visibleSlotIndex, bool mod1)
        {
            if (!Manager.ui.craftingMaterialsAreNotRequired)
                return false;

            PlayerController player = Manager.main.player;
            if (player == null)
                return true;

            CraftingHandler handler = player.activeCraftingHandler;
            if (handler == null)
                return true;

            CraftingHandler.RecipeInfo recipeInfo = handler.GetRecipeInfo(visibleSlotIndex);
            if (!recipeInfo.isValid || recipeInfo.objectID == ObjectID.None)
                return true;

            InventoryHandler mouse = player.mouseInventoryHandler;
            if (mouse == null)
                return true;

            ContainedObjectsBuffer outputBuffer = new ContainedObjectsBuffer
            {
                objectData = new ObjectDataCD
                {
                    objectID = recipeInfo.objectID,
                    amount = recipeInfo.amount
                }
            };

            if (!mouse.HasRoomForObject(player, outputBuffer))
            {
                if (!player.playerInventoryHandler.HasRoomForObject(player, mouse.GetContainedObjectData(0)))
                    return true;

                mouse.MoveAllToOrDrop(player, 0, player.playerInventoryHandler, player.transform.position, -1);
            }

            int numCrafts = 1;
            if (mod1)
            {
                ObjectInfo info = PugDatabase.GetObjectInfo(recipeInfo.objectID, 0);
                if (info != null && info.isStackable)
                    numCrafts = 10;
            }

            int num3 = (recipeInfo.amount - 1) * numCrafts;

            mouse.CraftItem(player, recipeInfo.objectID, numCrafts, num3);
            return true;
        }
    }
}