using UnityEngine;
using Pug.Sprite;

namespace MasterMount.Core
{
    public static class MountVariationApplier
    {
        public static void Apply(Cattle cattle, int targetVariation)
        {
            if (cattle == null) return;

            SpriteSkinFromEntityAndSeason skin = cattle.GetComponent<SpriteSkinFromEntityAndSeason>();
            if (skin == null)
                skin = cattle.GetComponentInChildren<SpriteSkinFromEntityAndSeason>(true);
            if (skin == null) return;

            ObjectDataCD od = cattle.objectData;
            Season season = Manager.prefs.season;

            for (int c = 0; c < skin.reskinConditions.Count; c++)
            {
                SpriteSkinFromEntityAndSeason.ReskinCondition cond = skin.reskinConditions[c];
                bool matchId = cond.objectID == ObjectID.None || cond.objectID == od.objectID;
                bool matchVar = !cond.dependsOnVariation || cond.variation == targetVariation;
                bool matchSeason = cond.season == Season.None || cond.season == season;

                if (!(matchId && matchVar && matchSeason)) continue;
                if (cond.reskin == null || cond.reskin.Count == 0) continue;

                int count = Mathf.Min(skin.spritesToReskin.Count, cond.reskin.Count);
                for (int i = 0; i < count; i++)
                {
                    SpriteObject sprite = skin.spritesToReskin[i];
                    if (sprite == null) continue;

                    var entry = cond.reskin[i];
                    sprite.skinRef = entry.skinRef;
                    sprite.primaryGradientMap = entry.gradientMapRef;
                    if (entry.hasEmissiveColorOverride)
                        sprite.emissiveColor = entry.emissiveColorOverride;
                    sprite.ApplyVisualChange();
                }
                return;
            }
        }
    }
}