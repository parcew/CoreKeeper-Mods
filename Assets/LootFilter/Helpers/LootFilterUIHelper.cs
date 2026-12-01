using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using LootFilter.Definitions;

namespace LootFilter.Helpers
{
    public static class LootFilterUIHelper
    {
        public struct ObjectEntry
        {
            public ObjectID ObjectID;
            public int Variation;
        }

        public static List<ObjectEntry> BuildCreativeObjectList()
        {
            var allowedIDs = LootFilterCategories.GetVanillaObjectIDs();
            var entries = new List<ObjectEntry>();

            if (PugDatabase.entityMonobehaviours == null) return entries;

            foreach (var data in PugDatabase.entityMonobehaviours)
            {
                ObjectInfo info = data.ObjectInfo;
                if (!allowedIDs.Contains(info.objectID)) continue;

                bool include = (info.variation == 0) ||
                    (info.objectID == ObjectID.Bucket) ||
                    (info.objectID == ObjectID.LargeAncientDestructible && info.variation <= 5) ||
                    (info.objectID == ObjectID.LargeCityDestructible) ||
                    (info.objectID == ObjectID.LargeMoldDestructible) ||
                    (info.objectID == ObjectID.LargeJellyfishDestructable) ||
                    (info.objectID == ObjectID.LargeDesertDestructible) ||
                    (info.objectID == ObjectID.WoodenDestructible) ||
                    (info.objectID == ObjectID.NatureWoodenDestructible) ||
                    (info.objectID == ObjectID.SeaWoodenDestructible) ||
                    (info.objectID == ObjectID.LavaWoodenDestructible) ||
                    (info.objectID == ObjectID.LargeDesertTempleDestructible) ||
                    (info.objectID == ObjectID.HiveDestructible) ||
                    (info.objectID == ObjectID.NatureDestructible) ||
                    (info.objectID == ObjectID.GreenLargeDesertDestructible) ||
                    (info.objectID == ObjectID.LargeAlienTechDestructible) ||
                    (info.objectID == ObjectID.Stalagmite) ||
                    (info.objectID == ObjectID.AFWoodenDestructible) ||
                    (info.objectID == ObjectID.Larva && info.variation <= 1) ||
                    (info.objectID == ObjectID.BigLarva && info.variation <= 1);

                if (!include) continue;
                if (info.isCustomScenePrefab) continue;

                entries.Add(new ObjectEntry { ObjectID = info.objectID, Variation = info.variation });
            }

            var idToOrder = new Dictionary<ObjectID, int>();
            int order = 0;
            foreach (var cat in LootFilterCategories.GetCategories())
            {
                if (cat != null)
                {
                    foreach (var id in cat.ObjectIds)
                    {
                        if (!idToOrder.ContainsKey(id))
                            idToOrder[id] = order++;
                    }
                }
            }

            entries.Sort((a, b) =>
            {
                int orderA = idToOrder.TryGetValue(a.ObjectID, out int oa) ? oa : int.MaxValue;
                int orderB = idToOrder.TryGetValue(b.ObjectID, out int ob) ? ob : int.MaxValue;
                return orderA.CompareTo(orderB);
            });

            return entries;
        }

        const float BaseIconSize = 34f;
        const byte AlphaThreshold = 8;

        static readonly Dictionary<(ObjectID, int), Sprite> TrimmedIconCache = new Dictionary<(ObjectID, int), Sprite>();

