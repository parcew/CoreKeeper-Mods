using HarmonyLib;
using Pug.Conversion;
using UnityEngine;

namespace ItemSpawner.Patches
{
    [HarmonyPatch]
    public static class ConversionManagerPatch
    {
        private static readonly ObjectID[] ImmuneEmitterIDs = new ObjectID[]
        {
            ObjectID.ImmuneZoneEmitter,
            ObjectID.ImmuneZoneEmitterMedium,
            ObjectID.ImmuneZoneEmitterLarge
        };

        [HarmonyPatch(typeof(ConversionManager), "RunConverters")]
        [HarmonyPrefix]
        private static void BeforeConvert(GameObject gameObject)
        {
            var entityData = gameObject.GetComponent<EntityMonoBehaviourData>();
            if (entityData == null) return;

            if (System.Array.IndexOf(ImmuneEmitterIDs, entityData.objectInfo.objectID) >= 0)
            {
                entityData.objectInfo.objectType = ObjectType.PlaceablePrefab;
            }
        }
    }
}