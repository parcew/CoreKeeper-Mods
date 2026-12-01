using Unity.Entities;

namespace SmashOreBoulders.Components
{
    public struct ShouldDropBoulderItem : IComponentData
    {
        public Entity Player;
    }
}