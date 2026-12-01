using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using LoadoutPlus.Components;

namespace LoadoutPlus.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    [UpdateAfter(typeof(SpawnGraveForDeadPlayerSystem))]
    [UpdateBefore(typeof(InitMoveInventorySystem))]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial class LoadoutGraveSlotFilterSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            var equipmentPresetsLookup = GetBufferLookup<EquipmentPresetsBuffer>(true);
            var loadoutPetSlotsLookup = GetComponentLookup<LoadoutPetSlotsCD>(true);

            Entities
                .WithAll<InitialMoveInventoryFromCD>()
                .WithAll<ClaimedByPlayerGuidCD>()
                .ForEach((ref InitialMoveInventoryFromCD moveData) =>
                {
                    if (moveData.entityFrom == Entity.Null) return;

                    if (!equipmentPresetsLookup.HasBuffer(moveData.entityFrom) ||
                        !loadoutPetSlotsLookup.HasComponent(moveData.entityFrom)) return;

                    var presets = equipmentPresetsLookup[moveData.entityFrom];
                    if (presets.Length < 3) return;

                    var petSlots = loadoutPetSlotsLookup[moveData.entityFrom];

                    int protectedStart = int.MaxValue;

                    protectedStart = math.min(protectedStart, presets[1].equipment.bagIndex);
                    protectedStart = math.min(protectedStart, presets[1].equipment.lanternIndex);
                    protectedStart = math.min(protectedStart, petSlots.Preset2Pet);

                    protectedStart = math.min(protectedStart, presets[2].equipment.bagIndex);
                    protectedStart = math.min(protectedStart, presets[2].equipment.lanternIndex);
                    protectedStart = math.min(protectedStart, petSlots.Preset3Pet);

                    int moveEnd = moveData.startSlotToMove + moveData.amountToMove;
                    if (protectedStart < moveEnd && protectedStart >= moveData.startSlotToMove)
                    {
                        moveData.amountToMove = math.max(0, protectedStart - moveData.startSlotToMove);
                    }
                })
                .Schedule();
        }
    }
}