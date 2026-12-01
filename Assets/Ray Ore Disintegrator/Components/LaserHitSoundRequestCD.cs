using Unity.Entities;
using Unity.Mathematics;

namespace RayOreDisintegrator.Components
{
    public struct LaserHitSoundRequestCD : IComponentData
    {
        public float3 BoulderPosition;
        public Entity TargetBoulder;
    }
}