        public static void SetSubCategoryIcon(VisualElement iconElement, Sprite sprite)
        {
            if (sprite == null)
            {
                iconElement.style.backgroundImage = StyleKeyword.None;
                return;
            }

            float containerSize = 36f;
            iconElement.style.width = containerSize;
            iconElement.style.height = containerSize;

            float pixelScale = 2.5f;
            float bgWidth = sprite.rect.width * pixelScale;
            float bgHeight = sprite.rect.height * pixelScale;

            iconElement.style.backgroundImage = new StyleBackground(sprite);
            iconElement.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(bgWidth, bgHeight));
            iconElement.style.backgroundPositionX = new StyleBackgroundPosition(new BackgroundPosition(BackgroundPositionKeyword.Center));
            iconElement.style.backgroundPositionY = new StyleBackgroundPosition(new BackgroundPosition(BackgroundPositionKeyword.Center));
            iconElement.style.backgroundRepeat = new StyleBackgroundRepeat(new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat));
        }

        public static void SetItemIcon(VisualElement iconElement, ObjectID id, int variation = 0)
        {
            iconElement.style.width = BaseIconSize;
            iconElement.style.height = BaseIconSize;
            iconElement.style.marginLeft = -BaseIconSize / 2f;
            iconElement.style.marginTop = -BaseIconSize / 2f;

            ObjectData objectData = new ObjectData { objectID = id, variation = variation, amount = 1 };
            Sprite icon = Manager.ui.itemOverridesTable.GetIconOverride(objectData, false);
            if (icon == null) { var info = PugDatabase.GetObjectInfo(id, variation); icon = info?.icon; }
            if (icon == null) { var infoBase = PugDatabase.GetObjectInfo(id, 0); icon = infoBase?.icon; }

            if (icon == null)
            {
                iconElement.style.backgroundImage = StyleKeyword.None;
                return;
            }

            Sprite displayIcon = GetTrimmedIcon(icon, id, variation);

            float pixelScale = 2f;
            float bgWidth = displayIcon.rect.width * pixelScale;
            float bgHeight = displayIcon.rect.height * pixelScale;

            iconElement.style.backgroundImage = new StyleBackground(displayIcon);
            iconElement.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(bgWidth, bgHeight));
            iconElement.style.backgroundPositionX = new StyleBackgroundPosition(new BackgroundPosition(BackgroundPositionKeyword.Center));
            iconElement.style.backgroundPositionY = new StyleBackgroundPosition(new BackgroundPosition(BackgroundPositionKeyword.Center));
            iconElement.style.backgroundRepeat = new StyleBackgroundRepeat(new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat));
        }

        public static Sprite GetItemSprite(ObjectID id, int variation = 0)
        {
            ObjectData objectData = new ObjectData { objectID = id, variation = variation, amount = 1 };
            Sprite icon = Manager.ui.itemOverridesTable.GetIconOverride(objectData, false);
            if (icon == null) { var info = PugDatabase.GetObjectInfo(id, variation); icon = info?.icon; }
            if (icon == null) { var infoBase = PugDatabase.GetObjectInfo(id, 0); icon = infoBase?.icon; }
            if (icon != null)
                return GetTrimmedIcon(icon, id, variation);
            return null;
        }

        static Sprite GetTrimmedIcon(Sprite source, ObjectID id, int variation)
        {
            var key = (id, variation);
            if (TrimmedIconCache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Sprite result = source.packed ? source : TrimTransparentPadding(source);

            TrimmedIconCache[key] = result;
            return result;
        }

        public static Sprite TrimTransparentPadding(Sprite source)
        {
            Texture2D sourceTex = source.texture;
            Rect spriteRect = source.rect;
            int rectX = Mathf.RoundToInt(spriteRect.x);
            int rectY = Mathf.RoundToInt(spriteRect.y);
            int rectW = Mathf.RoundToInt(spriteRect.width);
            int rectH = Mathf.RoundToInt(spriteRect.height);

            Color32[] pixels;
            int width = rectW;
            int height = rectH;
            bool createdReadable = false;
            Texture2D readable = null;

            if (sourceTex.isReadable)
            {
                Color32[] fullPixels = sourceTex.GetPixels32();
                int texW = sourceTex.width;
                pixels = new Color32[rectW * rectH];
                for (int y = 0; y < rectH; y++)
                {
                    int srcRow = (rectY + y) * texW;
                    int dstRow = y * rectW;
                    for (int x = 0; x < rectW; x++)
                    {
                        pixels[dstRow + x] = fullPixels[srcRow + rectX + x];
                    }
                }
            }
            else
            {
                RenderTexture rt = RenderTexture.GetTemporary(sourceTex.width, sourceTex.height, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(sourceTex, rt);
                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = rt;
                readable = new Texture2D(rectW, rectH, TextureFormat.RGBA32, false);
                readable.ReadPixels(new Rect(rectX, rectY, rectW, rectH), 0, 0);
                readable.Apply();
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
                pixels = readable.GetPixels32();
                createdReadable = true;
            }

            int minX = width, maxX = -1, minY = height, maxY = -1;

            for (int y = 0; y < height; y++)
            {
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    if (pixels[row + x].a > AlphaThreshold)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX < minX || maxY < minY)
            {
                if (createdReadable && readable != null) Object.Destroy(readable);
                return source;
            }

            int margin = Mathf.Max(1, Mathf.RoundToInt(Mathf.Min(width, height) * 0.02f));
            minX = Mathf.Max(0, minX - margin);
            minY = Mathf.Max(0, minY - margin);
            maxX = Mathf.Min(width - 1, maxX + margin);
            maxY = Mathf.Min(height - 1, maxY + margin);

            int trimmedWidth = maxX - minX + 1;
            int trimmedHeight = maxY - minY + 1;

            Color32[] trimmedPixels = new Color32[trimmedWidth * trimmedHeight];
            for (int y = 0; y < trimmedHeight; y++)
            {
                int srcRow = (y + minY) * width;
                int dstRow = y * trimmedWidth;
                for (int x = 0; x < trimmedWidth; x++)
                {
                    trimmedPixels[dstRow + x] = pixels[srcRow + x + minX];
                }
            }

            Texture2D trimmedTex = new Texture2D(trimmedWidth, trimmedHeight, TextureFormat.RGBA32, false);
            trimmedTex.filterMode = FilterMode.Point;
            trimmedTex.wrapMode = TextureWrapMode.Clamp;
            trimmedTex.SetPixels32(trimmedPixels);
            trimmedTex.Apply(false, true);

            if (createdReadable && readable != null) Object.Destroy(readable);

            return Sprite.Create(
                trimmedTex,
                new Rect(0, 0, trimmedWidth, trimmedHeight),
                new Vector2(0.5f, 0.5f),
                source.pixelsPerUnit
            );
        }

        public static void ApplyRarityBorder(VisualElement borderElement, Rarity rarity)
        {
            Color rarityColor = Manager.ui.GetSlotBorderRarityColor(rarity, false, Color.white);
            borderElement.style.borderLeftWidth = 2;
            borderElement.style.borderRightWidth = 2;
            borderElement.style.borderTopWidth = 2;
            borderElement.style.borderBottomWidth = 2;
            borderElement.style.borderLeftColor = new StyleColor(rarityColor);
            borderElement.style.borderRightColor = new StyleColor(rarityColor);
            borderElement.style.borderTopColor = new StyleColor(rarityColor);
            borderElement.style.borderBottomColor = new StyleColor(rarityColor);
        }
    }
}