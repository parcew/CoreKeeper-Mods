using Unity.Entities;
using UnityEngine;

namespace MasterFilter.Authoring
{
    public static class MultiFilterAuthoringInitializer
    {
        public static void Initialize(Entity entity, GameObject authoringData, EntityManager em)
        {
            if (authoringData == null) return;
            if (!authoringData.TryGetComponent<ItemCollector>(out _) && !authoringData.TryGetComponent<RobotArm>(out _)) return;

            if (!em.HasBuffer<DescriptionBuffer>(entity))
            {
                em.AddBuffer<DescriptionBuffer>(entity);
            }
        }
    }
}