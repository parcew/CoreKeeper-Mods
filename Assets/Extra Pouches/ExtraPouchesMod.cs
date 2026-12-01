using UnityEngine;
using PugMod;
using ExtraPouches.Modifiers;
using ExtraPouches.UI;

namespace ExtraPouches
{
    public class ExtraPouchesMod : IMod
    {
        public const string Name = "Extra Pouches";
        public const string Version = "1.0.2";

        public void EarlyInit()
        {
            PouchPrefabModifier.ApplyAll();
            Debug.Log($"{Name} {Version} loaded.");
        }

        public void Init()
        {
            PouchUIManager.RegisterAll();

            PouchPrefabModifier.InjectCraftableObject(ObjectID.PouchWorkbench, new CraftingAuthoring.CraftableObject
            {
                objectID = API.Authoring.GetObjectID("LargeFoodPouch"),
                amount = 1
            });
            PouchPrefabModifier.InjectCraftableObject(ObjectID.PouchWorkbench, new CraftingAuthoring.CraftableObject
            {
                objectID = API.Authoring.GetObjectID("LargeCircuitryPouch"),
                amount = 1
            });
            PouchPrefabModifier.InjectCraftableObject(ObjectID.PouchWorkbench, new CraftingAuthoring.CraftableObject
            {
                objectID = API.Authoring.GetObjectID("LargeExplosivePouch"),
                amount = 1
            });
            PouchPrefabModifier.InjectCraftableObject(ObjectID.PouchWorkbench, new CraftingAuthoring.CraftableObject
            {
                objectID = API.Authoring.GetObjectID("LargeArtPouch"),
                amount = 1
            });
        }

        public void ModObjectLoaded(Object obj)
        {
            if (obj is Texture2D tex) PouchUIManager.OnTextureLoaded(tex);
        }

        public void Update() => PouchUIManager.ProcessPending();

        public void Shutdown() => PouchPrefabModifier.RevertAll();
    }
}