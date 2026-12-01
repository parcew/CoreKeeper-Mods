using Unity.Collections;
using Unity.Entities;
using LoadoutPlus.Components;

namespace LoadoutPlus.Systems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class LoadoutSlotsMigrationSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);

            Entities
                .WithAll<PlayerGhost>()
                .WithNone<LoadoutPetSlotsCD>()
                .ForEach((Entity entity, ref DynamicBuffer<InventoryBuffer> invBuffers,
                          ref DynamicBuffer<ContainedObjectsBuffer> contained,
                          ref DynamicBuffer<EquipmentPresetsBuffer> presets,
                          ref PetOwnerCD petOwner) =>
                {
                    if (presets.Length < 3) return;

                    int preset1Pet = petOwner.SlotIndex;

                    int p2Bag = contained.Length; contained.Add(default);
                    int p2Lantern = contained.Length; contained.Add(default);
                    int p2Pet = contained.Length; contained.Add(default);
                    int p3Bag = contained.Length; contained.Add(default);
                    int p3Lantern = contained.Length; contained.Add(default);
                    int p3Pet = contained.Length; contained.Add(default);

                    invBuffers.Add(new InventoryBuffer
                    {
                        sizeX = 1,
                        sizeY = 0,
                        maxSize = 3,
                        extraInventorySizeSlot = -1,
                        startIndex = p2Bag
                    });
                    invBuffers.Add(new InventoryBuffer
                    {
                        sizeX = 1,
                        sizeY = 0,
                        maxSize = 3,
                        extraInventorySizeSlot = -1,
                        startIndex = p3Bag
                    });

                    var equip1 = presets[1].equipment;
                    equip1.bagIndex = p2Bag;
                    equip1.lanternIndex = p2Lantern;
                    presets[1] = new EquipmentPresetsBuffer { equipment = equip1 };

                    var equip2 = presets[2].equipment;
                    equip2.bagIndex = p3Bag;
                    equip2.lanternIndex = p3Lantern;
                    presets[2] = new EquipmentPresetsBuffer { equipment = equip2 };

                    ecb.AddComponent(entity, new LoadoutPetSlotsCD
                    {
                        Preset1Pet = preset1Pet,
                        Preset2Pet = p2Pet,
                        Preset3Pet = p3Pet
                    });
                }).Run();

            ecb.Playback(EntityManager);
            ecb.Dispose();
        }
    }
}