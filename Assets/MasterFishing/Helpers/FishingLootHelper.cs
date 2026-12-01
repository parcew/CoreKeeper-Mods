using UnityEngine;
using Random = UnityEngine.Random;
using Unity.Mathematics;
using MasterFishing.UI;
using MasterFishing.Menu;

namespace MasterFishing.Helpers
{
    public static class FishingLootHelper
    {
        private static int totalLootEventsCounter = 0;
        private static readonly Color lootEventColor = new Color(0.2f, 1f, 0.6f, 1f);
        private static readonly float extraLootChance = 0.05f;

        public static void ResetLootEvents()
        {
            totalLootEventsCounter = 0;
            UIBridge.RaiseLootEventsUpdated(0);
        }

        private static bool IsDuplicable(ObjectID itemId)
        {
            ObjectInfo info = PugDatabase.GetObjectInfo(itemId, 0);
            if (info == null) return false;

            switch (info.objectType)
            {
                case ObjectType.Helm:
                case ObjectType.BreastArmor:
                case ObjectType.PantsArmor:
                case ObjectType.MeleeWeapon:
                case ObjectType.RangeWeapon:
                case ObjectType.SummoningWeapon:
                case ObjectType.ThrowingWeapon:
                case ObjectType.Sledge:
                case ObjectType.DrillTool:
                case ObjectType.BeamWeapon:
                    return false;
                default:
                    return true;
            }
        }

        public static void ProcessGlobalLoot(float3 ecsPosition, Vector3 unityPosition, ObjectID itemId)
        {
            if (!Options.Instance.EnableExtraLoot) return;

            if (Random.value > extraLootChance) return;

            ObjectID lootId = ObjectID.WaterKelp;
            if (IsDuplicable(itemId) && Random.value < 0.5f)
                lootId = itemId;

            DropRequestHelper.RequestDrop((int)lootId, 1, ecsPosition);

            Vector3 textPos = new Vector3(unityPosition.x + 0.4f, unityPosition.y + 3.8f, unityPosition.z);
            string localizedText = FormatHelper.Localize("ExtraLoot");
            TextManager.FontFace fontFace = FormatHelper.GetFontFaceForLanguage();

            Manager.text.SpawnCoolText(
                localizedText,
                textPos,
                lootEventColor,
                fontFace,
                gravity: 0f,
                initialVelocity: 0f,
                lifetime: 2f,
                fadeInTime: 0.08f,
                fadeOutTime: 0.6f,
                bounceIntensity: 1.5f,
                blinkFrequency: 25f,
                blinkSmoothness: 0.3f,
                minBlinkTransparency: 0.2f,
                minVelocity: -100f,
                maxVelocity: 100f
            );

            Manager.effects.PlayPuff(PuffID.AncientSparks, textPos, 20, false, 0);
            AudioManager.Sfx(SfxTableID.christmasPresent, textPos);

            totalLootEventsCounter++;
            UIBridge.RaiseLootEventsUpdated(totalLootEventsCounter);
        }
    }
}