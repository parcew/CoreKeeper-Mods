using UnityEngine;
using PugMod;

namespace RayOreDisintegrator
{
    public class RayOreDisintegratorMod : IMod
    {
        public const string Name = "Ray Ore Disintegrator";
        public const string Version = "1.0.2";

        public static bool InfiniteOreBoulders = false;

        private static readonly string[] DetectPatterns =
        {
            "facee00385984f25b52e12938702f4e3",
            "b074c5f9040141fab16fce19cf361a2b",
            "infinitebouldermod",
            "eternaloreboulders",
            "infiniteoreboulder",
            "infinite boulders",
            "infiniteore",
            "eternalore",
            "infiniteboulder",
            "eternalboulder",
            "eternaloreboulders"
        };

        public static readonly ObjectID[] OreBoulderIDs =
        {
            ObjectID.CopperOreBoulder,
            ObjectID.TinOreBoulder,
            ObjectID.IronOreBoulder,
            ObjectID.GoldOreBoulder,
            ObjectID.ScarletOreBoulder,
            ObjectID.OctarineOreBoulder,
            ObjectID.GalaxiteOreBoulder,
            ObjectID.SolariteOreBoulder,
            ObjectID.PandoriumOreBoulder,
            ObjectID.ReluciteOreBoulder
        };

        public static readonly ObjectID[] LaserWeaponIDs =
        {
            ObjectID.LaserDrillTool,
            ObjectID.LightningGun,
            ObjectID.LegendaryStaff
        };

        public static readonly ObjectID[] ManaRecoveryWeaponIDs =
        {
            ObjectID.LegendaryStaff
        };

        public void EarlyInit() => Debug.Log($"{Name} v{Version} loaded.");

        public void Init()
        {
            InfiniteOreBoulders = DetectInfiniteOreBoulderMod();
            Debug.Log($"InfiniteOreBoulders detected: {InfiniteOreBoulders}");
        }

        public void Shutdown() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }

        private static bool DetectInfiniteOreBoulderMod()
        {
            if (API.ModLoader == null)
                return false;

            foreach (LoadedMod mod in API.ModLoader.LoadedMods)
            {
                string text = (mod.Metadata.name + " " + mod.Metadata.guid).ToLowerInvariant();

                for (int i = 0; i < DetectPatterns.Length; i++)
                    if (text.Contains(DetectPatterns[i])) return true;
            }

            return false;
        }
    }
}