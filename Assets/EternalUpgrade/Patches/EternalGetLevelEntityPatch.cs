using HarmonyLib;
using Unity.Entities;

namespace EternalUpgrade.Patches
{
    [HarmonyPatch(typeof(EntityUtility), "GetLevelEntity", new System.Type[] {
        typeof(Entity),
        typeof(ObjectDataCD),
        typeof(BufferLookup<LevelEntitiesBuffer>),
        typeof(ComponentLookup<LevelCD>)
    })]
    public static class EternalGetLevelEntityPatch
    {
        static void Prefix(Entity prefabEntity, ref ObjectDataCD objectData, BufferLookup<LevelEntitiesBuffer> levelEntitiesBuffer)
        {
            if (objectData.variation <= 0) return;

            if (levelEntitiesBuffer.TryGetBuffer(prefabEntity, out var buffer))
            {
                int maxIndex = buffer.Length - 1;
                if (objectData.variation > maxIndex)
                {
                    objectData.variation = maxIndex;
                }
            }
        }
    }
}