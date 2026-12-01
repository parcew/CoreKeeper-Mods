using UnityEngine;
using HarmonyLib;

namespace ItemSpawner.Patches
{
    [HarmonyPatch(typeof(CraftingSelectorSlot), "OnLeftClicked")]
    public static class CraftingSelectorSlotPatch
    {
        static bool Prefix(CraftingSelectorSlot __instance, bool mod1, bool mod2)
        {
            if (ItemSpawnerMod.IsDedicatedServer) return true;

            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                PlayerController player = Manager.main.player;
                if (player == null || player.playerCommandSystem == null || __instance.ObjectData.objectID == ObjectID.None)
                    return false;

                ObjectInfo info = PugDatabase.GetObjectInfo(__instance.ObjectData.objectID, __instance.ObjectData.variation);
                if (!info.isStackable) return true;

                SpawnBypass.Active = true;
                player.playerCommandSystem.CreateAndDropEntity(
                    __instance.ObjectData.objectID,
                    player.WorldPosition,
                    9999,
                    player.entity,
                    __instance.ObjectData.variation
                );
                SpawnBypass.Active = false;

                AudioManager.Sfx(SfxID.twitch, __instance.transform.position, 0.1f, 0.55f, 0.1f, true, AudioManager.MixerGroupEnum.EFFECTS, false, true, false, 16f, 10f, true, true, false, false, 0f, false, 0, 1f, 0f, 1f, 0f);
                __instance.SetAnimationTrigger(-1023692900);

                return false;
            }
            return true;
        }
    }
}