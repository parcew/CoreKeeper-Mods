using System.Globalization;
using CoreLib.Submodule.Command.Data;
using CoreLib.Submodule.Command.Interface;
using Unity.Entities;
using UnityEngine;
using DrillFaster.Config;

namespace DrillFaster.Commands
{
    public class DrillSpeedCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            if (!DrillFasterMod.CanModifyOptions)
                return new CommandOutput("[DrillFaster] Only the host can change the speed", CommandStatus.Error);

            if (parameters.Length < 1 ||
                !float.TryParse(parameters[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float newSpeed))
                return new CommandOutput($"[DrillFaster] Usage: /drillspeed X ({DrillFasterMod.MinMultiplier} - {DrillFasterMod.MaxMultiplier})", CommandStatus.Error);

            newSpeed = Mathf.Clamp(newSpeed, DrillFasterMod.MinMultiplier, DrillFasterMod.MaxMultiplier);
            DrillFasterConfig.Instance.SpeedMultiplier = newSpeed;

            return $"[DrillFaster] Speed set to x{newSpeed.ToString("0.##", CultureInfo.InvariantCulture)}";
        }

        public string GetDescription() => $"Use /drillspeed X to change drill speed on ore boulders ({DrillFasterMod.MinMultiplier} - {DrillFasterMod.MaxMultiplier}).";
        public string[] GetTriggerNames() => new[] { "drillspeed" };
    }
}