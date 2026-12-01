using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using PlayerState;
using MasterFishing.Components;
using MasterFishing.Helpers;
using MasterFishing.Menu;

namespace MasterFishing.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(AddSkillValueSystem))]
    public partial class BonusXpServerSystem : PugSimulationSystemBase
    {
        private EntityQuery _playerQuery;

        protected override void OnCreate()
        {
            _playerQuery = GetEntityQuery(
                ComponentType.ReadOnly<GhostOwner>(),
                ComponentType.ReadOnly<EquippedObjectCD>(),
                ComponentType.ReadOnly<FishingStateCD>(),
                ComponentType.ReadWrite<SkillBuffer>(),
                ComponentType.ReadWrite<SkillProgressBuffer>(),
                ComponentType.ReadWrite<SkillConditionsBuffer>());

            RequireForUpdate(GetEntityQuery(
                ComponentType.ReadOnly<MasterFishingBonusXpRPC>(),
                ComponentType.ReadOnly<ReceiveRpcCommandRequest>()));

            base.OnCreate();
        }

        protected override void OnUpdate()
        {
            var ecb = CreateCommandBuffer();

            using var players = _playerQuery.ToEntityArray(Allocator.Temp);
            using var owners = _playerQuery.ToComponentDataArray<GhostOwner>(Allocator.Temp);

            foreach (var (req, rpcEntity) in
                SystemAPI.Query<RefRO<ReceiveRpcCommandRequest>>()
                    .WithAll<MasterFishingBonusXpRPC>()
                    .WithEntityAccess())
            {
                ecb.DestroyEntity(rpcEntity);

                if (!SystemAPI.HasComponent<NetworkId>(req.ValueRO.SourceConnection))
                    continue;

                int netId = SystemAPI.GetComponent<NetworkId>(req.ValueRO.SourceConnection).Value;

                Entity playerEntity = Entity.Null;
                for (int i = 0; i < players.Length; i++)
                {
                    if (owners[i].NetworkId == netId)
                    {
                        playerEntity = players[i];
                        break;
                    }
                }

                if (playerEntity == Entity.Null) continue;
                if (Options.Instance != null && !Options.Instance.EnableBonusXP) continue;

                EquippedObjectCD equipped = SystemAPI.GetComponent<EquippedObjectCD>(playerEntity);
                ObjectID rodId = equipped.containedObject.objectData.objectID;
                int bonus = FishingRodXpHelper.GetRodXpBonus(rodId);
                if (bonus <= 0 || bonus > FishingRodXpHelper.MaxBonus)
                    continue;

                FishingStateCD fishState = SystemAPI.GetComponent<FishingStateCD>(playerEntity);
                int currentCounter = fishState.caughtFishCounter;

                if (!EntityManager.HasComponent<MasterFishingServerSessionCD>(playerEntity))
                {
                    EntityManager.AddComponentData(playerEntity, new MasterFishingServerSessionCD
                    {
                        LastProcessedFishCounter = currentCounter - 1
                    });
                }

                MasterFishingServerSessionCD session = EntityManager.GetComponentData<MasterFishingServerSessionCD>(playerEntity);
                if (currentCounter <= session.LastProcessedFishCounter)
                    continue;

                session.LastProcessedFishCounter = currentCounter;
                EntityManager.SetComponentData(playerEntity, session);

                ApplySkillValue(playerEntity, bonus);
            }

            base.OnUpdate();
        }

        private void ApplySkillValue(Entity playerEntity, int amount)
        {
            var skillBuffer = SystemAPI.GetBuffer<SkillBuffer>(playerEntity);
            var progressBuffer = SystemAPI.GetBuffer<SkillProgressBuffer>(playerEntity);

            int skillIndex = (int)SkillID.Fishing;

            ref SkillProgressBuffer progress = ref progressBuffer.ElementAt(skillIndex);
            progress.progressValue += amount;

            int whole = (int)math.floor(progress.progressValue);
            progress.progressValue -= whole;
            if (whole <= 0) return;

            ref SkillBuffer skill = ref skillBuffer.ElementAt(skillIndex);
            int levelFromSkill = SkillExtensions.GetLevelFromSkill(SkillID.Fishing, skill.Value);
            int maxSkillLevel = SkillExtensions.GetMaxSkillLevel(SkillID.Fishing);
            if (levelFromSkill >= maxSkillLevel) return;

            skill.Value += whole;

            var conditionsBuffer = SystemAPI.GetBuffer<SkillConditionsBuffer>(playerEntity);
            ConditionData condition = SkillExtensions.GetConditionDataForSkill(SkillID.Fishing, skill.Value);
            EntityUtility.SetSkillCondition(conditionsBuffer, condition);
        }
    }
}