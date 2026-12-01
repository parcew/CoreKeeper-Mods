using Unity.Entities;
using CoreLib.Submodule.Command.Data;
using CoreLib.Submodule.Command.Interface;

namespace NeverDark.Commands
{
    public class NeverDarkCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            if (parameters.Length == 0)
            {
                NeverDarkMod.ToggleEffect();
                return $"[{NeverDarkMod.InternalName}] Effect toggled.";
            }

            string sub = parameters[0].ToLowerInvariant();
            if (sub == "on")
            {
                NeverDarkMod.SetEffectEnabled(true);
                return $"[{NeverDarkMod.InternalName}] Effect enabled.";
            }
            if (sub == "off")
            {
                NeverDarkMod.SetEffectEnabled(false);
                return $"[{NeverDarkMod.InternalName}] Effect disabled.";
            }

            return new CommandOutput($"[{NeverDarkMod.InternalName}] Usage: /{NeverDarkMod.InternalName.ToLowerInvariant()} [on|off]", CommandStatus.Error);
        }

        public string GetDescription()
        {
            return $"Toggles or sets the Never Dark effect on/off. Usage: /{NeverDarkMod.InternalName.ToLowerInvariant()} [on|off]";
        }

        public string[] GetTriggerNames()
        {
            return new[] { NeverDarkMod.InternalName.ToLowerInvariant() };
        }
    }
}