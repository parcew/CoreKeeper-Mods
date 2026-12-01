using System;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;

namespace DrillFaster.Config
{
    public class DrillFasterConfig
    {
        public static DrillFasterConfig Instance { get; private set; } = new();

        private const string FilePath = "DrillFaster/Options.json";
        private const int CurrentVersion = 0;
        private const float AutosaveInterval = 5f;

        private ConfigData _data = new();
        private bool _isDirty;
        private float _lastSavedTime;

        public float SpeedMultiplier
        {
            get => _data.SpeedMultiplier;
            set
            {
                if (Math.Abs(_data.SpeedMultiplier - value) < 0.001f) return;
                _data.SpeedMultiplier = Mathf.Clamp(value, DrillFasterMod.MinMultiplier, DrillFasterMod.MaxMultiplier);
                _isDirty = true;
            }
        }

        public void Init()
        {
            if (Application.isBatchMode)
            {
                _data.SpeedMultiplier = 11f;
                return;
            }
            Load();
        }

        public void Update()
        {
            if (_isDirty && Time.unscaledTime > _lastSavedTime + AutosaveInterval)
                Save();
        }

        private void Save()
        {
            if (!DrillFasterMod.CanModifyOptions) return;

            if (!API.ConfigFilesystem.DirectoryExists("DrillFaster"))
                API.ConfigFilesystem.CreateDirectory("DrillFaster");

            try
            {
                var json = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(json));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.Log($"[DrillFaster] Error saving options: {ex.Message}");
            }
        }

        private void Load()
        {
            if (!API.ConfigFilesystem.FileExists(FilePath))
            {
                _data = new ConfigData();
                return;
            }

            try
            {
                var json = Encoding.UTF8.GetString(API.ConfigFilesystem.Read(FilePath));
                var loaded = JsonConvert.DeserializeObject<ConfigData>(json);
                _data = (loaded?.Version == CurrentVersion) ? loaded : new ConfigData();
            }
            catch (Exception ex)
            {
                Debug.Log($"[DrillFaster] Error loading options: {ex.Message}");
                _data = new ConfigData();
            }
        }

        private class ConfigData
        {
            public int Version { get; set; } = CurrentVersion;
            public float SpeedMultiplier { get; set; } = 11f;
        }
    }
}