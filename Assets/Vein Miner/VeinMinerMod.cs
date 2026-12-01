using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;
using PugMod;
using VeinMiner.Components;

namespace VeinMiner
{
    public class VeinMinerMod : IMod
    {
        public const string Name = "VeinMiner";
        public const string Version = "1.0.2r1";

        public void EarlyInit() 
        {
            Manager.enableConsole = true;
            Debug.Log($"{Name} {Version} loaded."); 
        }

        public void Init()
        {
            if (ClientServerWorldExtensions.IsServer(World.DefaultGameObjectInjectionWorld))
                API.Server.OnWorldDestroyed += OnWorldDestroyed;
        }

        private void OnWorldDestroyed()
        {
            var world = World.DefaultGameObjectInjectionWorld;
            if (world == null || !world.IsCreated) return;

            var entityManager = world.EntityManager;
            var playerQuery = entityManager.CreateEntityQuery(
                ComponentType.ReadWrite<ConditionsBuffer>(),
                ComponentType.ReadOnly<PlayerGhost>()
            );

            var players = playerQuery.ToEntityArray(Allocator.Temp);
            foreach (var player in players)
            {
                var conditions = entityManager.GetBuffer<ConditionsBuffer>(player);
                for (int i = conditions.Length - 1; i >= 0; i--)
                {
                    if (conditions[i].condition.conditionData.conditionID == ConditionID.VisibleOreDistanceIncrease)
                    {
                        conditions.RemoveAtSwapBack(i);
                        break;
                    }
                }

                if (entityManager.HasComponent<VeinHighlightAppliedCD>(player))
                    entityManager.RemoveComponent<VeinHighlightAppliedCD>(player);
            }
            players.Dispose();
        }

        public void ModObjectLoaded(Object obj) { }
        public void Update() { }

        public void Shutdown() => API.Server.OnWorldDestroyed -= OnWorldDestroyed;
    }
}