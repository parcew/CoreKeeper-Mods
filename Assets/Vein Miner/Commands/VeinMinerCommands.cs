using QFSW.QC;
using Unity.NetCode;
using PugMod;
using UnityEngine.Scripting;
using VeinMiner.Components;

namespace VeinMiner.Commands
{
    [CommandPrefix("veinminer/")]
    public static class VeinMinerCommands
    {
        [Preserve]
        [CommandWithModSupport("off", "Disables the ore glow effect until you turn it on again or rejoin.", paramsInGlobalSuggestions: 0)]
        public static void DisableHighlight()
        {
            SendToggleRpc(false);
        }

        [Preserve]
        [CommandWithModSupport("on", "Re-enables the ore glow effect.", paramsInGlobalSuggestions: 0)]
        public static void EnableHighlight()
        {
            SendToggleRpc(true);
        }

        private static void SendToggleRpc(bool enable)
        {
            if (Manager.main.player == null)
            {
                Manager.menu.quantumConsole.LogToConsole("You must be in-game to use this command.");
                return;
            }

            var world = Manager.ecs.ClientWorld;
            if (world == null) return;

            var entity = world.EntityManager.CreateEntity(typeof(VeinHighlightToggleRpc), typeof(SendRpcCommandRequest));
            world.EntityManager.SetComponentData(entity, new VeinHighlightToggleRpc
            {
                playerEntity = Manager.main.player.entity,
                enable = enable
            });

            if (enable)
                Manager.menu.quantumConsole.LogToConsole("Ore glow re-enabled.");
            else
                Manager.menu.quantumConsole.LogToConsole("Ore glow disabled. Use /veinminer on to restore it.");
        }
    }
}