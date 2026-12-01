using Pug.Conversion;
using PugMod;

namespace MagicWorkbench.Authoring
{
    public class LootAuthoring : SingleAuthoringComponentConverter<DropLootAuthoring>
    {
        private static readonly LootTableID[] TargetLootTableIDs = new LootTableID[]
        {
            LootTableID.SlimeBlobs,
            LootTableID.RedSlimeBlob,
            LootTableID.MushroomEnemy,
            LootTableID.ShroomanBrute
        };

        protected override void Convert(DropLootAuthoring authoring)
        { 
            if (!authoring.hasLootTable) return;
            if (!System.Array.Exists(TargetLootTableIDs, id => id == authoring.lootTableID)) return;
            if (authoring.GetComponent<EnemyAuthoring>() == null) return;

            EnsureHasBuffer<DropsLootBuffer>();
            AddToBuffer<DropsLootBuffer>(new DropsLootBuffer
            {
                lootDropID = API.Authoring.GetObjectID("MagicWorkbench"),
                amount = 1,
                multiplayerAmountAdditionScaling = 0f,
                skipIfScanned = default,
                requiredContentBundle = default
            });

            AddComponentData<ChanceToDropLootCD>(new ChanceToDropLootCD { chance = 0.1f });
        }
    }
}