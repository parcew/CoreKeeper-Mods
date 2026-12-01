using System;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;

namespace BetterMinimap.Config
{
    public static class MinimapConfig
    {
        public const float MinZoom = 0.5f;
        public const float MaxZoom = 4f;
        public const float ZoomStep = 0.25f;

        public const int SizeCount = 3;
        public static readonly float[] SizeMultipliers = { 1f, 1.35f, 1.7f };

        private static readonly string FilePath = BetterMinimapMod.InternalName + "/MinimapConfig.json";
        private const float AutosaveInterval = 10f;

        private static Data _data = new Data();
        private static bool _isDirty;
        private static float _lastSavedTime;
        private static bool _initialized;

        public static int SizeIndex
        {
            get => _data.SizeIndex;
            set { if (_data.SizeIndex == value) return; _data.SizeIndex = value; _isDirty = true; }
        }

        public static float CurrentZoom
        {
            get => _data.CurrentZoom;
            set { if (Mathf.Approximately(_data.CurrentZoom, value)) return; _data.CurrentZoom = value; _isDirty = true; }
        }

        public static bool ShowCoordinates
        {
            get => _data.ShowCoordinates;
            set { if (_data.ShowCoordinates == value) return; _data.ShowCoordinates = value; _isDirty = true; }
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
            if (!API.ConfigFilesystem.DirectoryExists(BetterMinimapMod.InternalName))
                API.ConfigFilesystem.CreateDirectory(BetterMinimapMod.InternalName);

            try
            {
                string json = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(json));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{BetterMinimapMod.InternalName}] Error saving config: {ex}");
            }
        }

        private static void Load()
        {
            if (!API.ConfigFilesystem.FileExists(FilePath))
            {
                _data = new Data();
                return;
            }

            try
            {
                byte[] bytes = API.ConfigFilesystem.Read(FilePath);
                string json = Encoding.UTF8.GetString(bytes);
                var loaded = JsonConvert.DeserializeObject<Data>(json);
                _data = (loaded != null && loaded.Version == 1) ? loaded : new Data();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{BetterMinimapMod.InternalName}] Error loading config: {ex}");
                _data = new Data();
            }
        }

        [Serializable]
        private class Data
        {
            public int Version = 1;
            public int SizeIndex = 0;
            public float CurrentZoom = 1f;
            public bool ShowCoordinates = false;
        }
    }
}