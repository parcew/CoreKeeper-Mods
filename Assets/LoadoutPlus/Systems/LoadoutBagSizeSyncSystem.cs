using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using Inventory;
using LoadoutPlus.Components;

namespace LoadoutPlus.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(PredictedSimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation)]
    public partial class LoadoutBagSizeSyncSystem : PugSimulationSystemBase
    {
        private EntityQuery _changeBufferQuery;
        private NativeHashSet<Entity> _processed;
        private bool _isServer;

        protected override void OnCreate()
        {
            _changeBufferQuery = GetEntityQuery(ComponentType.ReadWrite<InventoryChangeBuffer>());
            _processed = new NativeHashSet<Entity>(64, Allocator.Persistent);
            _isServer = World.IsServer();
            RequireForUpdate<ActiveEquipmentPresetCD>();
            RequireForUpdate<EquipmentCD>();
            RequireForUpdate<LoadoutPetSlotsCD>();
            RequireForUpdate<PetOwnerCD>();
        }

        protected override void OnDestroy()
        {
            _processed.Dispose();
            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            var processed = _processed;
            var isServer = _isServer;

            DynamicBuffer<InventoryChangeBuffer> changeBuffer = default;
            bool hasChangeBuffer = false;
            if (isServer && !_changeBufferQuery.IsEmptyIgnoreFilter)
            {
                var changeBufferEntity = _changeBufferQuery.GetSingletonEntity();
                changeBuffer = EntityManager.GetBuffer<InventoryChangeBuffer>(changeBufferEntity);
                hasChangeBuffer = true;
            }

            Entities
                .WithAll<PlayerGhost>()
                .ForEach((Entity entity, ref EquipmentCD equipment, ref DynamicBuffer<InventoryBuffer> invBuffers,
                          ref ActiveEquipmentPresetCD activePreset, ref PetOwnerCD petOwner,
                          ref LoadoutPetSlotsCD petSlots) =>
                {
                    if (invBuffers.Length == 0) return;

                    if (!processed.Contains(entity))
                    {
                        processed.Add(entity);
                        return;
                    }

                    bool needsUpdate = false;

                    var mainInv = invBuffers[0];
                    if (mainInv.extraInventorySizeSlot != equipment.bagIndex)
                    {
                        mainInv.extraInventorySizeSlot = equipment.bagIndex;
                        invBuffers[0] = mainInv;
                        needsUpdate = true;
                    }

                    int targetPetSlot = activePreset.Value switch
                    {
                        0 => petSlots.Preset1Pet,
                        1 => petSlots.Preset2Pet,
                        _ => petSlots.Preset3Pet,
                    };
                    if (targetPetSlot >= 0 && petOwner.SlotIndex != targetPetSlot)
                    {
                        petOwner.SlotIndex = targetPetSlot;
                        needsUpdate = true;
                    }

                    if (needsUpdate && isServer && hasChangeBuffer)
                    {
                        changeBuffer.Add(new InventoryChangeBuffer
                        {
                            playerEntity = entity,
                            inventoryChangeData = new InventoryChangeData
                            {
                                inventoryAction = InventoryAction.ClaimInventory,
                                inventory1 = entity
                            }
                        });
                    }
                }).Run();
        }
    }
}