using UnityEngine;
using PugMod;
using CraftingDiscount.Utilities;

namespace CraftingDiscount
{
    public class CraftingDiscountMod : IMod
    {
        public const string Name = "Crafting Discount";
        public const string Version = "1.0.2";
        public const float DiscountAmount = 0.5f;

        public void EarlyInit() 
        {
            RecipeDiscounter.ApplyAllDiscounts();
            Debug.Log($"[{Name}] v{Version} loaded!"); 
        }

        public void Init() { }
        public void Update() { }
        public void ModObjectLoaded(Object obj) { }

        public void Shutdown() => RecipeDiscounter.Cleanup();
    }
}