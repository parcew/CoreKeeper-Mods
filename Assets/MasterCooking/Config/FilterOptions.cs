using System;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;

namespace MasterCooking.Config
{
    public static class FilterOptions
    {
        private static readonly string FilePath = MasterCookingMod.InternalName + "/FilterOptions.json";
        private const int CurrentVersion = 1;
        private const float AutosaveInterval = 10f;

        private static FilterData _data = new FilterData();
        private static bool _isDirty;
        private static float _lastSavedTime;
        private static bool _initialized;

        public static bool OnlyUndiscovered
        {
            get => _data.OnlyUndiscovered;
            set
            {
                if (_data.OnlyUndiscovered == value) return;
                _data.OnlyUndiscovered = value;
                _isDirty = true;
            }
        }

        public static bool OnlyCraftable
        {
            get => _data.OnlyCraftable;
            set
            {
                if (_data.OnlyCraftable == value) return;
                _data.OnlyCraftable = value;
                _isDirty = true;
            }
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
                Debug.LogError($"[{MasterCookingMod.InternalName}] Error saving filter options: {ex}");
            }
        }

        private static void Load()
        {
            if (!API.ConfigFilesystem.FileExists(FilePath))
            {
                _data = new FilterData();
                return;
            }

            try
            {
                byte[] bytes = API.ConfigFilesystem.Read(FilePath);
                string json = Encoding.UTF8.GetString(bytes);
                var loaded = JsonConvert.DeserializeObject<FilterData>(json);
                if (loaded != null && loaded.Version == CurrentVersion)
                    _data = loaded;
                else
                    _data = new FilterData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{MasterCookingMod.InternalName}] Error loading filter options: {ex}");
                _data = new FilterData();
            }
        }

        [Serializable]
        private class FilterData
        {
            public int Version { get; set; } = CurrentVersion;
            public bool OnlyUndiscovered { get; set; } = false;
            public bool OnlyCraftable { get; set; } = false;
        }
    }
}