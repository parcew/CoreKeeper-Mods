using UnityEngine;
using PugMod;
using SeedExtractorPlus.Modifiers;

namespace SeedExtractorPlus
{
    public class SeedExtractorPlusMod : IMod
    {
        public const string Name = "Seed Extractor Plus";
        public const string Version = "1.1.0";

        public void EarlyInit()
        {
            API.Authoring.OnObjectTypeAdded += ExtractablePrefabModifier.ModifyPrefab;
            Debug.Log($"[{Name}] v{Version} loaded.");
        }

        public void Init() { }
        public void Update() { }
        public void ModObjectLoaded(Object obj) { }

        public void Shutdown()
        {
            API.Authoring.OnObjectTypeAdded -= ExtractablePrefabModifier.ModifyPrefab;
            ExtractablePrefabModifier.Dispose();
        }
    }
}