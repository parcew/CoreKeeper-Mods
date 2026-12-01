using System;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;

namespace NeverDark.Config
{
    public class NeverDarkConfig
    {
        public static NeverDarkConfig Instance { get; private set; } = new();

        private const string FilePath = "Options.json";
        private const int CurrentVersion = 0;
        private const float AutosaveInterval = 5f;

        private ConfigData _data = new();
        private bool _isDirty;
        private float _lastSavedTime;

        public bool Enabled
        {
            get => _data.Enabled;
            set
            {
                if (_data.Enabled == value) return;
                _data.Enabled = value;
                _isDirty = true;
            }
        }

        public void Init()
        {
            Load();
        }

        public void Update()
        {
            if (_isDirty && Time.unscaledTime > _lastSavedTime + AutosaveInterval)
                Save();
        }

        public void Save()
        {
            string directory = NeverDarkMod.InternalName;
            if (!API.ConfigFilesystem.DirectoryExists(directory))
                API.ConfigFilesystem.CreateDirectory(directory);

            string fullPath = $"{directory}/{FilePath}";
            try
            {
                var json = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(fullPath, Encoding.UTF8.GetBytes(json));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.Log($"[{NeverDarkMod.InternalName}] Error saving options: {ex.Message}");
            }
        }

        private void Load()
        {
            string directory = NeverDarkMod.InternalName;
            string fullPath = $"{directory}/{FilePath}";
            if (!API.ConfigFilesystem.FileExists(fullPath))
            {
                _data = new ConfigData();
                return;
            }

            try
            {
                var json = Encoding.UTF8.GetString(API.ConfigFilesystem.Read(fullPath));
                var loaded = JsonConvert.DeserializeObject<ConfigData>(json);
                _data = (loaded?.Version == CurrentVersion) ? loaded : new ConfigData();
            }
            catch (Exception ex)
            {
                Debug.Log($"[{NeverDarkMod.InternalName}] Error loading options: {ex.Message}");
                _data = new ConfigData();
            }
        }

        private class ConfigData
        {
            public int Version { get; set; } = CurrentVersion;
            public bool Enabled { get; set; } = true;
        }
    }
}