using UnityEngine;
using PugMod;
using ExtraSaddles.Modifiers;

namespace ExtraSaddles
{
    public class ExtraSaddlesMod : IMod
    {
        public const string Name = "Extra Saddles";
        public const string Version = "1.0.1";

        public void EarlyInit()
        {
            SaddlePrefabModifier.ApplyAll();
            Debug.Log($"[{Name}] {Version} loaded.");
        }

        public void Init()
        {
            SaddlePrefabModifier.InjectCraftableObject(
                ObjectID.CattleWorkbench,
                new CraftingAuthoring.CraftableObject
                {
                    objectID = API.Authoring.GetObjectID("ExtraSaddles:BasicSaddle"),
                    amount = 1
                });
            SaddlePrefabModifier.InjectCraftableObject(
                ObjectID.CattleWorkbench,
                new CraftingAuthoring.CraftableObject
                {
                    objectID = API.Authoring.GetObjectID("ExtraSaddles:SwiftSaddle"),
                    amount = 1
                });
            SaddlePrefabModifier.InjectCraftableObject(
                ObjectID.CattleWorkbench,
                new CraftingAuthoring.CraftableObject
                {
                    objectID = API.Authoring.GetObjectID("ExtraSaddles:RapidSaddle"),
                    amount = 1
                });
            SaddlePrefabModifier.InjectCraftableObject(
                ObjectID.CattleWorkbench,
                new CraftingAuthoring.CraftableObject
                {
                    objectID = API.Authoring.GetObjectID("ExtraSaddles:LightweightSaddle"),
                    amount = 1
                });
            SaddlePrefabModifier.InjectCraftableObject(
                ObjectID.CattleWorkbench,
                new CraftingAuthoring.CraftableObject
                {
                    objectID = API.Authoring.GetObjectID("ExtraSaddles:AdvancedSaddle"),
                    amount = 1
                });
            SaddlePrefabModifier.InjectCraftableObject(
                ObjectID.CattleWorkbench,
                new CraftingAuthoring.CraftableObject
                {
                    objectID = API.Authoring.GetObjectID("ExtraSaddles:EliteSaddle"),
                    amount = 1
                });
        }

        public void ModObjectLoaded(Object obj) { }
        public void Update() { }

        public void Shutdown() => SaddlePrefabModifier.RevertAll();
    }
}