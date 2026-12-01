using Unity.Entities;
using Unity.NetCode;
using PugMod;
using RayOreDisintegrator.Components;

namespace RayOreDisintegrator.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class LaserHitSoundSystem : PugSimulationSystemBase
    {
        private BufferLookup<GhostEffectEventBuffer> ghostBufferLookup;
        private ComponentLookup<GhostEffectEventBufferPointerCD> ghostPointerLookup;
        private ComponentLookup<HealthCD> healthLookup;

        protected override void OnCreate()
        {
            base.OnCreate();

            ghostBufferLookup = GetBufferLookup<GhostEffectEventBuffer>(false);
            ghostPointerLookup = GetComponentLookup<GhostEffectEventBufferPointerCD>(false);
            healthLookup = GetComponentLookup<HealthCD>(true);

            RequireForUpdate(GetEntityQuery(typeof(LaserHitSoundRequestCD)));
        }

        protected override void OnUpdate()
        {
            ghostBufferLookup.Update(ref CheckedStateRef);
            ghostPointerLookup.Update(ref CheckedStateRef);
            healthLookup.Update(ref CheckedStateRef);

            var currentTick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;

            var ecbSystem = World.GetExistingSystemManaged<EndSimulationEntityCommandBufferSystem>();
            var ecb = ecbSystem.CreateCommandBuffer();

            foreach (var (request, entity) in
                     SystemAPI.Query<RefRO<LaserHitSoundRequestCD>>()
                     .WithEntityAccess())
            {
                bool boulderAlive =
                    request.ValueRO.TargetBoulder != Entity.Null &&
                    healthLookup.TryGetComponent(request.ValueRO.TargetBoulder, out HealthCD health) &&
                    health.health > 0;

                if (!boulderAlive)
                {
                    ecb.RemoveComponent<LaserHitSoundRequestCD>(entity);
                    continue;
                }

                if (!ghostBufferLookup.HasBuffer(entity))
                {
                    ecb.RemoveComponent<LaserHitSoundRequestCD>(entity);
                    continue;
                }

                if (!ghostPointerLookup.HasComponent(entity))
                {
                    ecb.RemoveComponent<LaserHitSoundRequestCD>(entity);
                    continue;
                }

                var ghostBuffer = ghostBufferLookup[entity];
                var pointer = ghostPointerLookup.GetRefRW(entity);

                ghostBuffer.AddToRingBuffer(ref pointer.ValueRW, new GhostEffectEventBuffer
                {
                    Tick = currentTick,
                    value = new EffectEventCD
                    {
                        effectID = EffectID.SingleAudioSFXFromTable,
                        position1 = request.ValueRO.BoulderPosition,
                        value1 = (int)SfxTableID.oreBoulderTakeDamage,
                        entity = entity
                    }
                });

                ecb.RemoveComponent<LaserHitSoundRequestCD>(entity);
            }
        }
    }
}