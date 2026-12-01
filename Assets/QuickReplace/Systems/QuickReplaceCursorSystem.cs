using Unity.Entities;
using Unity.Mathematics;
using PlayerEquipment;
using PugTilemap;
using QuickReplace.Definitions;

namespace QuickReplace.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(EquipmentUpdateSystemGroup))]
    [UpdateAfter(typeof(EquipmentUpdateSystem))]
    public partial class QuickReplaceCursorSystem : PugSimulationSystemBase
    {
        private static readonly TileType[] GroundTileTypes =
        {
            TileType.ground,
            TileType.dugUpGround,
            TileType.wateredGround,
            TileType.groundSlime,
            TileType.chrysalis
        };

        private static readonly int2[] CoreProtectedTiles =
        {
            new int2(-1, -1), new int2(0, -1), new int2(1, -1),
            new int2(-1,  0), new int2(0,  0), new int2(1,  0),
            new int2(-1,  1), new int2(0,  1), new int2(1,  1)
        };

        private BufferLookup<ContainedObjectsBuffer> _inventoryLookup;

        protected override void OnCreate()
        {
            base.OnCreate();
            NeedDatabase();
            _inventoryLookup = GetBufferLookup<ContainedObjectsBuffer>(true);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            if (!database.IsCreated) return;
            if (QuickReplaceMod.Mode == 0) return;

            var tileAccessor = CreateTileAccessor(true);
            _inventoryLookup.Update(ref CheckedStateRef);

            foreach (var (placementRef, slotRef, equippedRef, entity)
                     in SystemAPI.Query<RefRW<PlacementCD>, RefRO<EquipmentSlotCD>, RefRO<EquippedObjectCD>>()
                         .WithAll<PlayerGhost>()
                         .WithEntityAccess())
            {
                var slotType = slotRef.ValueRO.slotType;

                if (slotType == EquipmentSlotType.PlaceObjectSlot)
                {
                    if (QuickReplaceMod.Mode != 1) continue;

                    ObjectDataCD wallObjectData = equippedRef.ValueRO.containedObject.objectData;
                    if (wallObjectData.amount <= 0) continue;

                    ref var wallInfo = ref PugDatabase.GetEntityObjectInfo(
                        wallObjectData.objectID, database, wallObjectData.variation);
                    if (!wallInfo.tileType.IsWallOrThinWall()) continue;

                    int3 wallPos3 = placementRef.ValueRW.bestPositionToPlaceAt;
                    int2 wallTilePos = new int2(wallPos3.x, wallPos3.z);
                    TileCD oldWallTile = tileAccessor.GetTop(wallTilePos);

                    if (IsProtectedTile(oldWallTile, wallTilePos)) continue;
                    if (oldWallTile.tileType != wallInfo.tileType) continue;
                    if (oldWallTile.tileset == wallInfo.tileset) continue;

                    placementRef.ValueRW.canPlaceObject = true;
                    continue;
                }

                if (slotType != EquipmentSlotType.ShovelSlot) continue;

                if (!_inventoryLookup.TryGetBuffer(entity, out var inventory)) continue;

                ref PlacementCD placement = ref placementRef.ValueRW;

                int3 pos3 = placement.bestPositionToPlaceAt;
                int2 tilePos = new int2(pos3.x, pos3.z);

                ref var shovelInfo = ref PugDatabase.GetEntityObjectInfo(
                    equippedRef.ValueRO.containedObject.objectData.objectID,
                    database,
                    equippedRef.ValueRO.containedObject.objectData.variation);
                int2 areaSize = shovelInfo.prefabTileSize;

                bool canPerformAction = false;

                if (QuickReplaceMod.Mode == 1)
                {
                    for (int x = 0; x < areaSize.x && !canPerformAction; x++)
                    {
                        for (int y = 0; y < areaSize.y && !canPerformAction; y++)
                        {
                            int2 currentPos = tilePos + new int2(x, y);
                            TileCD oldTile = tileAccessor.GetTop(currentPos);

                            if (IsProtectedTile(oldTile, currentPos)) continue;

                            TileCategory oldCategory = GetCategory(oldTile.tileType);
                            if (oldCategory == TileCategory.None) continue;

                            if (!TryFindInventoryItem(inventory, oldCategory, out _, out TileType newType, out int newTileset))
                                continue;

                            canPerformAction = !(newType == oldTile.tileType && newTileset == oldTile.tileset);
                        }
                    }
                }
                else
                {
                    TileCategory targetCategory = DetermineAddTargetCategory(inventory, tileAccessor, tilePos, areaSize);

                    if (targetCategory != TileCategory.None)
                    {
                        for (int x = 0; x < areaSize.x && !canPerformAction; x++)
                        {
                            for (int y = 0; y < areaSize.y && !canPerformAction; y++)
                            {
                                int2 currentPos = tilePos + new int2(x, y);
                                canPerformAction = MatchesCategory(tileAccessor, currentPos, targetCategory);
                            }
                        }
                    }
                }

                placement.canPlaceObject = canPerformAction;
            }
        }

        private TileCategory DetermineAddTargetCategory(
            DynamicBuffer<ContainedObjectsBuffer> inventory,
            TileAccessor tileAccessor,
            int2 origin,
            int2 areaSize)
        {
            bool anyEmpty = false, anyGroundOnly = false, anyLitFloor = false, anyFloor = false;

            for (int x = 0; x < areaSize.x; x++)
            {
                for (int y = 0; y < areaSize.y; y++)
                {
                    switch (GetTileState(tileAccessor, origin + new int2(x, y)))
                    {
                        case TileState.Empty: anyEmpty = true; break;
                        case TileState.GroundOnly: anyGroundOnly = true; break;
                        case TileState.LitFloor: anyLitFloor = true; break;
                        case TileState.Floor: anyFloor = true; break;
                    }
                }
            }

            if (anyEmpty && HasItemFor(inventory, TileCategory.Ground))
                return TileCategory.Ground;

            if (anyGroundOnly)
            {
                if (HasItemFor(inventory, TileCategory.LitFloor)) return TileCategory.LitFloor;
                if (HasItemFor(inventory, TileCategory.Floor)) return TileCategory.Floor;
            }

            if (anyLitFloor && HasItemFor(inventory, TileCategory.Floor))
                return TileCategory.Floor;

            if (anyFloor && HasItemFor(inventory, TileCategory.Carpet))
                return TileCategory.Carpet;

            return TileCategory.None;
        }

        private static bool MatchesCategory(TileAccessor tileAccessor, int2 pos, TileCategory targetCategory)
        {
            var state = GetTileState(tileAccessor, pos);
            return targetCategory switch
            {
                TileCategory.Ground => state == TileState.Empty,
                TileCategory.LitFloor => state == TileState.GroundOnly,
                TileCategory.Floor => state == TileState.GroundOnly || state == TileState.LitFloor,
                TileCategory.Carpet => state == TileState.Floor,
                _ => false
            };
        }

        private static TileState GetTileState(TileAccessor tileAccessor, int2 pos)
        {
            if (!HasAnyGroundLayer(tileAccessor, pos)) return TileState.Empty;
            if (tileAccessor.HasType(pos, TileType.rug)) return TileState.Carpet;
            if (tileAccessor.HasType(pos, TileType.floor)) return TileState.Floor;
            if (tileAccessor.HasType(pos, TileType.litFloor)) return TileState.LitFloor;
            return TileState.GroundOnly;
        }

        private bool HasItemFor(DynamicBuffer<ContainedObjectsBuffer> inventory, TileCategory category)
            => TryFindInventoryItem(inventory, category, out _, out _, out _);

        private static bool HasAnyGroundLayer(TileAccessor tileAccessor, int2 pos)
        {
            foreach (var groundType in GroundTileTypes)
            {
                if (tileAccessor.HasType(pos, groundType)) return true;
            }

            return false;
        }

        private bool TryFindInventoryItem(
            DynamicBuffer<ContainedObjectsBuffer> inventory,
            TileCategory category,
            out int slotIndex,
            out TileType tileType,
            out int tileset)
        {
            for (int i = 0; i < inventory.Length; i++)
            {
                var item = inventory[i];
                if (item.objectID == ObjectID.None || item.amount <= 0) continue;
                if (BlockedPlacements.IsBlocked(item.objectID)) continue;

                ref var entityObjectInfo = ref PugDatabase.GetEntityObjectInfo(item.objectID, database, item.variation);
                TileCategory itemCategory = GetCategory(entityObjectInfo.tileType);

                if (category == TileCategory.Ground && itemCategory == TileCategory.None && entityObjectInfo.tileType == TileType.wall)
                {
                    var groundInfo = PugDatabase.TryGetTileItemInfo(TileType.ground, entityObjectInfo.tileset);
                    if (groundInfo == null) continue;

                    slotIndex = i;
                    tileType = TileType.ground;
                    tileset = entityObjectInfo.tileset;
                    return true;
                }

                if (itemCategory != category) continue;

                slotIndex = i;
                tileType = entityObjectInfo.tileType;
                tileset = entityObjectInfo.tileset;
                return true;
            }

            slotIndex = -1;
            tileType = TileType.none;
            tileset = 0;
            return false;
        }

        private static bool IsCoreProtectedPosition(int2 pos)
        {
            foreach (var corePos in CoreProtectedTiles)
            {
                if (pos.Equals(corePos)) return true;
            }

            return false;
        }

        private static bool IsProtectedTile(TileCD tile, int2 pos)
        {
            return IsCoreProtectedPosition(pos);
        }

        private static bool IsGroundTile(TileType t)
        {
            return t == TileType.ground || t == TileType.dugUpGround || t == TileType.wateredGround ||
                   t == TileType.groundSlime || t == TileType.chrysalis;
        }

        private static TileCategory GetCategory(TileType t)
        {
            if (IsGroundTile(t)) return TileCategory.Ground;
            if (t == TileType.litFloor) return TileCategory.LitFloor;
            if (t == TileType.floor) return TileCategory.Floor;
            if (t == TileType.rug) return TileCategory.Carpet;
            return TileCategory.None;
        }
    }
}