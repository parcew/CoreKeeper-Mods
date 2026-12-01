using Unity.Entities;
using CoreLib.Submodule.Command.Data;
using CoreLib.Submodule.Command.Interface;
using MasterExp.Config;
using MasterExp.SharedUI;

namespace MasterExp.Commands
{
    public class MasterExpCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            if (!MasterExpMod.CanModifyOptions)
                return new CommandOutput("[MasterExp] Only the host can use this command.", CommandStatus.Error);

            if (MasterExpMod.UIInstance == null)
                return new CommandOutput("[MasterExp] UI is not available. Enter a world first.", CommandStatus.Error);

            if (MasterExpMod.UIInstance.activeSelf)
                return new CommandOutput("[MasterExp] Configuration is already open.", CommandStatus.Error);

            MasterExpMod.UIInstance.SetActive(true);
            MasterExpSounds.PlayOpen();
            ModUICoordinator.NotifyUIOpened(MasterExpMod.InternalName);

            return "[MasterExp] Configuration opened.";
        }

        public string GetDescription()
        {
            return "Opens the Master Experience configuration window. Usage: /masterexp or /mexp";
        }

        public string[] GetTriggerNames()
        {
            return new[] { "masterexp", "mexp" };
        }
    }
}