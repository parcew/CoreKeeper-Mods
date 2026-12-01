using UnityEngine;
using Random = UnityEngine.Random;
using Unity.Mathematics;
using MasterFishing.UI;
using MasterFishing.Menu;

namespace MasterFishing.Helpers
{
    public static class FishingComboHelper
    {
        private static int consecutiveFishesCounter = 0;
        private static int totalComboEventsCounter = 0;
        private static float lastComboSoundTime = -999f;
        private static double lastFireworkDSPTime = 0;
        private static readonly Color modMainBlueColor = new Color(0f, 0.7f, 1f);
        private static readonly Color maxComboColor = new Color(1f, 0.84f, 0f);

        public static void BreakCombo()
        {
            consecutiveFishesCounter = 0;
            lastComboSoundTime = -999f;
            lastFireworkDSPTime = 0;
        }

        public static void ResetFishingCombo()
        {
            consecutiveFishesCounter = 0;
            totalComboEventsCounter = 0;
            lastComboSoundTime = -999f;
            lastFireworkDSPTime = 0;
            UIBridge.RaiseComboEventsUpdated(0);
        }

        private static bool IsFish(ObjectID itemId)
        {
            ObjectInfo info = PugDatabase.GetObjectInfo(itemId, 0);
            return info?.tags?.Contains(ObjectCategoryTag.Fish) ?? false;
        }

        private static void SpawnFireworks(Vector3 center, int count = 12, float radius = 4f)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 randomCircle = Random.insideUnitCircle * radius;
                Vector3 pos = center + new Vector3(randomCircle.x, randomCircle.y, 0f);
                PuffID puff = (Random.value < 0.5f) ? PuffID.Firework : PuffID.Confetti;
                Manager.effects.PlayPuff(puff, pos, 1, false, 0);
            }
        }

        private static void PlayFireworkRush(Vector3 position)
        {
            double now = AudioSettings.dspTime;
            if (now < lastFireworkDSPTime + 0.5) return;
            lastFireworkDSPTime = now;

            var sfxInfo = Manager.audio.sfxTable.GetSfxInfo(SfxTableID.fireworkExplodeSparkles);
            if (sfxInfo == null || sfxInfo.sounds == null || sfxInfo.sounds.Count == 0) return;

            SfxID sfxID = Manager.audio.InspectorFriendlySfxIDToSfxID(sfxInfo.sounds[0].sfx);

            float pitch1 = Random.Range(0.9f, 1.0f);
            float pitch2 = Random.Range(1.0f, 1.1f);
            float pitch3 = Random.Range(0.95f, 1.05f);

            var s1 = AudioManager.Sfx(sfxID, position, pitch: pitch1);
            var s2 = AudioManager.Sfx(sfxID, position, pitch: pitch2);
            var s3 = AudioManager.Sfx(sfxID, position, pitch: pitch3);

            if (s1 != null) s1.audioSource.PlayScheduled(now);
            if (s2 != null) s2.audioSource.PlayScheduled(now + 0.15);
            if (s3 != null) s3.audioSource.PlayScheduled(now + 0.30);
        }

        public static void OnItemCaught(float3 ecsPosition, Vector3 unityPosition, ObjectID itemId)
        {
            if (!IsFish(itemId))
            {
                BreakCombo();
                return;
            }

            if (!Options.Instance.EnableCombo) return;

            consecutiveFishesCounter++;
            int combo = consecutiveFishesCounter;

            if (combo >= 3)
            {
                Vector3 pos = new Vector3(unityPosition.x - 0.4f, unityPosition.y + 3.2f, unityPosition.z);
                string localizedCombo = FormatHelper.Localize("Combo").Replace("{0}", combo.ToString());
                TextManager.FontFace fontFace = FormatHelper.GetFontFaceForLanguage();

                Manager.text.SpawnCoolText(
                    localizedCombo,
                    pos,
                    modMainBlueColor,
                    fontFace,
                    gravity: 0f,
                    initialVelocity: 0f,
                    lifetime: 1.5f,
                    fadeInTime: 0.08f,
                    fadeOutTime: 0.5f,
                    bounceIntensity: 1.2f,
                    blinkFrequency: 20f,
                    blinkSmoothness: 0.3f,
                    minBlinkTransparency: 0.2f,
                    minVelocity: -100f,
                    maxVelocity: 100f
                );

                Manager.effects.PlayPuff(PuffID.ShinyPuff, pos, 4, false, 0);

                if (Time.unscaledTime - lastComboSoundTime >= 2f)
                {
                    AudioManager.Sfx(SfxTableID.inventorySFXSlotLock, pos);
                    lastComboSoundTime = Time.unscaledTime;
                }
            }

            if (combo % 5 == 0)
            {
                int coins = Random.Range(1, 50);
                Vector3 pos = new Vector3(unityPosition.x + 0.4f, unityPosition.y + 4.5f, unityPosition.z);
                string localizedMaxCombo = FormatHelper.Localize("MaxCombo").Replace("{0}", coins.ToString());
                TextManager.FontFace fontFace = FormatHelper.GetFontFaceForLanguage();

                Manager.text.SpawnCoolText(
                    localizedMaxCombo,
                    pos,
                    maxComboColor,
                    fontFace,
                    gravity: 0f,
                    initialVelocity: 0f,
                    lifetime: 2.5f,
                    fadeInTime: 0.1f,
                    fadeOutTime: 0.8f,
                    bounceIntensity: 1.5f,
                    blinkFrequency: 30f,
                    blinkSmoothness: 0.25f,
                    minBlinkTransparency: 0.3f,
                    minVelocity: -100f,
                    maxVelocity: 100f
                );

                SpawnFireworks(unityPosition, 12, 4f);
                PlayFireworkRush(unityPosition);

                DropRequestHelper.RequestDrop((int)ObjectID.AncientCoin, coins, ecsPosition);

                totalComboEventsCounter++;
                UIBridge.RaiseComboEventsUpdated(totalComboEventsCounter);
            }
        }
    }
}