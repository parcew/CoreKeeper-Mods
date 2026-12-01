using Unity.Entities;
using Unity.Transforms;
using Unity.NetCode;
using PugMod;
using RayOreDisintegrator.Components;

namespace RayOreDisintegrator.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class LaserBoulderDeathSoundSystem : PugSimulationSystemBase
    {
        private EntityQuery boulderDeathQuery;
        private BufferLookup<GhostEffectEventBuffer> ghostBufferLookup;
        private ComponentLookup<GhostEffectEventBufferPointerCD> ghostPointerLookup;

        protected override void OnCreate()
        {
            boulderDeathQuery = GetEntityQuery(
                ComponentType.ReadOnly<EntityDestroyedCD>(),
                ComponentType.ReadOnly<LocalTransform>(),
                ComponentType.ReadOnly<LaserContributor>(),
                ComponentType.Exclude<LaserDeathSoundPlayedCD>()
            );

            RequireForUpdate(boulderDeathQuery);

            ghostBufferLookup = GetBufferLookup<GhostEffectEventBuffer>(false);
            ghostPointerLookup = GetComponentLookup<GhostEffectEventBufferPointerCD>(false);
        }

        protected override void OnUpdate()
        {
            ghostBufferLookup.Update(ref CheckedStateRef);
            ghostPointerLookup.Update(ref CheckedStateRef);

            var currentTick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;

            var ecbSystem = World.GetExistingSystemManaged<EndSimulationEntityCommandBufferSystem>();
            var ecb = ecbSystem.CreateCommandBuffer();

            foreach (var (transform, contributors, entity) in
                     SystemAPI.Query<
                         RefRO<LocalTransform>,
                         DynamicBuffer<LaserContributor>>()
                     .WithAll<EntityDestroyedCD>()
                     .WithNone<LaserDeathSoundPlayedCD>()
                     .WithEntityAccess())
            {
                foreach (var contributor in contributors)
                {
                    Entity player = contributor.Player;

                    if (player == Entity.Null) continue;
                    if (!ghostBufferLookup.HasBuffer(player)) continue;
                    if (!ghostPointerLookup.HasComponent(player)) continue;

                    var ghostBuffer = ghostBufferLookup[player];
                    var pointer = ghostPointerLookup.GetRefRW(player);

                    ghostBuffer.AddToRingBuffer(ref pointer.ValueRW, new GhostEffectEventBuffer
                    {
                        Tick = currentTick,
                        value = new EffectEventCD
                        {
                            effectID = EffectID.SingleAudioSFXFromTable,
                            position1 = transform.ValueRO.Position,
                            value1 = (int)SfxTableID.fallingRockImpact,
                            entity = player
                        }
                    });

                    ghostBuffer.AddToRingBuffer(ref pointer.ValueRW, new GhostEffectEventBuffer
                    {
                        Tick = currentTick,
                        value = new EffectEventCD
                        {
                            effectID = EffectID.BurnSmoke,
                            position1 = transform.ValueRO.Position,
                            entity = player
                        }
                    });
                }

                ecb.RemoveComponent<LaserContributor>(entity);
                ecb.AddComponent<LaserDeathSoundPlayedCD>(entity);
            }
        }
    }
}