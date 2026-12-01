using System.Collections.Generic;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using QuickPotionMod.Components;
using QuickPotionMod.Utilities;

namespace QuickPotionMod.Systems.Client
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class PotionInputHandler : PugSimulationSystemBase
    {
        private float _nextHealTime;
        private float _nextManaTime;
        private float _nextBuffFoodTime;
        private EffectID _lastEffectID;
        private const float VisualCooldownDuration = 0.5f;

        private static readonly Dictionary<ObjectID, float> _cooldownCache = new();

        private static readonly ObjectID[] HealPotionIDs = { ObjectID.GreaterHealingPotion, ObjectID.HealingPotion };
        private static readonly ObjectID[] ManaPotionIDs = { ObjectID.GreaterManaPotion, ObjectID.ManaPotion };
        private static readonly ObjectID[] BuffPotionIDs =
        {
            ObjectID.UnusualPotion, ObjectID.BurnResistancePotion, ObjectID.EnragePotion,
            ObjectID.KeenPotion, ObjectID.MagicPotion, ObjectID.MinionPotion,
            ObjectID.StoneskinPotion, ObjectID.PoisonAidPotion, ObjectID.GuardiansPotion,
            ObjectID.CavelingCoffee, ObjectID.HeartberrySoda, ObjectID.CrystalWater
        };

        private readonly List<(int absoluteSlot, ObjectID objectID, float score)> _foodSlots = new();

        protected override void OnUpdate()
        {
            if (Manager.main.player == null) return;
            if (Manager.input.textInputIsActive) return;

            var player = Manager.main.player;
            var rewiredPlayer = player.inputModule.rewiredPlayer;
            float now = UnityEngine.Time.time;

            int sent = 0;
            float maxCooldown = 0f;

            if (rewiredPlayer.GetButtonDown("QuickPotionHeal") && now >= _nextHealTime)
            {
                sent = SendGroup(player, HealPotionIDs, ref maxCooldown);
                if (sent > 0) _nextHealTime = now + maxCooldown;
                _lastEffectID = EffectID.DrinkPotionDefault;
            }
            else if (rewiredPlayer.GetButtonDown("QuickPotionMana") && now >= _nextManaTime)
            {
                sent = SendGroup(player, ManaPotionIDs, ref maxCooldown);
                if (sent > 0) _nextManaTime = now + maxCooldown;
                _lastEffectID = EffectID.DrinkPotionDefault;
            }
            else if (rewiredPlayer.GetButtonDown("QuickPotionBuff") && now >= _nextBuffFoodTime)
            {
                sent = SendGroupWithVisualTimer(player, BuffPotionIDs, ref maxCooldown);
                if (sent > 0) _nextBuffFoodTime = now + maxCooldown;
                _lastEffectID = EffectID.DrinkPotionDefault;
            }
            else if (rewiredPlayer.GetButtonDown("QuickPotionEat") && now >= _nextBuffFoodTime)
            {
                sent = SendAllFoodsWithVisualTimer(player, ref maxCooldown);
                if (sent > 0) _nextBuffFoodTime = now + maxCooldown;
                _lastEffectID = EffectID.EatDefault;
            }

            if (sent == 0) return;

            var localTransform = SystemAPI.GetComponent<LocalTransform>(player.entity);
            var effectBuffer = SystemAPI.GetBuffer<GhostEffectEventBuffer>(player.entity);
            ref var effectPointer = ref SystemAPI.GetComponentRW<GhostEffectEventBufferPointerCD>(player.entity).ValueRW;
            var networkTime = SystemAPI.GetSingleton<NetworkTime>();
            effectBuffer.AddToRingBuffer(ref effectPointer, new GhostEffectEventBuffer
            {
                Tick = networkTime.ServerTick,
                value = new EffectEventCD { effectID = _lastEffectID, position1 = localTransform.Position }
            });
        }

        private int SendGroup(PlayerController player, ObjectID[] ids, ref float maxCooldown)
        {
            int count = 0;
            foreach (var id in ids)
            {
                int absoluteSlot = FindAbsoluteSlot(player, id);
                if (absoluteSlot < 0) continue;

                SendRpc(id, absoluteSlot);
                UpdateMaxCooldown(id, ref maxCooldown);
                count++;
            }
            return count;
        }

        private int SendGroupWithVisualTimer(PlayerController player, ObjectID[] ids, ref float maxCooldown)
        {
            int count = 0;
            foreach (var id in ids)
            {
                int absoluteSlot = FindAbsoluteSlot(player, id);
                if (absoluteSlot < 0) continue;

                SendRpc(id, absoluteSlot);
                VisualCooldownTimer.SetTimer(absoluteSlot, VisualCooldownDuration);
                UpdateMaxCooldown(id, ref maxCooldown);
                count++;
            }
            if (count > 0 && maxCooldown <= 0f) maxCooldown = VisualCooldownDuration;
            return count;
        }

        private int SendAllFoodsWithVisualTimer(PlayerController player, ref float maxCooldown)
        {
            BuildFoodSlotList(player);
            int count = 0;
            foreach (var (absoluteSlot, id, _) in _foodSlots)
            {
                SendRpc(id, absoluteSlot);
                VisualCooldownTimer.SetTimer(absoluteSlot, VisualCooldownDuration);
                UpdateMaxCooldown(id, ref maxCooldown);
                count++;
            }
            if (count > 0 && maxCooldown <= 0f) maxCooldown = VisualCooldownDuration;
            return count;
        }

        private void SendRpc(ObjectID id, int absoluteSlot)
        {
            var rpc = new DrinkPotionRpc { PotionID = id, SlotIndex = absoluteSlot };
            var ent = EntityManager.CreateEntity(typeof(DrinkPotionRpc), typeof(SendRpcCommandRequest));
            EntityManager.SetComponentData(ent, rpc);
        }

        private void UpdateMaxCooldown(ObjectID potionID, ref float maxCooldown)
        {
            if (!_cooldownCache.TryGetValue(potionID, out float cd))
            {
                cd = 0.5f;
                var data = new ObjectDataCD { objectID = potionID, variation = 0 };
                if (PugDatabase.TryGetComponent<CooldownCD>(data, out var ccd) && ccd.cooldown > 0f)
                    cd = ccd.cooldown;
                _cooldownCache[potionID] = cd;
            }
            if (cd > maxCooldown) maxCooldown = cd;
        }

        private void BuildFoodSlotList(PlayerController player)
        {
            _foodSlots.Clear();
            var handlers = GetAllInventoryHandlers(player);
            var seen = new HashSet<(ObjectID, int)>();

            foreach (var handler in handlers)
            {
                int size = handler.size;
                int start = handler.startPosInBuffer;
                for (int i = 0; i < size; i++)
                {
                    var obj = handler.GetObjectData(i);
                    if (obj.objectID == ObjectID.None || obj.amount <= 0) continue;

                    var data = new ObjectDataCD { objectID = obj.objectID, variation = obj.variation };
                    if (PugDatabase.HasComponent<PotionCD>(data)) continue;
                    if (!PugDatabase.HasComponent<GivesConditionsWhenConsumedBuffer>(data)) continue;

                    var key = (data.objectID, data.variation);
                    if (seen.Contains(key)) continue;

                    ObjectInfo info = PugDatabase.GetObjectInfo(data.objectID, data.variation);
                    if (info == null || info.objectType != ObjectType.Eatable) continue;

                    float totalScore = 0f;
                    var buffer = PugDatabase.GetBuffer<GivesConditionsWhenConsumedBuffer>(data);
                    for (int j = 0; j < buffer.Length; j++)
                    {
                        var cond = buffer[j].conditionDataContainer.conditionData;
                        if (cond.conditionID == ConditionID.HealthAdditionPercentage)
                            totalScore += cond.value * 2f;
                        else if (cond.conditionID == ConditionID.ManaAdditionPercentage)
                            totalScore += cond.value * 1f;
                        else
                            totalScore += cond.value + cond.duration * 0.01f;
                    }

                    if (totalScore > 0f)
                    {
                        _foodSlots.Add((start + i, obj.objectID, totalScore));
                        seen.Add(key);
                    }
                }
            }

            _foodSlots.Sort((a, b) => a.score.CompareTo(b.score));
        }

        private static int FindAbsoluteSlot(PlayerController player, ObjectID id)
        {
            var handlers = GetAllInventoryHandlers(player);
            foreach (var handler in handlers)
            {
                int size = handler.size;
                int start = handler.startPosInBuffer;
                for (int i = 0; i < size; i++)
                {
                    var obj = handler.GetObjectData(i);
                    if (obj.objectID == id && obj.amount > 0)
                        return start + i;
                }
            }
            return -1;
        }

        private static List<InventoryHandler> GetAllInventoryHandlers(PlayerController player)
        {
            var handlers = new List<InventoryHandler>();
            var pouches = player.equipmentHandler.pouchInventorySlotsHandlers;
            for (int i = 0; i < pouches.Length; i++)
            {
                var pouch = pouches[i];
                if (pouch != null && pouch.size > 0)
                    handlers.Add(pouch);
            }
            handlers.Add(player.playerInventoryHandler);

            var entityMono = (EntityMonoBehaviour)player;
            if (entityMono != null)
            {
                var inventoryBuffer = EntityUtility.GetBuffer<InventoryBuffer>(entityMono.entity, entityMono.world);
                for (int i = 0; i < inventoryBuffer.Length; i++)
                {
                    var inv = inventoryBuffer[i];
                    if (inv.extraInventorySizeSlot != -1 && inv.size > 0)
                    {
                        var handler = new InventoryHandler(entityMono, entityMono.world, inv.startIndex, inv.sizeX, inv.size);
                        handlers.Insert(0, handler);
                    }
                }
            }

            return handlers;
        }
    }
}