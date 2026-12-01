using Unity.Entities;
using Unity.NetCode;

namespace RayOreDisintegrator.Components
{
    [GhostComponent]
    public struct LaserContributor : IBufferElementData
    {
        [GhostField]
        public Entity Player;
    }
}