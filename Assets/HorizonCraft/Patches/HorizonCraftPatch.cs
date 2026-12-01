using HarmonyLib;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Transforms;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace HorizonCraft.Patches
{
    [HarmonyPatch(typeof(CraftingHandler), nameof(CraftingHandler.GetNearbyChests))]
    public static class HorizonCraftPatch
    {
        private const float MaxDistance = 108f;
        private const float MaxDistanceSq = 11664f;
        private const int MaxChests = 100;
        private static int lastFrame;
        private static Entity lastEntity;
        private static List<Entity> lastResult;
        private static EntityQuery chestQuery;
        private static World lastWorld;

        public static bool Prefix(CraftingHandler __instance, ref List<Entity> __result)
        {
            PlayerController player = Manager.main.player;
            if (player == null) return true;

            Entity craftingEntity = __instance.craftingEntity;
            if (craftingEntity == Entity.Null) return true;

            var em = player.querySystem.EntityManager;
            World currentWorld = em.World;

            if (currentWorld != lastWorld)
            {
                chestQuery = default;
                lastResult = null;
                lastEntity = Entity.Null;
                lastWorld = currentWorld;
            }

            if (craftingEntity == lastEntity && Time.frameCount == lastFrame && lastResult != null)
            {
                __result = lastResult;
                return false;
            }

            float3 stationPos = em.GetComponentData<LocalTransform>(craftingEntity).Position;

            if (chestQuery == default)
            {
                chestQuery = em.CreateEntityQuery(
                    ComponentType.ReadOnly<InventoryAutoTransferEnabledCD>(),
                    ComponentType.ReadOnly<LocalTransform>()
                );
            }

            var chestEntities = chestQuery.ToEntityArray(Allocator.Temp);
            var transforms = chestQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp);

            var result = new List<Entity>(MaxChests);
            for (int i = 0; i < chestEntities.Length && result.Count < MaxChests; i++)
            {
                if (math.distancesq(stationPos, transforms[i].Position) <= MaxDistanceSq)
                    result.Add(chestEntities[i]);
            }

            chestEntities.Dispose();
            transforms.Dispose();

            lastFrame = Time.frameCount;
            lastEntity = craftingEntity;
            lastResult = result;

            __result = result;
            return false;
        }
    }
}