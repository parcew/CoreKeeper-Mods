using Unity.NetCode;
using UnityEngine.Scripting;
using QFSW.QC;
using PugMod;
using EternalUpgrade.Components;

namespace EternalUpgrade.Commands
{
    [CommandPrefix("eternalupgrade/")]
    public static class EternalCommands
    {
        [Preserve]
        [CommandWithModSupport("downgrade", "Restores all level 21 items in your inventory back to level 20.", paramsInGlobalSuggestions: 0)]
        public static void DowngradeItemsFrom21To20()
        {
            if (Manager.main.player == null)
            {
                Manager.menu.quantumConsole.LogToConsole("You must be in-game to use this command.");
                return;
            }

            var clientWorld = Manager.ecs.ClientWorld;
            if (clientWorld == null) return;

            var entityManager = clientWorld.EntityManager;
            var entity = entityManager.CreateEntity(typeof(DowngradeRPC), typeof(SendRpcCommandRequest));
            entityManager.SetComponentData(entity, new DowngradeRPC { Message = "downgrade" });
            Manager.menu.quantumConsole.LogToConsole("All level 21 items in your inventory have been downgraded to level 20.");
        }
    }
}