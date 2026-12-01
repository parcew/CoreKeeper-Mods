using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;

namespace MasterExp.Config
{
    public static class MasterExpConfig
    {
        public static bool IsInitialized { get; private set; }
        private static readonly string FilePath = MasterExpMod.InternalName + "/MasterExpConfig.json";
        private const int CurrentVersion = 1;
        private const float AutosaveInterval = 10f;

        private static ConfigData _data = new ConfigData();
        private static bool _isDirty;
        private static float _lastSavedTime;

        public static event Action OnConfigChanged;

        public static bool GlobalToggle
        {
            get => _data.GlobalToggle;
            set
            {
                if (_data.GlobalToggle == value) return;
                _data.GlobalToggle = value;
                _isDirty = true;
                OnConfigChanged?.Invoke();
            }
        }

        public static float Multiplier
        {
            get => _data.Multiplier;
            set
            {
                float clamped = Mathf.Clamp(value, 2f, 20f);
                if (Mathf.Approximately(_data.Multiplier, clamped)) return;
                _data.Multiplier = clamped;
                _isDirty = true;
                OnConfigChanged?.Invoke();
            }
        }

        public static Dictionary<SkillID, bool> IndividualToggles => _data.IndividualToggles;
        public static Dictionary<SkillID, float> IndividualMultipliers => _data.IndividualMultipliers;

        public static bool IsSkillEnabled(SkillID skill)
        {
            if (GlobalToggle) return true;
            return _data.IndividualToggles.TryGetValue(skill, out bool enabled) && enabled;
        }

        public static float GetMultiplierForSkill(SkillID skill)
        {
            if (GlobalToggle)
                return Multiplier;
            return _data.IndividualMultipliers.TryGetValue(skill, out float mult) ? mult : 2f;
        }

        public static void SetIndividualToggle(SkillID skill, bool enabled)
        {
            if (_data.IndividualToggles.TryGetValue(skill, out bool current) && current == enabled) return;
            _data.IndividualToggles[skill] = enabled;
            _isDirty = true;
            OnConfigChanged?.Invoke();
        }

        public static void SetIndividualMultiplier(SkillID skill, float value)
        {
            float clamped = Mathf.Clamp(value, 2f, 20f);
            if (_data.IndividualMultipliers.TryGetValue(skill, out float current) && Mathf.Approximately(current, clamped)) return;
            _data.IndividualMultipliers[skill] = clamped;
            _isDirty = true;
            OnConfigChanged?.Invoke();
        }

        public static void Initialize()
        {
            if (IsInitialized) return;
            Load();
            IsInitialized = true;
        }

        public static void Update()
        {
            if (_isDirty && Time.unscaledTime > _lastSavedTime + AutosaveInterval)
                Save();
        }

        public static void Save()
        {
            if (!API.ConfigFilesystem.DirectoryExists(MasterExpMod.InternalName))
                API.ConfigFilesystem.CreateDirectory(MasterExpMod.InternalName);

            try
            {
                string json = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(json));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{MasterExpMod.InternalName}] Error saving config: {ex}");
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
                if (loaded != null && loaded.Version == CurrentVersion)
                    _data = loaded;
                else
                    _data = new ConfigData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{MasterExpMod.InternalName}] Error loading config: {ex}");
                _data = new ConfigData();
            }
        }

        [Serializable]
        private class ConfigData
        {
            public int Version = CurrentVersion;
            public bool GlobalToggle = false;
            public float Multiplier = 2f;
            public Dictionary<SkillID, bool> IndividualToggles = new Dictionary<SkillID, bool>
            {
                { SkillID.Mining, false },
                { SkillID.Running, false },
                { SkillID.Melee, false },
                { SkillID.Vitality, false },
                { SkillID.Crafting, false },
                { SkillID.Range, false },
                { SkillID.Gardening, false },
                { SkillID.Fishing, false },
                { SkillID.Cooking, false },
                { SkillID.Magic, false },
                { SkillID.Summoning, false },
                { SkillID.Explosives, false }
            };
            public Dictionary<SkillID, float> IndividualMultipliers = new Dictionary<SkillID, float>
            {
                { SkillID.Mining, 2f },
                { SkillID.Running, 2f },
                { SkillID.Melee, 2f },
                { SkillID.Vitality, 2f },
                { SkillID.Crafting, 2f },
                { SkillID.Range, 2f },
                { SkillID.Gardening, 2f },
                { SkillID.Fishing, 2f },
                { SkillID.Cooking, 2f },
                { SkillID.Magic, 2f },
                { SkillID.Summoning, 2f },
                { SkillID.Explosives, 2f }
            };
        }
    }
}