using HarmonyLib;
using PugMod;
using System.Collections.Generic;
using System.Linq;

namespace ItemSpawner.Patches
{
    [HarmonyPatch(typeof(CraftingSelectorData), "UpdateList")]
    public static class FilterObjectsPatch
    {
        private const int VanillaIdThreshold = 30000;

        private static readonly List<ObjectID> MultiBiomeItems = new List<ObjectID>
        {
            ObjectID.FallingRockDestructible
        };

        private static readonly List<ObjectID> PouchItems = new List<ObjectID>
        {
             API.Authoring.GetObjectID("LargeArtPouch"),
             API.Authoring.GetObjectID("LargeCircuitryPouch"),
             API.Authoring.GetObjectID("LargeExplosivePouch"),
             API.Authoring.GetObjectID("LargeFoodPouch")
        };

        private static readonly List<ObjectID> CraftingStationItems = new List<ObjectID>
        {
            API.Authoring.GetObjectID("DecoHallDecorTable"),
            API.Authoring.GetObjectID("MagicWorkbench")
        };

        private static HashSet<ObjectID> _ownModdedIds;
        private static HashSet<ObjectID> OwnModdedIds()
        {
            if (_ownModdedIds == null)
            {
                _ownModdedIds = new HashSet<ObjectID>();
                _ownModdedIds.UnionWith(MultiBiomeItems);
                _ownModdedIds.UnionWith(PouchItems);
                _ownModdedIds.UnionWith(CraftingStationItems);
            }
            return _ownModdedIds;
        }

        static void Postfix(CraftingSelectorData __instance)
        {
            if (ItemSpawnerMod.IsDedicatedServer) return;

            List<CraftingSelectorData.RecipeSlot> slots = __instance.CurrentObjects;

            RemoveForeignModdedItems(slots);

            HashSet<int> existingIds = new HashSet<int>(slots.Select(s => s.Index));

            foreach (CraftingSelectorFilter f in __instance.filters)
            {
                if (f is CraftingSelectorFilterCategory catFilter && catFilter.Category != null)
                {
                    string parent = catFilter.Category.ParentCategory?.category;
                    string child = catFilter.Category.category;

                    if (parent == "Environment" && child == "MultiBiome")
                    {
                        AddMultiBiomeItems(slots, existingIds);
                        break;
                    }
                    else if (parent == "Equipment" && child == "Pouch")
                    {
                        AddPouchItems(slots, existingIds);
                        break;
                    }
                    else if (parent == "Building" && child == "CraftingStation")
                    {
                        AddCraftingStationItems(slots, existingIds);
                        break;
                    }
                }
            }
        }

        private static void RemoveForeignModdedItems(List<CraftingSelectorData.RecipeSlot> slots)
        {
            if (!ItemSpawnerMod.IsRealCreativeWorld)
            {
                HashSet<ObjectID> ownIds = OwnModdedIds();

                slots.RemoveAll(s => (int)s.ObjectData.objectID >= VanillaIdThreshold && !ownIds.Contains(s.ObjectData.objectID));

                for (int i = 0; i < slots.Count; i++)
                {
                    CraftingSelectorData.RecipeSlot slot = slots[i];
                    slot.Index = i;
                    slots[i] = slot;
                }
            }
        }

        private static void AddMultiBiomeItems(List<CraftingSelectorData.RecipeSlot> slots, HashSet<int> existingIds)
        {
            foreach (ObjectID id in MultiBiomeItems)
                AddObjectToSlots(slots, id, existingIds);
        }

        private static void AddPouchItems(List<CraftingSelectorData.RecipeSlot> slots, HashSet<int> existingIds)
        {
            foreach (ObjectID id in PouchItems)
                AddObjectToSlots(slots, id, existingIds);
        }

        private static void AddCraftingStationItems(List<CraftingSelectorData.RecipeSlot> slots, HashSet<int> existingIds)
        {
            foreach (ObjectID id in CraftingStationItems)
                AddObjectToSlots(slots, id, existingIds);
        }

        private static void AddObjectToSlots(List<CraftingSelectorData.RecipeSlot> slots, ObjectID objectID, HashSet<int> existingIds)
        {
            if (objectID == ObjectID.None) return;
            ObjectInfo info = PugDatabase.GetObjectInfo(objectID, 0);
            if (info == null || info.icon == null) return;

            int slotIndex = slots.Count;
            if (existingIds.Add(slotIndex))
            {
                slots.Add(new CraftingSelectorData.RecipeSlot
                {
                    Index = slotIndex,
                    ObjectData = new ObjectData { objectID = objectID, variation = 0 }
                });
            }
        }
    }
}