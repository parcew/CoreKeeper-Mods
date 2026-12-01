using Unity.Entities;
using CoreLib.Submodule.Command.Data;
using CoreLib.Submodule.Command.Interface;
using LootFilter.Sounds;
using LootFilter.SharedUI;

namespace LootFilter.Commands
{
    public class LootFilterCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            if (LootFilterMod.UIInstance == null)
                return new CommandOutput("[LootFilter] UI is not available. Enter a world first.", CommandStatus.Error);

            if (LootFilterMod.UIInstance.activeSelf)
                return new CommandOutput("[LootFilter] UI is already open.", CommandStatus.Error);

            LootFilterMod.UIInstance.SetActive(true);
            LootFilterSounds.PlayOpen();
            ModUICoordinator.NotifyUIOpened("LootFilter");
            return "[LootFilter] Mod opened.";
        }

        public string GetDescription()
        {
            return "Opens the Loot Filter configuration window. Usage: /lootfilter";
        }

        public string[] GetTriggerNames()
        {
            return new[] { "lootfilter" };
        }
    }
}