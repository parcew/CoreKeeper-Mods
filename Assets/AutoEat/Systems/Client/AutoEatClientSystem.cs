using System.Collections.Generic;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using AutoEat.Commands;
using AutoEat.Components;
using AutoEat.Utilities;

namespace AutoEat.Systems.Client
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class AutoEatClientSystem : PugSimulationSystemBase
    {
        private float _nextEatTime;
        private const float EatCooldown = 0.5f;
        private static readonly List<(int slot, ObjectID id)> _foodSlots = new();

        protected override void OnUpdate()
        {
            if (!AutoEatCommands.IsEnabled) return;
            if (Manager.main.player == null) return;
            if (!SystemAPI.HasSingleton<NetworkTime>()) return;
            if (Manager.input.textInputIsActive) return;

            var player = Manager.main.player;
            var playerEntity = player.entity;

            if (!SystemAPI.HasComponent<HungerCD>(playerEntity)) return;
            var hunger = SystemAPI.GetComponent<HungerCD>(playerEntity);

            if (hunger.hunger > AutoEatCommands.HungerThreshold) return;

            float now = UnityEngine.Time.time;
            if (now < _nextEatTime) return;

            BuildFoodSlotList(player);
            if (_foodSlots.Count == 0) return;

            var (slot, id) = _foodSlots[0];
            SendRpc(id, slot);
            _nextEatTime = now + EatCooldown;

            var localTransform = SystemAPI.GetComponent<LocalTransform>(playerEntity);
            var effectBuffer = SystemAPI.GetBuffer<GhostEffectEventBuffer>(playerEntity);
            ref var effectPointer = ref SystemAPI.GetComponentRW<GhostEffectEventBufferPointerCD>(playerEntity).ValueRW;
            var networkTime = SystemAPI.GetSingleton<NetworkTime>();
            effectBuffer.AddToRingBuffer(ref effectPointer, new GhostEffectEventBuffer
            {
                Tick = networkTime.ServerTick,
                value = new EffectEventCD { effectID = EffectID.EatDefault, position1 = localTransform.Position }
            });
        }

        private void SendRpc(ObjectID id, int slot)
        {
            var rpc = new AutoEatRpc { ObjectID = id, SlotIndex = slot };
            var ent = EntityManager.CreateEntity(typeof(AutoEatRpc), typeof(SendRpcCommandRequest));
            EntityManager.SetComponentData(ent, rpc);
            VisualCooldownTimer.SetTimer(slot, EatCooldown);
        }

        private void BuildFoodSlotList(PlayerController player)
        {
            _foodSlots.Clear();
            var handlers = GetAllInventoryHandlers(player);

            foreach (var handler in handlers)
            {
                int size = handler.size;
                int start = handler.startPosInBuffer;
                for (int i = 0; i < size; i++)
                {
                    var obj = handler.GetObjectData(i);
                    if (obj.objectID == ObjectID.None || obj.amount <= 0) continue;

                    var data = new ObjectDataCD { objectID = obj.objectID, variation = obj.variation };
                    if (!PugDatabase.HasComponent<GivesConditionsWhenConsumedBuffer>(data)) continue;
                    if (!PugDatabase.HasComponent<CookedFoodCD>(data)) continue;

                    var info = PugDatabase.GetObjectInfo(data.objectID, data.variation);
                    if (info == null || info.objectType != ObjectType.Eatable) continue;

                    _foodSlots.Add((start + i, obj.objectID));
                }
            }

            _foodSlots.Sort((a, b) => a.slot.CompareTo(b.slot));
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