using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using PlayerState;

namespace MountedActions.Systems
{
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup), OrderFirst = true)]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation | WorldSystemFilterFlags.ClientSimulation, WorldSystemFilterFlags.Default)]
    public partial class MountRiderFactionShieldSystem : SystemBase
    {
        private const ulong PlayerFactionMask = 1UL << (int)FactionID.Player;

        private EntityQuery _mountQuery;
        private NativeHashSet<Entity> _shieldedMounts;

        protected override void OnCreate()
        {
            _mountQuery = GetEntityQuery(
                ComponentType.ReadOnly<MountCD>(),
                ComponentType.ReadOnly<ControlledByOtherEntityCD>(),
                ComponentType.ReadWrite<FactionCD>()
            );

            _shieldedMounts = new NativeHashSet<Entity>(16, Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            if (_shieldedMounts.IsCreated) _shieldedMounts.Dispose();
        }

        protected override void OnUpdate()
        {
            PruneDestroyedMounts();

            if (_mountQuery.IsEmptyIgnoreFilter) return;

            var entities = _mountQuery.ToEntityArray(Allocator.Temp);
            var controls = _mountQuery.ToComponentDataArray<ControlledByOtherEntityCD>(Allocator.Temp);

            for (int i = 0; i < entities.Length; i++)
            {
                var mount = entities[i];
                var faction = EntityManager.GetComponentData<FactionCD>(mount);
                var hasPlayerBit = (faction.befriendedBitMask & PlayerFactionMask) != 0UL;

                if (IsRiderMounted(controls[i].controlledByEntity))
                {
                    if (hasPlayerBit) continue;

                    faction.SetBefriendedFaction(FactionID.Player, true);
                    EntityManager.SetComponentData(mount, faction);
                    _shieldedMounts.Add(mount);
                    continue;
                }

                if (!_shieldedMounts.Remove(mount)) continue;
                if (!hasPlayerBit) continue;

                faction.SetBefriendedFaction(FactionID.Player, false);
                EntityManager.SetComponentData(mount, faction);
            }

            entities.Dispose();
            controls.Dispose();
        }

        private bool IsRiderMounted(Entity rider)
        {
            if (rider == Entity.Null) return false;
            if (!EntityManager.Exists(rider)) return false;
            if (!EntityManager.HasComponent<PlayerStateCD>(rider)) return false;

            var state = EntityManager.GetComponentData<PlayerStateCD>(rider);
            return state.HasAnyState(PlayerStateEnum.MountRiding);
        }

        private void PruneDestroyedMounts()
        {
            if (_shieldedMounts.IsEmpty) return;

            var tracked = _shieldedMounts.ToNativeArray(Allocator.Temp);

            for (int i = 0; i < tracked.Length; i++)
            {
                if (!EntityManager.Exists(tracked[i])) _shieldedMounts.Remove(tracked[i]);
            }

            tracked.Dispose();
        }
    }
}