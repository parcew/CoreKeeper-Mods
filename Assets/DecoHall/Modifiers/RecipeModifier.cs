using Unity.Entities;
using UnityEngine;

namespace DecoHall.Modifiers
{
    internal static class RecipeModifier
    {
        public static void OnObjectTypeAdded(Entity entity, GameObject authoring, EntityManager em)
        {
            if (!authoring.TryGetComponent<IEntityMonoBehaviourData>(out var data)) return;
            var info = data.ObjectInfo;

            switch (info.objectID)
            {
                case ObjectID.LarvaskinRug:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.LarvaMeat, amount = 1 });
                    break;
                case ObjectID.LarvaskinRugRed:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.LarvaMeat, amount = 1 });
                    break;
                case ObjectID.LarvaBBQ:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.LarvaMeat, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallClayBlock, amount = 1 });
                    break;
                case ObjectID.LarvaSkewer:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.LarvaMeat, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 1 });
                    break;
                case ObjectID.LarvaskinTent:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.LarvaMeat, amount = 1 });
                    break;
                case ObjectID.SpearRack:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 1 });
                    break;
                case ObjectID.Kiln1:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallClayBlock, amount = 5 });
                    break;
                case ObjectID.Kiln2:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallClayBlock, amount = 3 });
                    break;
                case ObjectID.LeatherFrameSmall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.LarvaMeat, amount = 1 });
                    break;
                case ObjectID.LeatherFrame:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 3 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.LarvaMeat, amount = 1 });
                    break;
                case ObjectID.BrokenStonePillar:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 5 });
                    break;
                case ObjectID.StonePedestal:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 2 });
                    break;
                case ObjectID.CavelingTable:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 3 });
                    break;
                case ObjectID.CavelingChair:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 2 });
                    break;
                case ObjectID.CavelingToilet:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 1 });
                    break;
                case ObjectID.CavelingBed:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 1 });
                    break;
                case ObjectID.WaterWell:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 3 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Bucket, amount = 1 });
                    break;
                case ObjectID.CavelingThrone:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 2 });
                    break;
                case ObjectID.GraveTree:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.RootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.NatureDestructible, amount = 1 });
                    break;
                case ObjectID.BigJungleTree:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.RootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GiantMushroom2, amount = 1 });
                    break;
                case ObjectID.AbandonedCampTent:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    break;
                case ObjectID.AbandonedCampMatress:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 3 });
                    break;
                case ObjectID.MoldTree:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.RootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.MoldDestructible, amount = 1 });
                    break;
                case ObjectID.MoldWell:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 3 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.MoldDestructible, amount = 1 });
                    break;
                case ObjectID.MoldPillar:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.MoldDestructible, amount = 1 });
                    break;
                case ObjectID.RuinsCoreRelief:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.BigFloorTileGemstone:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.BigFloorTileCaveling:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.BigFloorTileScholar:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.InfoBoardSmall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 5 });
                    break;
                case ObjectID.InfoBoardLarge:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 10 });
                    break;
                case ObjectID.InfoBoardBroken:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SmallBomb, amount = 1 });
                    break;
                case ObjectID.RuinsPedestal:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 2 });
                    break;
                case ObjectID.RuinsTableSmall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.RuinsTable:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.VendingMachine:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 20 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ElectricityGenerator, amount = 1 });
                    break;
                case ObjectID.VendingMachineBroken:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 20 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ElectricityGenerator, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SmallBomb, amount = 1 });
                    break;
                case ObjectID.RuinsGate:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 8 });
                    break;
                case ObjectID.SignTextMetropolis:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 10 });
                    break;
                case ObjectID.CrystalLamp:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Torch, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 2 });
                    break;
                case ObjectID.ContributorItem1:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralPlank, amount = 2 });
                    break;
                case ObjectID.KelpTree:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralRootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralWood, amount = 1 });
                    break;
                case ObjectID.DriftwoodTable:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralWood, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralPlank, amount = 10 });
                    break;
                case ObjectID.DriftwoodStool:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralWood, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralPlank, amount = 5 });
                    break;
                case ObjectID.FishingNetRack:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralWood, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 3 });
                    break;
                case ObjectID.WoodenSign1:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralWood, amount = 10 });
                    break;
                case ObjectID.WoodenSign2:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralWood, amount = 10 });
                    break;
                case ObjectID.ContributorItem0:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wool, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 3 });
                    break;
                case ObjectID.PlanterBox:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallClayBlock, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 10 });
                    break;
                case ObjectID.RuinsStool:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 2 });
                    break;
                case ObjectID.RuinsShelfSmall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 3 });
                    break;
                case ObjectID.RuinsShelfLarge:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 5 });
                    break;
                case ObjectID.RuinsFireplace:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 3 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Torch, amount = 1 });
                    break;
                case ObjectID.RuinsCavelingPillar:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCityBlock, amount = 5 });
                    break;
                case ObjectID.PlumeTree:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.RootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.DesertDestructible, amount = 1 });
                    break;
                case ObjectID.ObeliskSmall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 5 });
                    break;
                case ObjectID.ObeliskTall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 10 });
                    break;
                case ObjectID.TempleGlyphWall1:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 15 });
                    break;
                case ObjectID.TempleGlyphWall2:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 15 });
                    break;
                case ObjectID.SmallTempleRug:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 3 });
                    break;
                case ObjectID.LargeTempleRug:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 5 });
                    break;
                case ObjectID.TemplePillar:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 10 });
                    break;
                case ObjectID.OasisSucculent:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.RootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GreenDesertDestructible, amount = 1 });
                    break;
                case ObjectID.OasisSucculentLarge:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.RootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GreenDesertDestructible, amount = 2 });
                    break;
                case ObjectID.GrimyStoneBookshelf:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock2, amount = 2 });
                    break;
                case ObjectID.GrimyStoneBookshelfLarge:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock2, amount = 3 });
                    break;
                case ObjectID.GrimyStoneTable:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock2, amount = 2 });
                    break;
                case ObjectID.MetalGrateBridge:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CopperBar, amount = 1 });
                    break;
                case ObjectID.EmberPit:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Torch, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    break;
                case ObjectID.SmithingBellow:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.LavaPost1:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.LavaPost2:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 20 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 2 });
                    break;
                case ObjectID.Wheelbarrow:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 3 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 1 });
                    break;
                case ObjectID.LucentOakTree:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.RootSeed, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CrystalDestructible, amount = 1 });
                    break;
                case ObjectID.CrystalTent:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CrystalDestructible, amount = 2 });
                    break;
                case ObjectID.AlienFloorVent:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallAlienBlock, amount = 1 });
                    break;
                case ObjectID.AlienTechCrystalLight:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallCrystalBlock, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Torch, amount = 1 });
                    break;
                case ObjectID.AlienObeliskTall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallAlienBlock, amount = 5 });
                    break;
                case ObjectID.AlienObeliskSmall:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallAlienBlock, amount = 2 });
                    break;
                case ObjectID.TempleGuardianStatue:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    break;
                case ObjectID.TempleGuardianStatueRaided:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SmallBomb, amount = 1 });
                    break;
                case ObjectID.TempleGlyphBlock:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 5 });
                    break;
                case ObjectID.TempleGlyphBlockBroken:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SmallBomb, amount = 1 });
                    break;
                case ObjectID.TemplePedestal:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    break;
                case ObjectID.TempleThrone:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 10 });
                    break;
                case ObjectID.TempleAzeosUrn:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 3 });
                    break;
                case ObjectID.TempleRaAkarUrn:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 3 });
                    break;
                case ObjectID.TempleOmorothUrn:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 3 });
                    break;
                case ObjectID.EmptyGrave:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SmallBomb, amount = 1 });
                    break;
                case ObjectID.BrokenGrave:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    break;
                case ObjectID.IntactGrave:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    break;
                case ObjectID.TiltedGrave:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallDesertTempleBlock, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    break;
                case ObjectID.RuinsPiece1:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 10 });
                    break;
                case ObjectID.RuinsPiece2:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 15 });
                    break;
                case ObjectID.RuinsPiece3:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 10 });
                    break;
                case ObjectID.RuinsPiece4:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.WallStoneBlock, amount = 20 });
                    break;
                case ObjectID.AFVendingMachine:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 2 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 20 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ElectricityGenerator, amount = 1 });
                    break;
                case ObjectID.AFWhiteBoard:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 1 });
                    break;
                case ObjectID.AFWaterCooler:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Glass, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ElectricityGenerator, amount = 1 });
                    break;
                case ObjectID.AFPortal:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CopperBar, amount = 100 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 100 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.OctarineBar, amount = 100 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CoralPlank, amount = 200 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.MechanicalPart, amount = 20 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 30 });
                    break;
                case ObjectID.MetalPallet:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 5 });
                    break;
                case ObjectID.MetalBarricade:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 5 });
                    break;
                case ObjectID.ColumnMonument:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 10 });
                    break;
                case ObjectID.SahabarMonument:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 10 });
                    break;
                case ObjectID.DrillMonument:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 10 });
                    break;
                case ObjectID.GearMonument:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 10 });
                    break;
                case ObjectID.WallThermostat:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 10 });
                    break;
                case ObjectID.WallGauge:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 1 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScrapPart, amount = 10 });
                    break;
                case ObjectID.WallMetalSheet:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 1 });
                    break;
            }
        }
    }
}