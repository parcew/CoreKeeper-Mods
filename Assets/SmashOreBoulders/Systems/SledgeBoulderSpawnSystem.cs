using Unity.Entities;
using Unity.Collections;
using Unity.Transforms;
using Unity.NetCode;
using PugMod;
using SmashOreBoulders.Components;

namespace SmashOreBoulders.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateBefore(typeof(DropLootSystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class SledgeBoulderSpawnSystem : PugSimulationSystemBase
    {
        private EntityQuery boulderDeathQuery;
        private BufferLookup<GhostEffectEventBuffer> ghostBufferLookup;
        private ComponentLookup<GhostEffectEventBufferPointerCD> ghostPointerLookup;

        protected override void OnCreate()
        {
            boulderDeathQuery = GetEntityQuery(
                ComponentType.ReadOnly<ShouldDropBoulderItem>(),
                ComponentType.ReadOnly<EntityDestroyedCD>(),
                ComponentType.ReadOnly<ObjectDataCD>(),
                ComponentType.ReadOnly<LocalTransform>()
            );
            RequireForUpdate(boulderDeathQuery);
            ghostBufferLookup = GetBufferLookup<GhostEffectEventBuffer>(false);
            ghostPointerLookup = GetComponentLookup<GhostEffectEventBufferPointerCD>(false);
        }

        protected override void OnUpdate()
        {
            ghostBufferLookup.Update(ref CheckedStateRef);
            ghostPointerLookup.Update(ref CheckedStateRef);

            var ecb = new EntityCommandBuffer(Allocator.Temp);
            var currentTick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;

            Entities
                .WithoutBurst()
                .ForEach((Entity entity, in ShouldDropBoulderItem marker, in ObjectDataCD objectData, in LocalTransform localTransform) =>
                {
                    if (marker.Player != Entity.Null
                        && ghostBufferLookup.HasBuffer(marker.Player))
                    {
                        var buffer = ghostBufferLookup[marker.Player];
                        var pointer = ghostPointerLookup.GetRefRW(marker.Player);
                        buffer.AddToRingBuffer(ref pointer.ValueRW, new GhostEffectEventBuffer
                        {
                            Tick = currentTick,
                            value = new EffectEventCD
                            {
                                effectID = EffectID.SingleAudioSFXFromTable,
                                position1 = localTransform.Position,
                                value1 = (int)SfxTableID.fallingRockImpact,
                                entity = marker.Player
                            }
                        });
                    }

                    API.Server.DropObject((int)objectData.objectID, 0, 1, localTransform.Position);
                    ecb.RemoveComponent<ShouldDropBoulderItem>(entity);
                })
                .Run();

            ecb.Playback(EntityManager);
            ecb.Dispose();
        }
    }
}