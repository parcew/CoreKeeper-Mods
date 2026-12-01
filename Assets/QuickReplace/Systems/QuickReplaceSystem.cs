using System.Collections.Generic;

using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

using PlayerEquipment;
using PugTilemap;

using QuickReplace.Definitions;

namespace QuickReplace.Systems
{
    internal enum TileCategory
    {
        None,
        Ground,
        Floor,
        LitFloor,
        Carpet
    }

    internal enum TileState
    {
        Empty,
        GroundOnly,
        LitFloor,
        Floor,
        Carpet
    }

    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(EquipmentUpdateSystemGroup))]
    [UpdateBefore(typeof(EquipmentUpdateSystem))]
    public partial class QuickReplaceSystem : PugSimulationSystemBase
    {
        private const uint ReplaceCooldownTicks = 5;
        private const uint WallReplaceCooldownTicks = 5;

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
        private BufferLookup<SyncedPlayerSharedCooldownTimersCD> _syncedCooldownLookup;
        private BufferLookup<TileUpdateBuffer> _tileUpdateLookup;
        private ComponentLookup<CooldownCD> _cooldownLookup;
        private ComponentLookup<LocalTransform> _transformLookup;
        private uint _tickRate;

        protected override void OnCreate()
        {
            base.OnCreate();
            NeedDatabase();
            NeedTileUpdateBuffer();
            _inventoryLookup = GetBufferLookup<ContainedObjectsBuffer>(false);
            _syncedCooldownLookup = GetBufferLookup<SyncedPlayerSharedCooldownTimersCD>(false);
            _tileUpdateLookup = GetBufferLookup<TileUpdateBuffer>(false);
            _cooldownLookup = GetComponentLookup<CooldownCD>(true);
            _transformLookup = GetComponentLookup<LocalTransform>(true);
            _tickRate = (uint)PlatformConfiguration.Instance.SessionConfiguration.SimulationTickRate;
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            if (!database.IsCreated) return;

            var tileAccessor = CreateTileAccessor(false);
            var ecb = CreateCommandBuffer();
            var currentTick = GetServerTick();

            _inventoryLookup.Update(ref CheckedStateRef);
            _syncedCooldownLookup.Update(ref CheckedStateRef);
            _tileUpdateLookup.Update(ref CheckedStateRef);
            _cooldownLookup.Update(ref CheckedStateRef);
            _transformLookup.Update(ref CheckedStateRef);
            var databaseBankCD = SystemAPI.GetSingleton<PugDatabase.DatabaseBankCD>();

            if (!_tileUpdateLookup.TryGetBuffer(tileUpdateBufferSingletonEntity, out var tileUpdateBuffer)) return;

            foreach (var (placementRef, slotRef, equippedRef, inputRef, attackCooldownRef, ghostEffectBuffer, ghostEffectPointerRef, entity)
                     in SystemAPI.Query<RefRW<PlacementCD>, RefRO<EquipmentSlotCD>, RefRW<EquippedObjectCD>, RefRO<ClientInput>, RefRW<PlayerAttackCooldownCD>, DynamicBuffer<GhostEffectEventBuffer>, RefRW<GhostEffectEventBufferPointerCD>>()
                         .WithAll<PlayerGhost>()
                         .WithEntityAccess())
            {
                int mode = isServer ? QuickReplaceModeMap.GetMode(entity) : QuickReplaceMod.Mode;
                if (mode == 0) continue;

                var slotType = slotRef.ValueRO.slotType;

                if (slotType == EquipmentSlotType.PlaceObjectSlot)
                {
                    if (mode != 1) continue;
                    if (!inputRef.ValueRO.IsButtonStateSet(CommandInputButtonStateNames.SecondInteract_HeldDown)) continue;

                    ref PlacementCD wallPlacement = ref placementRef.ValueRW;
                    if (wallPlacement.tilePlacementTimer.HasStarted && !wallPlacement.tilePlacementTimer.IsTimerElapsed(currentTick))
                        continue;

                    ObjectDataCD wallObjectData = equippedRef.ValueRO.containedObject.objectData;
                    if (wallObjectData.amount <= 0) continue;

                    if (!_inventoryLookup.TryGetBuffer(entity, out var wallInventory)) continue;

                    ref var wallInfo = ref PugDatabase.GetEntityObjectInfo(
                        wallObjectData.objectID, database, wallObjectData.variation);
                    if (!wallInfo.tileType.IsWallOrThinWall()) continue;

                    int3 wallPos3 = wallPlacement.bestPositionToPlaceAt;
                    int2 wallTilePos = new int2(wallPos3.x, wallPos3.z);
                    TileCD oldWallTile = tileAccessor.GetTop(wallTilePos);

                    if (IsProtectedTile(oldWallTile, wallTilePos)) continue;
                    if (oldWallTile.tileType != wallInfo.tileType) continue;
                    if (oldWallTile.tileset == wallInfo.tileset) continue;

                    if (!TryFindWallInventorySlot(wallInventory, wallObjectData.objectID, out int wallSlotIndex))
                        continue;

                    float3 wallDropPos = _transformLookup.HasComponent(entity)
                        ? _transformLookup[entity].Position
                        : new float3(wallTilePos.x, 0f, wallTilePos.y);

                    EntityUtility.RemoveTile(oldWallTile.tileset, oldWallTile.tileType, wallTilePos, tileUpdateBuffer, tileAccessor);
                    DropOldTile(oldWallTile, wallDropPos, entity, ecb);
                    EntityUtility.AddTile(wallInfo.tileset, wallInfo.tileType, wallTilePos, false, tileUpdateBuffer);
                    ConsumeInventorySlot(wallInventory, wallSlotIndex);

                    var updatedEquipped = equippedRef.ValueRO;
                    updatedEquipped.containedObject.objectData.amount--;
                    if (updatedEquipped.containedObject.objectData.amount <= 0)
                        updatedEquipped.containedObject.objectData.objectID = ObjectID.None;
                    equippedRef.ValueRW = updatedEquipped;

                    wallPlacement.tilePlacementTimer.Start(currentTick, WallReplaceCooldownTicks);
                    wallPlacement.canPlaceObject = false;

                    var wallPlaceEffectEvent = new GhostEffectEventBuffer
                    {
                        Tick = currentTick,
                        value = new EffectEventCD
                        {
                            effectID = EffectID.PlaceTile,
                            position1 = wallDropPos,
                            value1 = (int)wallInfo.tileType
                        }
                    };

                    ref GhostEffectEventBufferPointerCD wallPointerRef = ref ghostEffectPointerRef.ValueRW;
                    ghostEffectBuffer.AddToRingBuffer<GhostEffectEventBuffer, GhostEffectEventBufferPointerCD>(ref wallPointerRef, in wallPlaceEffectEvent);
                    continue;
                }

                if (slotType != EquipmentSlotType.ShovelSlot) continue;
                if (!inputRef.ValueRO.IsButtonStateSet(CommandInputButtonStateNames.SecondInteract_HeldDown)) continue;

                Entity playerEntity = entity;
                if (!_syncedCooldownLookup.TryGetBuffer(playerEntity, out var syncedCooldownTimers)) continue;

                float vanillaSuppressSeconds = 0.1f;
                EquipmentSlot.StartCooldownForItem(
                    equippedRef.ValueRO,
                    ref attackCooldownRef.ValueRW,
                    syncedCooldownTimers,
                    currentTick,
                    _tickRate,
                    in databaseBankCD,
                    _cooldownLookup,
                    vanillaSuppressSeconds,
                    false);

                ref PlacementCD placement = ref placementRef.ValueRW;

                if (placement.tilePlacementTimer.HasStarted && !placement.tilePlacementTimer.IsTimerElapsed(currentTick))
                    continue;

                if (!_inventoryLookup.TryGetBuffer(playerEntity, out var inventory)) continue;

                int3 pos3 = placement.bestPositionToPlaceAt;
                int2 tilePos = new int2(pos3.x, pos3.z);

                ref var shovelInfo = ref PugDatabase.GetEntityObjectInfo(
                    equippedRef.ValueRO.containedObject.objectData.objectID,
                    database,
                    equippedRef.ValueRO.containedObject.objectData.variation);
                int2 areaSize = shovelInfo.prefabTileSize;

                TileCategory targetCategory = mode == 2
                    ? DetermineAddTargetCategory(inventory, tileAccessor, tilePos, areaSize)
                    : TileCategory.None;

                for (int x = 0; x < areaSize.x; x++)
                {
                    for (int y = 0; y < areaSize.y; y++)
                    {
                        int2 currentPos = tilePos + new int2(x, y);
                        TileCD oldTile = tileAccessor.GetTop(currentPos);
                        float3 worldPos = new float3(currentPos.x, 0f, currentPos.y);

                        bool acted;
                        TileType placedType;

                        if (mode == 1)
                        {
                            acted = TryReplace(inventory, oldTile, currentPos, worldPos, playerEntity, tileAccessor, tileUpdateBuffer, ecb, out placedType);
                        }
                        else
                        {
                            acted = TryAddCategory(inventory, tileAccessor, tileUpdateBuffer, currentPos, targetCategory, out placedType);
                        }

                        if (acted)
                        {
                            placement.canPlaceObject = false;

                            var placeEffectEvent = new GhostEffectEventBuffer
                            {
                                Tick = currentTick,
                                value = new EffectEventCD
                                {
                                    effectID = EffectID.PlaceObject,
                                    position1 = worldPos,
                                    value1 = (int)placedType
                                }
                            };

                            ref GhostEffectEventBufferPointerCD pointerRef = ref ghostEffectPointerRef.ValueRW;
                            ghostEffectBuffer.AddToRingBuffer<GhostEffectEventBuffer, GhostEffectEventBufferPointerCD>(ref pointerRef, in placeEffectEvent);
                        }
                    }
                }

                placement.tilePlacementTimer.Start(currentTick, ReplaceCooldownTicks);
            }
        }

        private bool TryFindWallInventorySlot(DynamicBuffer<ContainedObjectsBuffer> inventory, ObjectID objectID, out int slotIndex)
        {
            for (int i = 0; i < inventory.Length; i++)
            {
                var item = inventory[i];
                if (item.objectID == objectID && item.amount > 0)
                {
                    slotIndex = i;
                    return true;
                }
            }

            slotIndex = -1;
            return false;
        }

        private bool TryReplace(
            DynamicBuffer<ContainedObjectsBuffer> inventory,
            TileCD oldTile,
            int2 currentPos,
            float3 worldPos,
            Entity playerEntity,
            TileAccessor tileAccessor,
            DynamicBuffer<TileUpdateBuffer> tileUpdateBuffer,
            EntityCommandBuffer ecb,
            out TileType placedType)
        {
            placedType = TileType.none;

            TileCategory oldCategory = GetCategory(oldTile.tileType);
            if (oldCategory == TileCategory.None) return false;

            if (IsProtectedTile(oldTile, currentPos)) return false;

            if (!TryFindInventoryItem(inventory, oldCategory, out int slotIndex, out TileType newType, out int newTileset))
                return false;

            if (newType == oldTile.tileType && newTileset == oldTile.tileset)
                return false;

            EntityUtility.RemoveTile(oldTile.tileset, oldTile.tileType, currentPos, tileUpdateBuffer, tileAccessor);
            DropOldTile(oldTile, worldPos, playerEntity, ecb);
            EntityUtility.AddTile(newTileset, newType, currentPos, false, tileUpdateBuffer);
            ConsumeInventorySlot(inventory, slotIndex);
            placedType = newType;
            return true;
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

        private bool TryAddCategory(
            DynamicBuffer<ContainedObjectsBuffer> inventory,
            TileAccessor tileAccessor,
            DynamicBuffer<TileUpdateBuffer> tileUpdateBuffer,
            int2 currentPos,
            TileCategory targetCategory,
            out TileType placedType)
        {
            placedType = TileType.none;
            if (targetCategory == TileCategory.None) return false;

            var state = GetTileState(tileAccessor, currentPos);
            bool matches = targetCategory switch
            {
                TileCategory.Ground => state == TileState.Empty,
                TileCategory.LitFloor => state == TileState.GroundOnly,
                TileCategory.Floor => state == TileState.GroundOnly || state == TileState.LitFloor,
                TileCategory.Carpet => state == TileState.Floor,
                _ => false
            };
            if (!matches) return false;

            if (!TryFindInventoryItem(inventory, targetCategory, out int slotIndex, out TileType newType, out int newTileset))
                return false;

            EntityUtility.AddTile(newTileset, newType, currentPos, false, tileUpdateBuffer);
            ConsumeInventorySlot(inventory, slotIndex);
            placedType = newType;
            return true;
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

        private static void ConsumeInventorySlot(DynamicBuffer<ContainedObjectsBuffer> inventory, int slotIndex)
        {
            var slot = inventory[slotIndex];
            if (slot.amount > 1)
            {
                slot.objectData.amount--;
                inventory[slotIndex] = slot;
            }
            else
            {
                slot.objectData.objectID = ObjectID.None;
                slot.objectData.amount = 0;
                inventory[slotIndex] = slot;
            }
        }

        private void DropOldTile(TileCD oldTile, float3 worldPos, Entity playerEntity, EntityCommandBuffer ecb)
        {
            ObjectID dropID;

            if (oldTile.tileType == TileType.ground)
            {
                var wallInfo = PugDatabase.TryGetTileItemInfo(TileType.wall, oldTile.tileset);
                if (wallInfo == null) return;
                dropID = wallInfo.objectID;
            }
            else
            {
                dropID = PugDatabase.GetObjectID(oldTile.tileset, oldTile.tileType, database);
            }

            if (dropID == ObjectID.None) return;

            ref var dropInfo = ref PugDatabase.GetEntityObjectInfo(dropID, database, 0);
            if (dropInfo.objectType == ObjectType.NonObtainable) return;

            EntityUtility.CreateAndDropItem(dropID, 0, 1, worldPos, playerEntity, database, ecb);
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