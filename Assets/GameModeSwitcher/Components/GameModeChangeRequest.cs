using Unity.Entities;

namespace GameModeSwitcher.Components
{
    public struct GameModeChangeRequest : IComponentData
    {
        public WorldMode NewMode;
    }
}