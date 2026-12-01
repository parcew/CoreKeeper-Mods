using System;
using System.Text;
using Newtonsoft.Json;
using PugMod;
using UnityEngine;

namespace MasterFishing.Menu
{
    public class Options
    {
        public static Options Instance { get; private set; } = new();

        private const string FilePath = MasterFishingMod.InternalName + "/Options.json";
        private const int CurrentVersion = 0;
        private const float AutosaveInterval = 10f;

        public bool EnableBonusXP
        {
            get => _data.EnableBonusXP;
            set
            {
                if (_data.EnableBonusXP == value) return;
                _data.EnableBonusXP = value;
                _isDirty = true;
            }
        }

        public bool EnableCombo
        {
            get => _data.EnableCombo;
            set
            {
                if (_data.EnableCombo == value) return;
                _data.EnableCombo = value;
                _isDirty = true;
            }
        }

        public bool EnableExtraLoot
        {
            get => _data.EnableExtraLoot;
            set
            {
                if (_data.EnableExtraLoot == value) return;
                _data.EnableExtraLoot = value;
                _isDirty = true;
            }
        }

        private OptionsData _data = new OptionsData();
        private bool _hasInit;
        private bool _isDirty;
        private float _lastSavedTime;

        private void SetData(OptionsData data)
        {
            _data = data ?? new OptionsData();
            _isDirty = false;
        }

        public void Init()
        {
            MenuAdder.OnInit += () =>
            {
                var menu = MenuAdder.AddMenu(
                    (RadicalOptionsMenu)Manager.menu.optionsMenu, 19988, "MasterFishing/Header");
                menu.AddOptionFromPath(MasterFishingMod.AssetBundle,
                    $"Assets/{MasterFishingMod.InternalName}/UI/MenuOptions.prefab");
            };

            Load();
            _hasInit = true;
        }

        public void Update()
        {
            if (!_hasInit) return;

            if (MenuAdder.EntryGameObject == null && Manager.menu != null && Manager.menu.optionsMenu != null)
            {
                var menu = MenuAdder.AddMenu(
                    (RadicalOptionsMenu)Manager.menu.optionsMenu, 19988, "MasterFishing/Header");
                menu.AddOptionFromPath(MasterFishingMod.AssetBundle,
                    $"Assets/{MasterFishingMod.InternalName}/UI/MenuOptions.prefab");
            }

            MenuAdder.EntryGameObject?.SetActive(true);

            if (_isDirty && Time.unscaledTime > _lastSavedTime + AutosaveInterval)
                Save();
        }

        public void SetDefaults()
        {
            SetData(new OptionsData());
            Save();
        }

        public void Save()
        {
            if (!API.ConfigFilesystem.DirectoryExists(MasterFishingMod.InternalName))
                API.ConfigFilesystem.CreateDirectory(MasterFishingMod.InternalName);

            try
            {
                var serializedData = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(serializedData));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.Log($"[{MasterFishingMod.Name}]: Error while saving options");
                Debug.LogException(ex);
            }
        }

        private void Load()
        {
            if (!API.ConfigFilesystem.FileExists(FilePath))
            {
                SetDefaults();
                return;
            }

            try
            {
                var json = Encoding.UTF8.GetString(API.ConfigFilesystem.Read(FilePath));
                var deserializedData = JsonConvert.DeserializeObject<OptionsData>(json);

                if (deserializedData == null || deserializedData.Version != CurrentVersion)
                {
                    SetDefaults();
                    return;
                }

                SetData(deserializedData);
            }
            catch (Exception ex)
            {
                Debug.Log($"[{MasterFishingMod.Name}]: Error while loading options, using defaults");
                Debug.LogException(ex);
                SetDefaults();
            }
        }

        private class OptionsData
        {
            public int Version { get; set; } = CurrentVersion;
            public bool EnableBonusXP { get; set; } = true;
            public bool EnableCombo { get; set; } = true;
            public bool EnableExtraLoot { get; set; } = true;
        }
    }
}