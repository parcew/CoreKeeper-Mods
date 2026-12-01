using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ExtraPouches.Config;

namespace ExtraPouches.UI
{
    public static class PouchUIManager
    {
        private static readonly List<Action> _pending = new();

        public static void RegisterAll()
        {
            EnqueueColor(ObjectCategoryTag.UncommonOrLowerCookedFood, new Color(0.247f, 0.176f, 0.192f, 1f));
            EnqueueColor(ObjectCategoryTag.RareOrHigherCookedFood, new Color(0.247f, 0.176f, 0.192f, 1f));
            EnqueueColor(PouchConfig.CircuitTag, new Color(0.153f, 0.588f, 0.596f, 1f));
            EnqueueColor(ObjectCategoryTag.Bomb, new Color(0.251f, 0.251f, 0.251f, 1f));
            EnqueueColor(PouchConfig.ArtTag, new Color(0.62f, 0.53f, 0.70f, 1f));
        }

        private static void EnqueueColor(ObjectCategoryTag tag, Color color)
        {
            _pending.Add(() =>
            {
                if (!Manager.ui.objectCategoryTagColors.Any(x => x.categoryTag == tag))
                    Manager.ui.objectCategoryTagColors.Add(new UIManager.ObjectCategoryTagColor { categoryTag = tag, backgroundColor = color });
            });
        }

        public static void OnTextureLoaded(Texture2D texture)
        {
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 16f);
            switch (texture.name)
            {
                case "FoodPouchSlotIcon":
                    EnqueueSprite(ObjectCategoryTag.UncommonOrLowerCookedFood, sprite);
                    EnqueueSprite(ObjectCategoryTag.RareOrHigherCookedFood, sprite);
                    break;
                case "CircuitryPouchSlotIcon":
                    EnqueueSprite(PouchConfig.CircuitTag, sprite);
                    break;
                case "ExplosivePouchSlotIcon":
                    EnqueueSprite(ObjectCategoryTag.Bomb, sprite);
                    break;
                case "ArtPouchSlotIcon":
                    EnqueueSprite(PouchConfig.ArtTag, sprite);
                    break;
            }
        }

        private static void EnqueueSprite(ObjectCategoryTag tag, Sprite sprite)
        {
            _pending.Add(() =>
            {
                if (!Manager.ui.categoryTagSprites.Any(x => x.tag == tag))
                    Manager.ui.categoryTagSprites.Add(new UIManager.CategoryTagSprite { tag = tag, sprite = sprite });
            });
        }

        public static void ProcessPending()
        {
            if (_pending.Count == 0 || Manager.ui == null) return;
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                _pending[i]();
                _pending.RemoveAt(i);
            }
        }
    }
}