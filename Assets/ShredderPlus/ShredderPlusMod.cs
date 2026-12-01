using Unity.Entities;
using UnityEngine;
using PugMod;
using ShredderPlus.Loot;

namespace ShredderPlus
{
    public class ShredderPlusMod : IMod
    {
        public const string Name = "Shredder Plus";
        public const string Version = "1.1.0";
        private static bool lootInitialized = false;

        private static readonly CraftingAuthoring.CraftableObject ShredderCraftable = new CraftingAuthoring.CraftableObject
        {
            objectID = ObjectID.Shredder,
            amount = 1
        };

        private const ObjectID TargetWorkbench = ObjectID.WoodenWorkBench;

        public void EarlyInit()
        {
            API.Authoring.OnObjectTypeAdded += OnObjectTypeAdded;
            API.Authoring.OnObjectTypeAdded += Modifiers.ExtractablePrefabModifier.ModifyPrefab;
            Debug.Log($"[{Name}] v{Version} loaded!");
        }

        public void Init()
        {
            Modifiers.ShredderRecipeModifier.Apply();
        }

        public void Update() { }
        public void ModObjectLoaded(Object obj) { }

        public void Shutdown()
        {
            API.Authoring.OnObjectTypeAdded -= OnObjectTypeAdded;
            API.Authoring.OnObjectTypeAdded -= Modifiers.ExtractablePrefabModifier.ModifyPrefab;
            Modifiers.ExtractablePrefabModifier.Dispose();
        }

        private static void OnObjectTypeAdded(Entity entity, GameObject authoringData, EntityManager entityManager)
        {
            if (!authoringData.TryGetComponent<IEntityMonoBehaviourData>(out var data)) return;
            var objectInfo = data.ObjectInfo;
            if (objectInfo == null) return;

            var objectID = objectInfo.objectID;
            if (objectID != TargetWorkbench) return;

            if (!authoringData.TryGetComponent<CraftingAuthoring>(out var crafting)) return;

            if (crafting.canCraftObjects.Exists(x => x.objectID == ShredderCraftable.objectID)) return;

            var emptyIndex = crafting.canCraftObjects.FindIndex(x => x.objectID == ObjectID.None);
            if (emptyIndex > -1)
                crafting.canCraftObjects[emptyIndex] = ShredderCraftable;
            else
                crafting.canCraftObjects.Add(ShredderCraftable);

            Debug.Log($"[{Name}] Injected {ShredderCraftable.objectID} into {TargetWorkbench}.");
        }

        internal static void EnsureLootInitialized()
        {
            if (lootInitialized) return;
            lootInitialized = true;

            var world = World.DefaultGameObjectInjectionWorld;
            if (world == null || !world.IsCreated)
            {
                lootInitialized = false;
                return;
            }

            var em = world.EntityManager;
            EntityQuery dbQuery = em.CreateEntityQuery(ComponentType.ReadOnly<PugDatabase.DatabaseBankCD>());
            try
            {
                if (!dbQuery.TryGetSingleton<PugDatabase.DatabaseBankCD>(out var dbBank))
                {
                    lootInitialized = false;
                    return;
                }

                LootSalvaged.Initialize(em, dbBank.databaseBankBlob);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[{Name}] Failed to initialize loot table: {e}");
                lootInitialized = false;
            }
            finally
            {
                dbQuery.Dispose();
            }
        }
    }
}