using System.Linq;
using PugMod;
using UnityEngine;
using TreasureNet.Menu;
using TreasureNet.Loot;
using TreasureNet.Systems;

namespace TreasureNet
{
    public class TreasureNetMod : IMod
    {
        public const string Name = "Treasure Net";
        public const string InternalName = "TreasureNet";
        public const string Version = "1.2.2";

        public static bool IsDedicatedServer => Application.isBatchMode;
        public static bool IsHost => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld != null;
        public static bool IsClientInGame => Manager.ecs?.ClientWorld != null && Manager.ecs?.ServerWorld == null;
        public static bool IsClientOnDedicatedServer => Manager.networking != null && Manager.networking.currentSessionIsDedicatedServer;
        public static bool IsInTitle => !IsHost && !IsClientInGame && !IsDedicatedServer;
        public static bool CanModifyOptions => IsHost || IsInTitle;
        public static bool IsMenuLocked => IsDedicatedServer || IsClientInGame;

        private static Options s_Options;
        private static bool s_LastFish;
        private static bool s_LastNormal;
        private static bool s_LastKelp;
        private static bool s_LastTreasure;
        private static bool s_WasClientInGame;

        internal static AssetBundle AssetBundle { get; private set; }

        public void EarlyInit()
        {
            var modInfo = API.ModLoader.LoadedMods.FirstOrDefault(m => m.Handlers.Contains(this));
            AssetBundle = modInfo!.AssetBundles[0];
            Debug.Log($"{Name} {Version} loaded.");
        }

        public void Init()
        {
            s_Options = Options.Instance;
            s_Options.Init();

            LootTableTreasure.Initialize();

            if (IsDedicatedServer)
            {
                ApplyOptions(true, true, true, true);
            }
            else if (IsHost)
            {
                CacheOptions();
                ApplyOptions(s_LastFish, s_LastNormal, s_LastKelp, s_LastTreasure);
            }

            s_WasClientInGame = IsClientInGame;
        }

        public void Update()
        {
            s_Options.Update();

            if (!s_WasClientInGame && IsClientInGame)
            {
                if (IsClientOnDedicatedServer)
                {
                    s_Options.SetFromRpc(true, true, true, true);
                    CacheOptions();
                }
            }
            s_WasClientInGame = IsClientInGame;

            SyncOptionsIfChanged();
        }

        public void Shutdown() => LootTableTreasure.Shutdown();

        public void ModObjectLoaded(Object obj) { }

        private static void SyncOptionsIfChanged()
        {
            if (!CanModifyOptions) return;

            if (s_Options.EnableFish == s_LastFish &&
                s_Options.EnableNormalLoot == s_LastNormal &&
                s_Options.EnableKelp == s_LastKelp &&
                s_Options.EnableTreasure == s_LastTreasure)
                return;

            CacheOptions();
            ApplyOptions(s_LastFish, s_LastNormal, s_LastKelp, s_LastTreasure);
        }

        private static void CacheOptions()
        {
            s_LastFish = s_Options.EnableFish;
            s_LastNormal = s_Options.EnableNormalLoot;
            s_LastKelp = s_Options.EnableKelp;
            s_LastTreasure = s_Options.EnableTreasure;
        }

        private static void ApplyOptions(bool fish, bool normal, bool kelp, bool treasure)
        {
            SettingsSyncSystem.EnableFish = fish;
            SettingsSyncSystem.EnableNormalLoot = normal;
            SettingsSyncSystem.EnableKelp = kelp;
            SettingsSyncSystem.EnableTreasure = treasure;
        }
    }
}