using System.Globalization;
using CoreLib.Submodule.Command.Data;
using CoreLib.Submodule.Command.Interface;
using Unity.Entities;
using UnityEngine;

namespace BoatTurbo.Commands
{
    public static class BoatTurboConfig
    {
        public const float DefaultMultiplier = 5f;
        public const float MinMultiplier = 1f;
        public const float MaxMultiplier = 11f;

        public static float GlobalMultiplier { get; set; } = DefaultMultiplier;
    }

    public class BoatSpeedSetCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            if (!BoatTurboMod.CanModifyOptions)
                return new CommandOutput("[BoatTurbo] Only the host or local player can change the boat speed.", CommandStatus.Error);

            if (parameters.Length < 1 ||
                !float.TryParse(parameters[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float newSpeed))
                return new CommandOutput($"[BoatTurbo] Usage: /boatspeed X ({BoatTurboConfig.MinMultiplier} - {BoatTurboConfig.MaxMultiplier})", CommandStatus.Error);

            newSpeed = Mathf.Clamp(newSpeed, BoatTurboConfig.MinMultiplier, BoatTurboConfig.MaxMultiplier);
            BoatTurboConfig.GlobalMultiplier = newSpeed;

            return $"[BoatTurbo] Global boat speed set to x{newSpeed.ToString("0.##", CultureInfo.InvariantCulture)}";
        }

        public string GetDescription() => $"Use /boatspeed X to change the global boat speed multiplier ({BoatTurboConfig.MinMultiplier} - {BoatTurboConfig.MaxMultiplier}).";
        public string[] GetTriggerNames() => new[] { "boatspeed" };
    }

    public class BoatSpeedGetCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            return $"[BoatTurbo] Current global boat speed: x{BoatTurboConfig.GlobalMultiplier.ToString("0.##", CultureInfo.InvariantCulture)}";
        }

        public string GetDescription() => "Use /boatspeedget to show the current global boat speed multiplier.";
        public string[] GetTriggerNames() => new[] { "boatspeedget" };
    }

    public class BoatSpeedResetCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            if (!BoatTurboMod.CanModifyOptions)
                return new CommandOutput("[BoatTurbo] Only the host or local player can reset the boat speed.", CommandStatus.Error);

            BoatTurboConfig.GlobalMultiplier = BoatTurboConfig.DefaultMultiplier;

            return $"[BoatTurbo] Global boat speed reset to x{BoatTurboConfig.DefaultMultiplier.ToString("0.##", CultureInfo.InvariantCulture)}";
        }

        public string GetDescription() => "Use /boatspeedreset to reset the global boat speed to default (x5.0).";
        public string[] GetTriggerNames() => new[] { "boatspeedreset" };
    }
}