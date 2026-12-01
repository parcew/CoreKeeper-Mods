using System.Collections.Generic;
using UnityEngine;

namespace QuickPotionMod.Utilities
{
    public static class VisualCooldownTimer
    {
        private static readonly Dictionary<int, (float end, float total)> _timers = new();

        public static void SetTimer(int slotIndex, float duration)
        {
            _timers[slotIndex] = (Time.time + duration, duration);
        }

        public static float GetNormalized(int slotIndex)
        {
            if (!_timers.TryGetValue(slotIndex, out var t))
                return -1f;

            float remaining = t.end - Time.time;
            if (remaining <= 0f)
            {
                _timers.Remove(slotIndex);
                return -1f;
            }
            return Mathf.Clamp01(remaining / t.total);
        }
    }
}