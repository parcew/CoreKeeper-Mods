using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine.UIElements;
using Unity.Transforms;
using PlayerEquipment;
using PlayerState;
using MasterFishing.Components;
using MasterFishing.Helpers;
using MasterFishing.UI;
using MasterFishing.Menu;

namespace MasterFishing.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(RunSimulationSystemGroup), OrderLast = true)]
    [UpdateAfter(typeof(SendClientInputSystem))]
    public partial class MasterFishingSystem : PugSimulationSystemBase
    {
        private EntityQuery _playerQuery;

        protected override void OnCreate()
        {
            _playerQuery = GetEntityQuery(
                ComponentType.ReadWrite<ClientInputData>(),
                ComponentType.ReadOnly<EquipmentSlotCD>(),
                ComponentType.ReadOnly<PlayerStateCD>(),
                ComponentType.ReadOnly<GhostOwnerIsLocal>(),
                ComponentType.ReadOnly<EquippedObjectCD>(),
                ComponentType.ReadOnly<LocalTransform>()
            );
            RequireForUpdate(_playerQuery);
        }

        protected override void OnUpdate()
        {
            if (_playerQuery.IsEmpty) return;
            Entity playerEntity = _playerQuery.GetSingletonEntity();

            var inputRefRW = SystemAPI.GetComponentRW<ClientInputData>(playerEntity);
            ref ClientInputData inputData = ref inputRefRW.ValueRW;
            ClientInput commandInput = UnsafeUtility.As<ClientInputData, ClientInput>(ref inputData);

            if (MasterFishingMod.ForceCloseRequested)
            {
                MasterFishingMod.ForceCloseRequested = false;
                var eqObj = SystemAPI.GetComponent<EquippedObjectCD>(playerEntity);
                MasterFishingMod.OriginalEquippedSlot = eqObj.equippedSlotIndex;
                commandInput.equippedSlotIndex = (byte)((eqObj.equippedSlotIndex + 1) % 10);
                ShowFishingUI(false);
                ForceCloseEncyclopedia();
                inputData = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
                return;
            }

            if (MasterFishingMod.OriginalEquippedSlot >= 0)
            {
                var currentPlayerState = SystemAPI.GetComponent<PlayerStateCD>(playerEntity);
                if (!currentPlayerState.HasAnyState(PlayerStateEnum.Fishing))
                {
                    commandInput.equippedSlotIndex = (byte)MasterFishingMod.OriginalEquippedSlot;
                    MasterFishingMod.OriginalEquippedSlot = -1;
                }
            }

            EquipmentSlotCD slot = SystemAPI.GetComponent<EquipmentSlotCD>(playerEntity);
            if (slot.slotType != EquipmentSlotType.FishingRodSlot || Manager.ui.isAnyInventoryShowing || Manager.menu.IsAnyMenuActive())
            {
                ShowFishingUI(false);
                ForceCloseEncyclopedia();
                inputData = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
                return;
            }

            if (!SystemAPI.HasComponent<MasterFishingSessionCD>(playerEntity))
            {
                EntityManager.AddComponentData(playerEntity, new MasterFishingSessionCD
                {
                    IsEnabled = true,
                    ReelTimer = new TickTimer(0),
                    LastCaughtItem = ObjectID.None,
                    SessionCatchCount = 0,
                    SessionBonusXpCount = 0,
                    SessionStartTime = 0,
                    LastKnownFishCounter = -1,
                    IsSessionActive = false
                });
            }

            var sessionRef = SystemAPI.GetComponentRW<MasterFishingSessionCD>(playerEntity);
            ref MasterFishingSessionCD session = ref sessionRef.ValueRW;

            if (!session.IsEnabled)
            {
                ForceCloseEncyclopedia();
                inputData = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
                return;
            }

            FishingStateCD fishState = SystemAPI.GetComponent<FishingStateCD>(playerEntity);
            int currentCounter = fishState.caughtFishCounter;

            if (session.LastKnownFishCounter == -1)
            {
                session.LastKnownFishCounter = currentCounter;
            }
            else if (currentCounter > session.LastKnownFishCounter)
            {
                int newCatches = currentCounter - session.LastKnownFishCounter;
                session.LastKnownFishCounter = currentCounter;
                session.LastCaughtItem = fishState.displayFishingLootToSpawn != ObjectID.None ? fishState.displayFishingLootToSpawn : fishState.fishingLootToSpawn;
                session.SessionCatchCount += newCatches;

                if (Manager.main?.player != null)
                {
                    LocalTransform playerTransform = SystemAPI.GetComponent<LocalTransform>(playerEntity);
                    UnityEngine.Vector3 unityPos = Manager.main.player.transform.position;
                    FishingComboHelper.OnItemCaught(playerTransform.Position, unityPos, session.LastCaughtItem);
                    FishingLootHelper.ProcessGlobalLoot(playerTransform.Position, unityPos, session.LastCaughtItem);

                    var pendingDrops = DropRequestHelper.GetPendingDrops();
                    foreach (var drop in pendingDrops)
                    {
                        Entity rpcEntity = EntityManager.CreateEntity();
                        EntityManager.AddComponentData(rpcEntity, new DropItemRPC
                        {
                            ObjectId = drop.ObjectId,
                            Amount = drop.Amount,
                            Position = drop.Position
                        });
                        EntityManager.AddComponent<SendRpcCommandRequest>(rpcEntity);
                    }
                }

                UIBridge.RaiseCatchesUpdated(session.SessionCatchCount);

                int itemXpBonus = FishingRodXpHelper.GetRodXpBonus(GetEquippedRod(playerEntity));
                if (Options.Instance.EnableBonusXP && itemXpBonus > 0)
                {
                    session.SessionBonusXpCount += itemXpBonus;

                    Entity rpcEntity = EntityManager.CreateEntity();
                    EntityManager.AddComponent<MasterFishingBonusXpRPC>(rpcEntity);
                    EntityManager.AddComponent<SendRpcCommandRequest>(rpcEntity);

                    UIBridge.RaiseBonusXpUpdated(session.SessionBonusXpCount);
                }

                if (session.LastCaughtItem != ObjectID.None)
                    UIBridge.RaiseLastCatchUpdated(session.LastCaughtItem);
            }

            PlayerStateCD playerState = SystemAPI.GetComponent<PlayerStateCD>(playerEntity);
            bool isFishing = playerState.HasAnyState(PlayerStateEnum.Fishing);

            if (isFishing)
            {
                if (MenuScript.IsMouseOverUI && MasterFishingMod.UIInstance != null)
                {
                    commandInput.SetButtonState(CommandInputButtonStateNames.Interact_Pressed, false);
                    commandInput.SetButtonState(CommandInputButtonStateNames.Interact_HeldDown, false);
                    commandInput.SetButtonState(CommandInputButtonStateNames.InteractWithObject_Pressed, false);
                }

                if (fishState.isSuccessfullyFishing && !session.IsSessionActive)
                {
                    session.SessionStartTime = SystemAPI.Time.ElapsedTime;
                    session.IsSessionActive = true;
                }

                ShowFishingUI(session.IsSessionActive);

                if (session.IsSessionActive)
                {
                    UIBridge.RaiseSessionTimeUpdated(SystemAPI.Time.ElapsedTime - session.SessionStartTime);
                }
            }
            else
            {
                ShowFishingUI(false);
                ForceCloseEncyclopedia();

                if (session.IsSessionActive)
                {
                    session.SessionStartTime = 0;
                    session.IsSessionActive = false;
                    session.SessionCatchCount = 0;
                    session.SessionBonusXpCount = 0;
                    session.LastKnownFishCounter = currentCounter;
                    FishingComboHelper.ResetFishingCombo();
                    FishingLootHelper.ResetLootEvents();
                    UIBridge.RaiseSessionReset();
                }
                else
                {
                    UIBridge.RaiseSessionTimeUpdated(0);
                }

                inputData = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
                return;
            }

            NetworkTime netTime = SystemAPI.GetSingleton<NetworkTime>();
            NetworkTick tick = netTime.ServerTick;
            uint tps = (uint)SystemAPI.GetSingleton<ClientServerTickRate>().SimulationTickRate;

            if (!session.ReelTimer.isRunning && commandInput.IsButtonStateSet(CommandInputButtonStateNames.SecondInteract_HeldDown))
            {
                inputData = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
                return;
            }

            if (session.ReelTimer.isRunning)
            {
                if (!session.ReelTimer.IsTimerElapsed(tick))
                    commandInput.SetButtonState(CommandInputButtonStateNames.SecondInteract_HeldDown, true);
                else
                    session.ReelTimer.Stop(tick);
            }
            else if (fishState.fishIsNibbling && !fishState.isFishingAtOctopusBoss)
            {
                session.ReelTimer.Start(tick, 0.2f, tps);
                commandInput.SetButtonState(CommandInputButtonStateNames.SecondInteract_HeldDown, true);
            }

            inputData = UnsafeUtility.As<ClientInput, ClientInputData>(ref commandInput);
        }

        private ObjectID GetEquippedRod(Entity playerEntity)
        {
            if (!SystemAPI.HasComponent<EquippedObjectCD>(playerEntity) || !EntityManager.HasBuffer<ContainedObjectsBuffer>(playerEntity))
                return ObjectID.None;

            EquippedObjectCD equippedObj = SystemAPI.GetComponent<EquippedObjectCD>(playerEntity);
            var inventoryBuffer = EntityManager.GetBuffer<ContainedObjectsBuffer>(playerEntity);

            if (equippedObj.equippedSlotIndex < 0 || equippedObj.equippedSlotIndex >= inventoryBuffer.Length)
                return ObjectID.None;

            return inventoryBuffer[equippedObj.equippedSlotIndex].objectData.objectID;
        }

        private void ShowFishingUI(bool visible)
        {
            if (MasterFishingMod.UIInstance == null) return;

            if (visible)
            {
                MasterFishingMod.UIInstance.SetActive(true);
                var root = MasterFishingMod.UIInstance.GetComponent<UIDocument>()?.rootVisualElement;
                if (root != null)
                {
                    root.style.opacity = 1f;
                    root.pickingMode = PickingMode.Position;
                }
            }
            else
            {
                var root = MasterFishingMod.UIInstance.GetComponent<UIDocument>()?.rootVisualElement;
                if (root != null)
                {
                    root.pickingMode = PickingMode.Ignore;
                }
                MasterFishingMod.UIInstance.SetActive(false);
            }
        }

        private void ForceCloseEncyclopedia()
        {
            var menuScript = MasterFishingMod.UIInstance?.GetComponent<MenuScript>();
            var root = MasterFishingMod.UIInstance?.GetComponent<UIDocument>()?.rootVisualElement;
            var encyclopediaEl = root?.Q<VisualElement>("Encyclopedia");

            if (encyclopediaEl != null && encyclopediaEl.ClassListContains("menu-central-visible"))
                menuScript?.ToggleEncyclopedia();
        }
    }
}