using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;
using Pug.Automation;
using Pug.UnityExtensions;
using PugTilemap;

namespace TreasureNet.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class FishingSpotCacheSystem : PugSimulationSystemBase
    {
        private EntityQuery _fishingEntitiesQuery;
        public NativeHashMap<Entity, LootTableID> LootTableMap;

        private const int MaxEntitiesPerFrame = 50;
        private const float UpdateInterval = 2f;

        private int _currentIndex;
        private bool _cycleInProgress;
        private float _timer;

        private ComponentLookup<BigEntityRefCD> _bigEntityLookup;
        private ComponentLookup<LocalTransform> _transformLookup;

        protected override void OnCreate()
        {
            base.OnCreate();
            _fishingEntitiesQuery = GetEntityQuery(
                ComponentType.ReadOnly<FisherCD>(),
                ComponentType.ReadOnly<BigEntityRefCD>()
            );
            LootTableMap = new NativeHashMap<Entity, LootTableID>(128, Allocator.Persistent);

            _bigEntityLookup = GetComponentLookup<BigEntityRefCD>(true);
            _transformLookup = GetComponentLookup<LocalTransform>(true);
        }

        protected override void OnDestroy()
        {
            if (LootTableMap.IsCreated) LootTableMap.Dispose();
            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            if (!SettingsSyncSystem.EnableNormalLoot)
            {
                if (!LootTableMap.IsEmpty)
                {
                    LootTableMap.Clear();
                    _cycleInProgress = false;
                }
                return;
            }

            _timer -= SystemAPI.Time.DeltaTime;
            if (_timer > 0 && !_cycleInProgress) return;

            if (!SystemAPI.HasSingleton<FishingTableCD>() || !SystemAPI.HasSingleton<BiomeSamplesCD>())
            {
                _cycleInProgress = false;
                return;
            }

            _bigEntityLookup.Update(ref CheckedStateRef);
            _transformLookup.Update(ref CheckedStateRef);

            if (!_cycleInProgress)
            {
                _timer = UpdateInterval;
                _currentIndex = 0;
                _cycleInProgress = true;
            }

            using var entities = _fishingEntitiesQuery.ToEntityArray(Allocator.Temp);
            if (entities.Length == 0)
            {
                _cycleInProgress = false;
                return;
            }

            var tileAccessor = CreateTileAccessor(true);
            var biomeSamples = SystemAPI.GetSingleton<BiomeSamplesCD>();
            var biomeLookup = new BiomeLookup(biomeSamples);
            var fishingTable = SystemAPI.GetSingleton<FishingTableCD>();

            int processed = 0;
            int startIdx = math.min(_currentIndex, entities.Length);

            for (int i = startIdx; i < entities.Length && processed < MaxEntitiesPerFrame; i++, processed++)
            {
                Entity smallEntity = entities[i];

                if (!_bigEntityLookup.HasComponent(smallEntity)) continue;
                Entity bigEntity = _bigEntityLookup[smallEntity].Value;

                if (!_transformLookup.HasComponent(bigEntity)) continue;
                var transform = _transformLookup[bigEntity];

                int2 pos = transform.Position.RoundToInt2();
                Tileset tileset = (Tileset)tileAccessor.GetTop(pos).tileset;
                Biome biome = biomeLookup.GetBiome(pos);
                fishingTable.GetFishingStats(tileset, biome, out var info, out _);

                LootTableID finalTable = info.lootTableID;

                if (finalTable == LootTableID.Empty)
                {
                    fishingTable.GetFishingStats(tileset, Biome.None, out var tileInfo, out _);
                    finalTable = tileInfo.lootTableID;

                    if (finalTable == LootTableID.Empty)
                    {
                        finalTable = tileInfo.fishLootTableID;
                        if (finalTable != LootTableID.Empty)
                            finalTable = (LootTableID)((int)finalTable | 0x80000000);
                    }
                }

                if (finalTable != LootTableID.Empty)
                    LootTableMap[bigEntity] = finalTable;
            }

            _currentIndex = startIdx + processed;

            if (_currentIndex >= entities.Length)
            {
                _cycleInProgress = false;
                if (LootTableMap.Count > entities.Length + 100)
                    LootTableMap.Clear();
            }
        }
    }
}