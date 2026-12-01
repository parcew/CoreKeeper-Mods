using Unity.Entities;
using UnityEngine;
using BossHealthBar.Patches;

namespace BossHealthBar.Helpers
{
    public static class BossArmorBarHelper
    {
        private const float MaxDistanceSq = 400f;

        public static void Reset()
        {
        }

        public static void Update()
        {
            if (BossHealthBarMod.ArmorUIController == null) return;
            if (BossHealthBarMod.ArmorUIInstance == null) return;

            if (Manager.main?.player == null || Manager.ecs?.ClientWorld == null)
            {
                Hide();
                return;
            }

            if ((Manager.ui != null && Manager.ui.isAnyInventoryShowing) ||
                (Manager.menu != null && Manager.menu.IsAnyMenuActive()))
            {
                Hide();
                return;
            }

            Vector3 playerPos = Manager.main.player.transform.position;
            Entity best = Entity.Null;
            int bestCur = 0;
            int bestMax = 0;
            float bestDistSq = MaxDistanceSq;

            foreach (var kvp in BossHealthBarOwnerMap.Enumerate())
            {
                EntityMonoBehaviour mono = kvp.Value;
                if (mono == null) continue;
                if (mono.isHidden) continue;
                if (!(mono is HydraBoss hydra)) continue;

                Entity hydraEntity = mono.entity;
                if (hydraEntity == Entity.Null) continue;

                EntityManager em = Manager.ecs.ClientWorld.EntityManager;
                if (!em.Exists(hydraEntity)) continue;

                if (em.HasComponent<HydraBossCD>(hydraEntity))
                {
                    HydraBossCD cd = EntityUtility.GetComponentData<HydraBossCD>(hydraEntity, Manager.ecs.ClientWorld);
                    if (cd.isGhost) continue;
                }

                int curArmor = EntityUtility.GetConditionEffectValue(ConditionEffect.ProtectiveArmor, hydraEntity, Manager.ecs.ClientWorld);
                if (curArmor <= 0) continue;

                int maxArmor = Mathf.RoundToInt(hydra.GetMaxHealth() * 0.3f);
                if (maxArmor <= 0) continue;

                float distSq = Vector3.SqrMagnitude(mono.transform.position - playerPos);
                if (distSq > bestDistSq) continue;

                bestDistSq = distSq;
                best = hydraEntity;
                bestCur = curArmor;
                bestMax = maxArmor;
            }

            if (best == Entity.Null)
            {
                Hide();
                return;
            }

            BossHealthBarHelper.NotifyBossHit(best);

            if (!BossHealthBarMod.ArmorUIInstance.activeSelf)
            {
                BossHealthBarMod.ArmorUIController.ResetCache();
                BossHealthBarMod.ArmorUIController.Show();
            }

            BossHealthBarMod.ArmorUIController.SetArmor(bestCur, bestMax);
        }

        private static void Hide()
        {
            if (BossHealthBarMod.ArmorUIInstance != null && BossHealthBarMod.ArmorUIInstance.activeSelf)
                BossHealthBarMod.ArmorUIController.Hide();
        }
    }
}