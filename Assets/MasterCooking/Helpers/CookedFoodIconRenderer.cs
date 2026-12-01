using System.Collections.Generic;
using UnityEngine;

namespace MasterCooking.Helpers
{
    public static class CookedFoodIconRenderer
    {
        private static readonly Dictionary<(ObjectID, int), Sprite> _cache = new();

        public static Sprite GetIcon(ObjectID foodID, int variation)
        {
            var key = (foodID, variation);
            if (_cache.TryGetValue(key, out var cached))
                return cached;

            var info = PugDatabase.GetObjectInfo(foodID, variation);
            Sprite baseSprite = info?.icon;

            if (baseSprite == null)
            {
                var infoBase = PugDatabase.GetObjectInfo(foodID, 0);
                baseSprite = infoBase?.icon;
                if (baseSprite == null)
                    return null;
            }

            Texture2D readableTex = ExtractReadableRegion(baseSprite);
            if (readableTex == null)
                return null;

            if (PugDatabase.HasComponent<CookedFoodCD>(foodID, variation))
            {
                ApplyColorReplacement(readableTex, foodID, variation);
            }

            Sprite result = Sprite.Create(
                readableTex,
                new Rect(0, 0, readableTex.width, readableTex.height),
                new Vector2(0.5f, 0.5f),
                baseSprite.pixelsPerUnit);

            _cache[key] = result;
            return result;
        }

        private static Texture2D ExtractReadableRegion(Sprite sprite)
        {
            Texture2D sourceTex = sprite.texture;
            if (sourceTex == null) return null;

            Rect rect = sprite.textureRect;
            int width = Mathf.Max(Mathf.RoundToInt(rect.width), 1);
            int height = Mathf.Max(Mathf.RoundToInt(rect.height), 1);

            RenderTexture rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            rt.filterMode = FilterMode.Point;

            RenderTexture prevActive = RenderTexture.active;

            Graphics.SetRenderTarget(rt);
            GL.Clear(true, true, new Color(0, 0, 0, 0));
            GL.PushMatrix();
            GL.LoadPixelMatrix(0, width, height, 0);

            Rect sourceUvRect = new Rect(
                rect.x / sourceTex.width,
                rect.y / sourceTex.height,
                rect.width / sourceTex.width,
                rect.height / sourceTex.height);

            Graphics.DrawTexture(new Rect(0, 0, width, height), sourceTex, sourceUvRect, 0, 0, 0, 0);

            GL.PopMatrix();

            RenderTexture.active = rt;
            Texture2D readable = new Texture2D(width, height, TextureFormat.RGBA32, false);
            readable.filterMode = FilterMode.Point;
            readable.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            readable.Apply();

            RenderTexture.active = prevActive;
            RenderTexture.ReleaseTemporary(rt);

            return readable;
        }

        private static void ApplyColorReplacement(Texture2D tex, ObjectID foodID, int variation)
        {
            var cookedFood = PugDatabase.GetComponent<CookedFoodCD>(foodID, variation);
            ObjectID primary = CookedFoodCD.GetPrimaryIngredientFromVariation(variation);
            ObjectID secondary = CookedFoodCD.GetSecondaryIngredientFromVariation(variation);

            if (!PugDatabase.TryGetComponent<CookingIngredientCD>(new ObjectDataCD { objectID = primary, amount = 1 }, out var primaryCD) ||
                !PugDatabase.TryGetComponent<CookingIngredientCD>(new ObjectDataCD { objectID = secondary, amount = 1 }, out var secondaryCD))
            {
                return;
            }

            Color[] src = {
                cookedFood.ingredient1BrightestColor, cookedFood.ingredient1BrightColor,
                cookedFood.ingredient1DarkColor, cookedFood.ingredient1DarkestColor,
                cookedFood.ingredient2BrightestColor, cookedFood.ingredient2BrightColor,
                cookedFood.ingredient2DarkColor, cookedFood.ingredient2DarkestColor
            };
            Color[] tgt = {
                primaryCD.brightestColor, primaryCD.brightColor,
                primaryCD.darkColor, primaryCD.darkestColor,
                secondaryCD.brightestColor, secondaryCD.brightColor,
                secondaryCD.darkColor, secondaryCD.darkestColor
            };

            Color[] pixels = tex.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a <= 0f) continue;
                for (int j = 0; j < src.Length; j++)
                {
                    if (ColorMatch(pixels[i], src[j], 0.05f))
                    {
                        var replacement = tgt[j];
                        replacement.a = pixels[i].a;
                        pixels[i] = replacement;
                        break;
                    }
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
        }

        private static bool ColorMatch(Color a, Color b, float tolerance)
        {
            return Mathf.Abs(a.r - b.r) <= tolerance &&
                   Mathf.Abs(a.g - b.g) <= tolerance &&
                   Mathf.Abs(a.b - b.b) <= tolerance &&
                   Mathf.Abs(a.a - b.a) <= tolerance;
        }
    }
}