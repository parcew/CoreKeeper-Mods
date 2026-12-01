using Unity.Entities;
using QCP = QFSW.QC.QuantumConsoleProcessor;
using UnityEngine;
using PugMod;

namespace MapReveal
{
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial class MapRevealSystem : PugSimulationSystemBase
    {
        private enum Step { Idle, Wait128, Confirm500, Wait500, Confirm1700, Done }
        private Step _step = Step.Idle;
        private double _nextActionTime;
        private static bool _completed = false;
        private static bool IsHost => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld != null;

        private const float WaitAfter128 = 20f;
        private const float WaitAfter500 = 25f;
        private const float ConfirmDelay = 0.5f;

        protected override void OnCreate()
        {
            API.Client.OnWorldCreated += () =>
            {
                _completed = false;
                _step = Step.Idle;
                _nextActionTime = 0;
            };
        }

        protected override void OnUpdate()
        {
            if (_completed || !IsHost || API.Client.LocalPlayer == null) return;

            switch (_step)
            {
                case Step.Idle:
                    QCP.InvokeCommand("revealExploredAreas 128");
                    _nextActionTime = SystemAPI.Time.ElapsedTime + WaitAfter128;
                    _step = Step.Wait128;
                    break;

                case Step.Wait128:
                    if (SystemAPI.Time.ElapsedTime < _nextActionTime) return;
                    QCP.InvokeCommand("revealExploredAreas 500");
                    _nextActionTime = SystemAPI.Time.ElapsedTime + ConfirmDelay;
                    _step = Step.Confirm500;
                    break;

                case Step.Confirm500:
                    if (SystemAPI.Time.ElapsedTime < _nextActionTime) return;
                    QCP.InvokeCommand("revealExploredAreas 500");
                    _nextActionTime = SystemAPI.Time.ElapsedTime + WaitAfter500;
                    _step = Step.Wait500;
                    break;

                case Step.Wait500:
                    if (SystemAPI.Time.ElapsedTime < _nextActionTime) return;
                    QCP.InvokeCommand("revealExploredAreas 1700");
                    _nextActionTime = SystemAPI.Time.ElapsedTime + ConfirmDelay;
                    _step = Step.Confirm1700;
                    break;

                case Step.Confirm1700:
                    if (SystemAPI.Time.ElapsedTime < _nextActionTime) return;
                    QCP.InvokeCommand("revealExploredAreas 1700");
                    _step = Step.Done;
                    _completed = true;
                    Debug.Log("[MapReveal] Map fully revealed.");
                    break;

                case Step.Done:
                    break;
            }
        }
    }
}