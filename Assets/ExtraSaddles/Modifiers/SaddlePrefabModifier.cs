using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;
using PugMod;

namespace ExtraSaddles.Modifiers
{
    public static class SaddlePrefabModifier
    {
        private static readonly List<(ObjectID station, CraftingAuthoring.CraftableObject craftable)> _pendingCraftables = new();

        public static void ApplyAll() => API.Authoring.OnObjectTypeAdded += OnObjectTypeAdded;

        public static void RevertAll()
        {
            API.Authoring.OnObjectTypeAdded -= OnObjectTypeAdded;
            _pendingCraftables.Clear();
        }

        public static void InjectCraftableObject(ObjectID station, CraftingAuthoring.CraftableObject craftable)
        {
            _pendingCraftables.Add((station, craftable));
        }

        private static void OnObjectTypeAdded(Entity entity, GameObject authoringData, EntityManager entityManager)
        {
            if (!authoringData.TryGetComponent<IEntityMonoBehaviourData>(out var data)) return;

            var objectId = data.ObjectInfo.objectID;

            if (objectId == ObjectID.Saddle)
            {
                data.ObjectInfo.rarity = Rarity.Common;
                return;
            }

            if (objectId == ObjectID.ImprovedSaddle)
            {
                data.ObjectInfo.rarity = Rarity.Uncommon;
                data.ObjectInfo.requiredObjectsToCraft.Clear();
                data.ObjectInfo.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.GoldBar, amount = 10 });
                data.ObjectInfo.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.IronBar, amount = 10 });
                data.ObjectInfo.requiredObjectsToCraft.Add(new CraftingObject { objectID = ObjectID.Fiber, amount = 10 });
                return;
            }

            if (_pendingCraftables.Count == 0) return;

            bool isTargetStation = false;
            for (int i = 0; i < _pendingCraftables.Count; i++)
            {
                if (_pendingCraftables[i].station == objectId) { isTargetStation = true; break; }
            }
            if (!isTargetStation) return;

            if (!authoringData.TryGetComponent<CraftingAuthoring>(out var crafting)) return;

            for (int i = 0; i < _pendingCraftables.Count; i++)
            {
                if (_pendingCraftables[i].station != objectId) continue;

                var craftable = _pendingCraftables[i].craftable;
                if (crafting.canCraftObjects.Exists(x => x.objectID == craftable.objectID)) continue;

                var emptyIndex = crafting.canCraftObjects.FindIndex(x => x.objectID == ObjectID.None);
                if (emptyIndex > -1)
                    crafting.canCraftObjects[emptyIndex] = craftable;
                else
                    crafting.canCraftObjects.Add(craftable);
            }
        }
    }
}