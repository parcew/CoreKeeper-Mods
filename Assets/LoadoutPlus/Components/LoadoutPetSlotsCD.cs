using Unity.Entities;
using Unity.NetCode;

namespace LoadoutPlus.Components
{
    [GhostComponent(PrefabType = GhostPrefabType.All)]
    public struct LoadoutPetSlotsCD : IComponentData
    {
        public int Preset1Pet;
        public int Preset2Pet;
        public int Preset3Pet;
    }
}