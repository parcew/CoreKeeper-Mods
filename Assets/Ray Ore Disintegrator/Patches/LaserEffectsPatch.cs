using HarmonyLib;
using System.Linq;
using Unity.Entities;

namespace RayOreDisintegrator.Patches
{
    [HarmonyPatch(typeof(EffectEventExtensions), "PlayEffect")]
    internal static class LaserEffectsPatch
    {
        static bool Prefix(EffectEventCD effectEvent, Entity callerEntity, World world)
        {
            if (callerEntity == Entity.Null || world == null) return true;
            var em = world.EntityManager;
            bool isLaser = false;

            if (em.HasComponent<EquippedObjectCD>(callerEntity))
            {
                var eq = em.GetComponentData<EquippedObjectCD>(callerEntity);
                if (em.HasComponent<ObjectDataCD>(eq.equipmentPrefab))
                {
                    var data = em.GetComponentData<ObjectDataCD>(eq.equipmentPrefab);
                    isLaser = RayOreDisintegratorMod.LaserWeaponIDs.Contains(data.objectID);
                }
            }

            if (!isLaser) return true;

            if (effectEvent.effectID == EffectID.FailedHit ||
                effectEvent.effectID == EffectID.FailedHitWithSparks)
            {
                Manager.effects.PlayPuff(PuffID.ElectricSpark, effectEvent.position1, 50, false, 0);
                Manager.effects.PlayPuff(PuffID.ElectricHit, effectEvent.position1, 25, false, 0);
                return false;
            }

            if (effectEvent.effectID == EffectID.Emote)
            {
                if (effectEvent.value1 == (int)Emote.EmoteType.RequiresDrill ||
                    effectEvent.value1 == (int)Emote.EmoteType.NeedHigherMiningSkill)
                    return false;
            }

            return true;
        }
    }
}