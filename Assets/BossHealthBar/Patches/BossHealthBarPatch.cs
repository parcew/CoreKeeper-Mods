using System.Collections.Generic;
using HarmonyLib;
using Unity.Entities;
using BossHealthBar.Helpers;
using BossHealthBar.Utilities;

namespace BossHealthBar.Patches
{
    [HarmonyPatch(typeof(HealthBar), nameof(HealthBar.UpdateHealthBar))]
    public static class BossHealthBarPatch
    {
        private static readonly Dictionary<HealthBar, float> _lastKnownRatio =
            new Dictionary<HealthBar, float>();

        private static readonly List<HealthBar> _staleBuffer = new List<HealthBar>();

        public static void ClearCache() => _lastKnownRatio.Clear();

        internal static void EnsureBaseline(HealthBar bar)
        {
            if (bar != null && !_lastKnownRatio.ContainsKey(bar))
                _lastKnownRatio[bar] = 1f;
        }

        public static void PurgeStaleEntries()
        {
            _staleBuffer.Clear();

            foreach (KeyValuePair<HealthBar, EntityMonoBehaviour> pair in BossHealthBarOwnerMap.Enumerate())
            {
                if (pair.Key == null || pair.Value == null)
                    _staleBuffer.Add(pair.Key);
            }

            for (int i = 0; i < _staleBuffer.Count; i++)
            {
                BossHealthBarOwnerMap.Remove(_staleBuffer[i]);
                _lastKnownRatio.Remove(_staleBuffer[i]);
            }
        }

        private static void Postfix(HealthBar __instance, float value)
        {
            if (__instance == null || __instance.root == null)
                return;

            if (!BossHealthBarOwnerMap.TryGetOwner(__instance, out EntityMonoBehaviour owner) || owner == null)
            {
                __instance.root.SetActive(false);
                return;
            }

            if (owner is RobotBossLeg) return;
            if (BossHealthBarUtils.IsCoreBossOrb(owner)) return;
            if (BossHealthBarUtils.IsWallBossBulb(owner)) return;

            __instance.root.SetActive(false);

            Entity bossEntity = BossHealthBarUtils.GetBossEntity(owner);
            if (bossEntity == Entity.Null)
                return;

            bool damaged = false;
            if (_lastKnownRatio.TryGetValue(__instance, out float previousValue) && value < previousValue)
                damaged = true;

            _lastKnownRatio[__instance] = value;

            if (!damaged)
                return;

            BossHealthBarHelper.NotifyBossHit(bossEntity);
        }
    }
}