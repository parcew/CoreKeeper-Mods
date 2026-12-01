using System.Linq;
using UnityEngine;
using CoreLib;
using CoreLib.Submodule.Command;
using PugMod;
using DrillFaster.Config;

namespace DrillFaster
{
    public class DrillFasterMod : IMod
    {
        public const string Name = "Drill Faster";
        public const string Version = "1.0.2r1";
        public const float MinMultiplier = 0.1f;
        public const float MaxMultiplier = 2000f;

        private LoadedMod modInfo;

        public static bool IsDedicatedServer => Application.isBatchMode;
        public static bool IsHost => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld != null;
        public static bool IsClient => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld == null;
        public static bool CanModifyOptions => IsHost || (!IsDedicatedServer && !IsClient);

        public void EarlyInit()
        {
            DrillFasterConfig.Instance.Init();

            modInfo = GetModInfo(this);
            if (modInfo == null)
            {
                Debug.Log($"[{Name}]: Failed to load {Name}: mod metadata not found!");
                return;
            }

            CoreLibMod.LoadSubmodule(typeof(CommandModule));
            CommandModule.AddCommands(modInfo.ModId, Name);

            Debug.Log($"{Name} {Version} loaded.");
        }

        public void Init() { }
        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }

        public void Update() => DrillFasterConfig.Instance.Update();

        public static LoadedMod GetModInfo(IMod mod)
        {
            return API.ModLoader.LoadedMods.FirstOrDefault(modInfo => modInfo.Handlers.Contains(mod));
        }
    }
}