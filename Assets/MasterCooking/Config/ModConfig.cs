using System;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;

namespace MasterCooking.Config
{
    public static class ModConfig
    {
        private static readonly string FilePath = MasterCookingMod.InternalName + "/ModConfig.json";
        private const float AutosaveInterval = 10f;

        private static ConfigData _data = new ConfigData();
        private static bool _isDirty;
        private static float _lastSavedTime;
        private static bool _initialized;

        public static bool InstantCooking
        {
            get => _data.InstantCooking;
            set { if (_data.InstantCooking == value) return; _data.InstantCooking = value; _isDirty = true; }
        }

        public static bool HideRarityBorders
        {
            get => _data.HideRarityBorders;
            set { if (_data.HideRarityBorders == value) return; _data.HideRarityBorders = value; _isDirty = true; }
        }

        public static bool MaxCookingQuality
        {
            get => _data.MaxCookingQuality;
            set { if (_data.MaxCookingQuality == value) return; _data.MaxCookingQuality = value; _isDirty = true; }
        }

        public static bool InstantFood
        {
            get => _data.InstantFood;
            set { if (_data.InstantFood == value) return; _data.InstantFood = value; _isDirty = true; }
        }

        public static bool CookingExpMultiplier
        {
            get => _data.CookingExpMultiplier;
            set { if (_data.CookingExpMultiplier == value) return; _data.CookingExpMultiplier = value; _isDirty = true; }
        }

        public static bool UnlockAllRecipes
        {
            get => _data.UnlockAllRecipes;
            set { if (_data.UnlockAllRecipes == value) return; _data.UnlockAllRecipes = value; _isDirty = true; }
        }

        public static void Initialize()
        {
            if (_initialized) return;
            Load();
            _initialized = true;
        }

        public static void Update()
        {
            if (_isDirty && Time.unscaledTime > _lastSavedTime + AutosaveInterval)
                Save();
        }

        public static void Save()
        {
            if (!API.ConfigFilesystem.DirectoryExists(MasterCookingMod.InternalName))
                API.ConfigFilesystem.CreateDirectory(MasterCookingMod.InternalName);

            try
            {
                string json = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(json));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{MasterCookingMod.InternalName}] Error saving config: {ex}");
            }
        }

        private static void Load()
        {
            if (!API.ConfigFilesystem.FileExists(FilePath))
            {
                _data = new ConfigData();
                return;
            }

            try
            {
                byte[] bytes = API.ConfigFilesystem.Read(FilePath);
                string json = Encoding.UTF8.GetString(bytes);
                var loaded = JsonConvert.DeserializeObject<ConfigData>(json);
                if (loaded != null && loaded.Version == 1)
                    _data = loaded;
                else
                    _data = new ConfigData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{MasterCookingMod.InternalName}] Error loading config: {ex}");
                _data = new ConfigData();
            }
        }

        [Serializable]
        private class ConfigData
        {
            public int Version = 1;
            public bool InstantCooking = false;
            public bool HideRarityBorders = false;
            public bool MaxCookingQuality = false;
            public bool InstantFood = false;
            public bool CookingExpMultiplier = false;
            public bool UnlockAllRecipes = false;
        }
    }
}