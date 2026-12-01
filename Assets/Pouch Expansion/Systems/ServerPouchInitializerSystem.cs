using Unity.Collections;
using Unity.Entities;
using Inventory;
using PouchExpansion.Components;

namespace PouchExpansion.Systems
{
    [UpdateInGroup(typeof(InventorySystemGroup))]
    [UpdateAfter(typeof(InventoryUpdateSystem))]
    [WorldSystemFilter((WorldSystemFilterFlags)512)]
    public partial class ServerPouchInitializerSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);

            Entities
                .WithAll<PlayerGhost, PouchExpansion.PouchExpansionCD>()
                .WithNone<PouchExpansionSlotsData>()
                .ForEach((Entity entity,
                          ref PouchExpansion.PouchExpansionCD legacy,
                          ref EquipmentCD equipment,
                          ref DynamicBuffer<InventoryBuffer> invBuffer,
                          ref DynamicBuffer<ContainedObjectsBuffer> contBuffer) =>
                {
                    var data = new PouchExpansionSlotsData();
                    data.EquipSlotIndices.SetAll(-1);
                    data.ContentInventoryIndices.SetAll(-1);

                    for (int i = 0; i < 4; i++)
                    {
                        int idx = equipment.GetPouchSlotIndex(i);
                        if (idx >= 0 && idx < contBuffer.Length)
                            data.EquipSlotIndices[i] = idx;
                    }

                    bool ok4 = legacy.pouch5ExtraSlot >= 0
                            && legacy.pouch5ExtraSlot < contBuffer.Length
                            && legacy.pouch5InventoryIndex >= 0
                            && legacy.pouch5InventoryIndex < invBuffer.Length;

                    bool ok5 = legacy.pouch6ExtraSlot >= 0
                            && legacy.pouch6ExtraSlot < contBuffer.Length
                            && legacy.pouch6InventoryIndex >= 0
                            && legacy.pouch6InventoryIndex < invBuffer.Length;

                    if (ok4)
                    {
                        var buf = invBuffer[legacy.pouch5InventoryIndex];
                        if (buf.extraSize <= 0)
                        {
                            buf.extraSize = 10;
                            buf.maxSize = 10;
                            invBuffer[legacy.pouch5InventoryIndex] = buf;
                        }

                        data.EquipSlotIndices[4] = legacy.pouch5ExtraSlot;
                        data.ContentInventoryIndices[4] = legacy.pouch5InventoryIndex;
                    }

                    if (ok5)
                    {
                        var buf = invBuffer[legacy.pouch6InventoryIndex];
                        if (buf.extraSize <= 0)
                        {
                            buf.extraSize = 10;
                            buf.maxSize = 10;
                            invBuffer[legacy.pouch6InventoryIndex] = buf;
                        }

                        data.EquipSlotIndices[5] = legacy.pouch6ExtraSlot;
                        data.ContentInventoryIndices[5] = legacy.pouch6InventoryIndex;
                    }

                    for (int i = 4; i < 15; i++)
                    {
                        if (data.EquipSlotIndices[i] >= 0 && data.ContentInventoryIndices[i] >= 0)
                            continue;

                        int equipIndex = contBuffer.Length;
                        contBuffer.Add(default);

                        int contentStart = contBuffer.Length;
                        for (int s = 0; s < 10; s++)
                            contBuffer.Add(default);

                        invBuffer.Add(new InventoryBuffer
                        {
                            sizeX = 10,
                            sizeY = 0,
                            maxSize = 10,
                            extraSize = 10,
                            extraInventorySizeSlot = equipIndex,
                            startIndex = contentStart
                        });

                        data.EquipSlotIndices[i] = equipIndex;
                        data.ContentInventoryIndices[i] = invBuffer.Length - 1;
                    }

                    ecb.AddComponent(entity, data);
                    ecb.RemoveComponent<PouchExpansionCD>(entity);
                })
                .Run();

            Entities
                .WithAll<PlayerGhost>()
                .WithNone<PouchExpansionSlotsData, PouchExpansionCD>()
                .ForEach((Entity entity,
                          ref EquipmentCD equipment,
                          ref DynamicBuffer<InventoryBuffer> invBuffer,
                          ref DynamicBuffer<ContainedObjectsBuffer> contBuffer) =>
                {
                    var data = new PouchExpansionSlotsData();
                    data.EquipSlotIndices.SetAll(-1);
                    data.ContentInventoryIndices.SetAll(-1);

                    for (int i = 0; i < 4; i++)
                    {
                        int idx = equipment.GetPouchSlotIndex(i);
                        if (idx >= 0 && idx < contBuffer.Length)
                            data.EquipSlotIndices[i] = idx;
                    }

                    for (int i = 4; i < 15; i++)
                    {
                        int equipIndex = contBuffer.Length;
                        contBuffer.Add(default);

                        int contentStart = contBuffer.Length;
                        for (int s = 0; s < 10; s++)
                            contBuffer.Add(default);

                        invBuffer.Add(new InventoryBuffer
                        {
                            sizeX = 10,
                            sizeY = 0,
                            maxSize = 10,
                            extraSize = 10,
                            extraInventorySizeSlot = equipIndex,
                            startIndex = contentStart
                        });

                        data.EquipSlotIndices[i] = equipIndex;
                        data.ContentInventoryIndices[i] = invBuffer.Length - 1;
                    }

                    ecb.AddComponent(entity, data);
                })
                .Run();

            ecb.Playback(EntityManager);
            ecb.Dispose();
        }
    }
}