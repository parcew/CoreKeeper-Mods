using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;
using LootFilter.Systems;

namespace LootFilter.Config
{
    public static class FilterListConfig
    {
        private static readonly string FilePath = "LootFilter/FilterList.json";
        private const int CurrentVersion = 1;
        private const int VariationMultiplier = 100000;
        private const float AutosaveInterval = 10f;

        private static FilterData _data = new FilterData();
        private static bool _isDirty;
        private static float _lastSavedTime;
        private static bool _initialized;

        public static event Action OnListChanged;

        public static IEnumerable<int> BlockedIDs => _data.BlockedIDs;
        public static int Version { get; private set; }

        public static bool BlockAll
        {
            get => _data.BlockAll;
            set
            {
                if (_data.BlockAll == value) return;
                _data.BlockAll = value;
                _isDirty = true;
                LootFilterBlockSystem.BlockAll = value;
            }
        }

        public static bool FilterActive
        {
            get => _data.FilterActive;
            set
            {
                if (_data.FilterActive == value) return;
                _data.FilterActive = value;
                _isDirty = true;
                LootFilterBlockSystem.FilterActive = value;
            }
        }

        public static bool SpawnOnAltClick
        {
            get => _data.SpawnOnAltClick;
            set
            {
                if (_data.SpawnOnAltClick == value) return;
                _data.SpawnOnAltClick = value;
                _isDirty = true;
            }
        }

        public static int EncodeKey(int objectID, int variation)
        {
            return objectID * VariationMultiplier + variation;
        }

        public static void DecodeKey(int key, out int objectID, out int variation)
        {
            objectID = key / VariationMultiplier;
            variation = key % VariationMultiplier;
        }

        public static void Initialize()
        {
            if (_initialized) return;
            Load();
            _initialized = true;
        }

        public static bool IsBlocked(int objectID, int variation)
        {
            return _data.BlockedIDs.Contains(EncodeKey(objectID, variation));
        }

        public static void AddBlockedID(int objectID, int variation)
        {
            int key = EncodeKey(objectID, variation);
            if (_data.BlockedIDs.Add(key))
            {
                _isDirty = true;
                Version++;
                OnListChanged?.Invoke();
            }
        }

        public static void RemoveBlockedID(int objectID, int variation)
        {
            int key = EncodeKey(objectID, variation);
            if (_data.BlockedIDs.Remove(key))
            {
                _isDirty = true;
                Version++;
                OnListChanged?.Invoke();
            }
        }

        public static void ClearBlockedIDs()
        {
            _data.BlockedIDs.Clear();
            _isDirty = true;
            Version++;
            OnListChanged?.Invoke();
        }

        public static void Update()
        {
            if (_isDirty && Time.unscaledTime > _lastSavedTime + AutosaveInterval)
                Save();
        }

        public static void Save()
        {
            if (!API.ConfigFilesystem.DirectoryExists("LootFilter"))
                API.ConfigFilesystem.CreateDirectory("LootFilter");

            try
            {
                string json = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(json));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[LootFilter] Error saving filter list: {ex}");
            }
        }

        private static void Load()
        {
            if (!API.ConfigFilesystem.FileExists(FilePath))
            {
                _data = new FilterData();
            }
            else
            {
                try
                {
                    byte[] bytes = API.ConfigFilesystem.Read(FilePath);
                    string json = Encoding.UTF8.GetString(bytes);
                    var loaded = JsonConvert.DeserializeObject<FilterData>(json);
                    if (loaded != null && loaded.Version == CurrentVersion)
                    {
                        _data = loaded;
                        Version++;
                    }
                    else
                    {
                        _data = new FilterData();
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[LootFilter] Error loading filter list: {ex}");
                    _data = new FilterData();
                }
            }

            LootFilterBlockSystem.FilterActive = _data.FilterActive;
            LootFilterBlockSystem.BlockAll = _data.BlockAll;
        }

        [Serializable]
        private class FilterData
        {
            public int Version = CurrentVersion;
            public HashSet<int> BlockedIDs = new HashSet<int>();
            public bool BlockAll = false;
            public bool FilterActive = true;
            public bool SpawnOnAltClick = false;
        }
    }
}