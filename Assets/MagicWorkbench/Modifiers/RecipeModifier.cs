using Unity.Entities;
using UnityEngine;

namespace MagicWorkbench.Modifiers
{
    internal static class RecipeModifier
    {
        public static void OnObjectTypeAdded(Entity entity, GameObject authoring, EntityManager em)
        {
            if (!authoring.TryGetComponent<IEntityMonoBehaviourData>(out var data)) return;
            var info = data.ObjectInfo;

            switch (info.objectID)
            {
                case ObjectID.BasicStaff:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 10 });
                    break;
                case ObjectID.SlimeStaff:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CopperBar, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Slime, amount = 5 });
                    break;
                case ObjectID.FireballStaff:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.TinBar, amount = 30 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 20 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Plank, amount = 5 });
                    break;
                case ObjectID.ArcaneStaff:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 40 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.MechanicalPart, amount = 5 });
                    break;
                case ObjectID.ApprenticeHelm:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 10 });
                    break;
                case ObjectID.ApprenticeBreastArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 20 });
                    break;
                case ObjectID.ApprenticePantsArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 15 });
                    break;
                case ObjectID.SoaringHelm:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.TinBar, amount = 20 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 5 });
                    break;
                case ObjectID.SoaringBreastArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.TinBar, amount = 30 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 5 });
                    break;
                case ObjectID.SoaringPantsArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.TinBar, amount = 25 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 5 });
                    break;
                case ObjectID.SwampMageHelm:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScarletBar, amount = 30 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 15 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientFeather, amount = 2 });
                    break;
                case ObjectID.SwampMageBreastArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScarletBar, amount = 40 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 15 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientFeather, amount = 4 });
                    break;
                case ObjectID.SwampMagePantsArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.ScarletBar, amount = 35 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 15 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientFeather, amount = 3 });
                    break;
                case ObjectID.SorcererHelm:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.OctarineBar, amount = 35 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 15 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SlipperySlime, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SeaShell, amount = 1 });
                    break;
                case ObjectID.SorcererBreastArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.OctarineBar, amount = 45 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 15 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SlipperySlime, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SeaShell, amount = 3 });
                    break;
                case ObjectID.SorcererPantsArmor:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.OctarineBar, amount = 40 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 15 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SlipperySlime, amount = 5 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.SeaShell, amount = 2 });
                    break;
                case ObjectID.SwiftFeather:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.CopperBar, amount = 10 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Wood, amount = 5 });
                    break;
                case ObjectID.RiftLensOffhand:
                    info.requiredObjectsToCraft.Clear();
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 50 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 25 });
                    info.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.AncientGemstone, amount = 10 });
                    break;
            }
        }
    }
}