using System.Collections.Generic;
using System.Linq;
using Unity.Entities;
using UnityEngine;
using Pug.Automation;
using PugMod;
using ExtraPouches.Config;

namespace ExtraPouches.Modifiers
{
    public static class PouchPrefabModifier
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
            var world = entityManager.World;

            if (_pendingCraftables.Count > 0)
            {
                for (int i = 0; i < _pendingCraftables.Count; i++)
                {
                    if (_pendingCraftables[i].station != objectId) continue;

                    if (authoringData.TryGetComponent<CraftingAuthoring>(out var crafting))
                    {
                        var craftable = _pendingCraftables[i].craftable;

                        if (!crafting.canCraftObjects.Exists(x => x.objectID == craftable.objectID))
                        {
                            var emptyIndex = crafting.canCraftObjects.FindIndex(x => x.objectID == ObjectID.None);
                            if (emptyIndex > -1)
                                crafting.canCraftObjects[emptyIndex] = craftable;
                            else
                                crafting.canCraftObjects.Add(craftable);
                        }
                    }
                }
            }

            ObjectCategoryTag? tagToAdd = null;

            if (IsCreatureOrNPC(entity, entityManager)) return;
            if (authoringData.name == "DroppedItem") return;

            if (PouchConfig.ExplosiveForceIncludeItems.Contains(objectId))
            {
                tagToAdd = ObjectCategoryTag.Bomb;
            }
            else if (PouchConfig.CircuitForceIncludeItems.Contains(objectId))
            {
                tagToAdd = PouchConfig.CircuitTag;
            }
            else if (PouchConfig.ArtForceIncludeItems.Contains(objectId))
            {
                tagToAdd = PouchConfig.ArtTag;
            }
            else if (PouchConfig.FoodForceIncludeItems.Contains(objectId))
            {
                if (!entityManager.HasComponent<ObjectCategoryTagsCD>(entity))
                    entityManager.AddComponent<ObjectCategoryTagsCD>(entity);

                var tags = EntityUtility.TryGetComponentData<ObjectCategoryTagsCD>(entity, world, out var existing)
                    ? existing
                    : new ObjectCategoryTagsCD();

                tags.tagsBitMask |= 1UL << (int)ObjectCategoryTag.UncommonOrLowerCookedFood;
                tags.tagsBitMask |= 1UL << (int)ObjectCategoryTag.RareOrHigherCookedFood;
                entityManager.SetComponentData(entity, tags);
                return;
            }
            else if (EntityUtility.TryGetComponentData<InstrumentCD>(entity, world, out _))
            {
                tagToAdd = PouchConfig.ArtTag;
            }
            else if (EntityUtility.TryGetComponentData<ElectricityCD>(entity, world, out _))
            {
                tagToAdd = PouchConfig.CircuitTag;
            }
            else if (EntityUtility.TryGetComponentData<PugAutomationCD>(entity, world, out var auto))
            {
                if (auto.type != AutomationType.Storage &&
                    auto.type != AutomationType.None &&
                    auto.type != AutomationType.Mineable &&
                    auto.type != AutomationType.HarvestablePlant)
                {
                    tagToAdd = PouchConfig.CircuitTag;
                }
            }
            else if (entityManager.HasComponent<IsExplosiveCD>(entity))
            {
                tagToAdd = ObjectCategoryTag.Bomb;
            }

            if (tagToAdd.HasValue && PouchConfig.CircuitExcludeItems.Contains(objectId)) return;

            if (tagToAdd.HasValue)
            {
                if (!entityManager.HasComponent<ObjectCategoryTagsCD>(entity))
                    entityManager.AddComponent<ObjectCategoryTagsCD>(entity);

                if (EntityUtility.TryGetComponentData<ObjectCategoryTagsCD>(entity, world, out var tags))
                {
                    tags.tagsBitMask |= 1UL << (int)tagToAdd.Value;
                    entityManager.SetComponentData(entity, tags);
                }
            }
        }

        private static bool IsCreatureOrNPC(Entity entity, EntityManager entityManager)
        {
            return entityManager.HasComponent<CattleCD>(entity) ||
                   entityManager.HasComponent<EnemyCD>(entity) ||
                   entityManager.HasComponent<MerchantCD>(entity) ||
                   entityManager.HasComponent<PetCD>(entity) ||
                   entityManager.HasComponent<MinionCD>(entity) ||
                   entityManager.HasComponent<ProjectileCD>(entity);
        }
    }
}