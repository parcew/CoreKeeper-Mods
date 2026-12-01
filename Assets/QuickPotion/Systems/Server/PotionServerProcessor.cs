using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using Inventory;
using PlayerState;
using QuickPotionMod.Components;

namespace QuickPotionMod.Systems.Server
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class PotionServerProcessor : SystemBase
    {
        private readonly Dictionary<ObjectID, CooldownCD> _cachedCooldowns = new();
        private static readonly Dictionary<ConditionID, Action<ConditionData, Entity, RefRW<HealthCD>, RefRW<ManaCD>, RefRW<HungerCD>,
            PlayerStateCD, DynamicBuffer<SummarizedConditionEffectsBuffer>, DynamicBuffer<SummarizedConditionsBuffer>,
            DynamicBuffer<ConditionsBuffer>, DynamicBuffer<HealthChangeBuffer>, ConditionsTableCD, NetworkTick, uint>> _conditionActions = new();

        protected override void OnCreate()
        {
            RequireForUpdate<DrinkPotionRpc>();
            if (_conditionActions.Count == 0)
                BuildConditionActions();
        }

        protected override void OnUpdate()
        {
            if (!World.IsServer()) return;

            var em = EntityManager;
            var inventoryBuf = SystemAPI.GetBufferLookup<ContainedObjectsBuffer>(true);
            var cmdTargets = SystemAPI.GetComponentLookup<CommandTarget>(true);
            var sharedCooldowns = SystemAPI.GetBufferLookup<SyncedPlayerSharedCooldownTimersCD>(false);
            var positions = SystemAPI.GetComponentLookup<LocalTransform>(true);
            var tick = SystemAPI.GetSingleton<NetworkTime>();
            var tickFreq = (uint)SystemAPI.GetSingleton<ClientServerTickRate>().SimulationTickRate;
            var consumeRequests = SystemAPI.GetSingletonBuffer<InventoryChangeBuffer>();
            var db = SystemAPI.GetSingleton<PugDatabase.DatabaseBankCD>();
            var healths = SystemAPI.GetComponentLookup<HealthCD>();
            var manas = SystemAPI.GetComponentLookup<ManaCD>();
            var hungers = SystemAPI.GetComponentLookup<HungerCD>();
            var states = SystemAPI.GetComponentLookup<PlayerStateCD>(true);
            var effSummaries = SystemAPI.GetBufferLookup<SummarizedConditionEffectsBuffer>();
            var condSummaries = SystemAPI.GetBufferLookup<SummarizedConditionsBuffer>();
            var condBufs = SystemAPI.GetBufferLookup<ConditionsBuffer>();
            var flowerComp = SystemAPI.GetComponentLookup<FlowerCD>(true);
            var fishComp = SystemAPI.GetComponentLookup<FishCD>(true);
            var givesOnConsume = SystemAPI.GetBufferLookup<GivesConditionsWhenConsumedBuffer>(true);
            var hpChanges = SystemAPI.GetBuffer<HealthChangeBuffer>(SystemAPI.GetSingletonEntity<HealthChangeBuffer>());
            var condTable = SystemAPI.GetSingleton<ConditionsTableCD>();
            var rpcQuery = GetEntityQuery(typeof(DrinkPotionRpc), typeof(ReceiveRpcCommandRequest));
            var rpcEntities = rpcQuery.ToEntityArray(Allocator.Temp);
            var rpcData = rpcQuery.ToComponentDataArray<DrinkPotionRpc>(Allocator.Temp);

            for (int i = 0; i < rpcEntities.Length; i++)
            {
                var rpc = rpcData[i];
                var rpcEnt = rpcEntities[i];

                if (!cmdTargets.TryGetComponent(em.GetComponentData<ReceiveRpcCommandRequest>(rpcEnt).SourceConnection, out var target))
                {
                    em.DestroyEntity(rpcEnt);
                    continue;
                }

                var playerEnt = target.targetEntity;
                if (playerEnt == Entity.Null || !inventoryBuf.HasBuffer(playerEnt))
                {
                    em.DestroyEntity(rpcEnt);
                    continue;
                }

                var items = inventoryBuf[playerEnt];
                int idx = rpc.SlotIndex;

                if (idx < 0 || idx >= items.Length || items[idx].objectID != rpc.PotionID || items[idx].amount <= 0)
                {
                    em.DestroyEntity(rpcEnt);
                    continue;
                }

                var consumed = items[idx];
                var consumedData = consumed.objectData;
                bool godMode = false;

                consumeRequests.Add(new InventoryChangeBuffer
                {
                    playerEntity = playerEnt,
                    inventoryChangeData = Create.ConsumeEntityAt(
                        playerEnt, idx, 1,
                        destroy: true, dontConsume: godMode,
                        positionToSet: positions[playerEnt].Position,
                        variationToInstatiate: consumedData.variation)
                });

                GrantItemBenefits(playerEnt, consumedData, db, condTable, healths, manas, hungers,
                    states, effSummaries, condSummaries, condBufs, hpChanges, flowerComp, fishComp,
                    givesOnConsume, tick.ServerTick, tickFreq);

                if (sharedCooldowns.TryGetBuffer(playerEnt, out var cooldownBuf))
                {
                    if (!_cachedCooldowns.TryGetValue(rpc.PotionID, out var cd))
                    {
                        var cdData = new ObjectDataCD { objectID = rpc.PotionID, variation = 0 };
                        if (PugDatabase.TryGetComponent<CooldownCD>(cdData, out cd))
                            _cachedCooldowns[rpc.PotionID] = cd;
                        else
                            cd = default;
                    }

                    if (cd.cooldown > 0f)
                    {
                        int slot = (int)cd.syncedSharedCooldownType;
                        if (slot >= 0 && slot < cooldownBuf.Length)
                        {
                            var entry = cooldownBuf[slot];
                            entry.cooldown.Start(tick.ServerTick, cd.cooldown, tickFreq);
                            cooldownBuf[slot] = entry;
                        }
                    }
                }

                em.DestroyEntity(rpcEnt);
            }

            rpcEntities.Dispose();
            rpcData.Dispose();
        }

        private static void GrantItemBenefits(Entity playerEnt, ObjectDataCD itemData, PugDatabase.DatabaseBankCD db,
            ConditionsTableCD condTable, ComponentLookup<HealthCD> healths, ComponentLookup<ManaCD> manas,
            ComponentLookup<HungerCD> hungers, ComponentLookup<PlayerStateCD> states,
            BufferLookup<SummarizedConditionEffectsBuffer> effSummaries,
            BufferLookup<SummarizedConditionsBuffer> condSummaries,
            BufferLookup<ConditionsBuffer> condBufs, DynamicBuffer<HealthChangeBuffer> hpChanges,
            ComponentLookup<FlowerCD> flowerComp, ComponentLookup<FishCD> fishComp,
            BufferLookup<GivesConditionsWhenConsumedBuffer> givesOnConsume,
            NetworkTick currentTick, uint tickFreq)
        {
            if (!healths.HasComponent(playerEnt) || !manas.HasComponent(playerEnt) || !hungers.HasComponent(playerEnt) ||
                !states.HasComponent(playerEnt) || !effSummaries.HasBuffer(playerEnt) || !condSummaries.HasBuffer(playerEnt) ||
                !condBufs.HasBuffer(playerEnt)) return;

            var hp = healths.GetRefRW(playerEnt);
            var mp = manas.GetRefRW(playerEnt);
            var hunger = hungers.GetRefRW(playerEnt);
            var state = states[playerEnt];
            var effSum = effSummaries[playerEnt];
            var condSum = condSummaries[playerEnt];
            var conds = condBufs[playerEnt];

            bool isCooked = PugDatabase.HasComponent<CookedFoodCD>(itemData);
            var ingredients = new FixedList64Bytes<ObjectDataCD>();
            ingredients.Add(itemData);
            if (isCooked)
            {
                ingredients.Add(new ObjectDataCD { objectID = CookedFoodCD.GetPrimaryIngredientFromVariation(itemData.variation), amount = 1 });
                ingredients.Add(new ObjectDataCD { objectID = CookedFoodCD.GetSecondaryIngredientFromVariation(itemData.variation), amount = 1 });
            }

            using var conditions = ConditionUIExtensions.GetConditionsOnConsume(itemData, ingredients, isCooked, playerEnt,
                db, condTable, flowerComp, fishComp, givesOnConsume, condSum, Allocator.Temp);

            for (int i = 0; i < conditions.Length; i++)
            {
                var c = conditions[i];
                if (_conditionActions.TryGetValue(c.conditionID, out var action))
                    action(c, playerEnt, hp, mp, hunger, state, effSum, condSum, conds, hpChanges, condTable, currentTick, tickFreq);
                else
                    EntityUtility.AddOrRefreshCondition(c, conds, condTable, currentTick, tickFreq, condSum);
            }
        }

        private static void BuildConditionActions()
        {
            _conditionActions[ConditionID.HealthAddition] = (c, ent, hp, mp, hunger, state, effSum, condSum, conds, hpChanges, condTable, tick, freq) =>
            {
                PlayerController.HealPlayer(c.value, ref hp.ValueRW, in state, in effSum);
            };
            _conditionActions[ConditionID.HealthAdditionPercentage] = (c, ent, hp, mp, hunger, state, effSum, condSum, conds, hpChanges, condTable, tick, freq) =>
            {
                int max = hp.ValueRO.GetMaxHealthWithConditions(effSum);
                int amount = (int)math.round(math.clamp((float)c.value / 100f * max, 0f, max));
                PlayerController.HealPlayer(amount, ref hp.ValueRW, in state, in effSum);
            };
            _conditionActions[ConditionID.ManaAdditionPercentage] = (c, ent, hp, mp, hunger, state, effSum, condSum, conds, hpChanges, condTable, tick, freq) =>
            {
                int gain = (int)math.round(math.clamp((float)c.value / 100f * mp.ValueRO.maxMana, 0f, mp.ValueRO.maxMana));
                PlayerController.AddManaToPlayer(gain, ref mp.ValueRW, in state, in effSum);
            };
            _conditionActions[ConditionID.HungerAddition] = (c, ent, hp, mp, hunger, state, effSum, condSum, conds, hpChanges, condTable, tick, freq) =>
            {
                PlayerController.AddHunger(c.value, in state, ref hunger.ValueRW);
            };
            _conditionActions[ConditionID.HealthReduction] = (c, ent, hp, mp, hunger, state, effSum, condSum, conds, hpChanges, condTable, tick, freq) =>
            {
                hpChanges.Add(new HealthChangeBuffer { healthChange = new HealthChange { entity = ent, amount = c.value } });
            };
        }
    }
}