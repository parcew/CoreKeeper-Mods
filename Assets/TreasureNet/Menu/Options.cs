using System;
using System.Text;
using Newtonsoft.Json;
using PugMod;
using UnityEngine;

namespace TreasureNet.Menu
{
    public class Options
    {
        public static Options Instance { get; private set; } = new();

        private const string FilePath = TreasureNetMod.InternalName + "/Options.json";
        private const int CurrentVersion = 0;
        private const float AutosaveInterval = 10f;

        public bool EnableFish
        {
            get => _data.EnableFish;
            set
            {
                if (!TreasureNetMod.CanModifyOptions) return;
                if (_data.EnableFish == value) return;
                _data.EnableFish = value;
                _isDirty = true;
            }
        }

        public bool EnableNormalLoot
        {
            get => _data.EnableNormalLoot;
            set
            {
                if (!TreasureNetMod.CanModifyOptions) return;
                if (_data.EnableNormalLoot == value) return;
                _data.EnableNormalLoot = value;
                _isDirty = true;
            }
        }

        public bool EnableKelp
        {
            get => _data.EnableKelp;
            set
            {
                if (!TreasureNetMod.CanModifyOptions) return;
                if (_data.EnableKelp == value) return;
                _data.EnableKelp = value;
                _isDirty = true;
            }
        }

        public bool EnableTreasure
        {
            get => _data.EnableTreasure;
            set
            {
                if (!TreasureNetMod.CanModifyOptions) return;
                if (_data.EnableTreasure == value) return;
                _data.EnableTreasure = value;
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
            if (TreasureNetMod.IsDedicatedServer)
                return;

            MenuAdder.OnInit += () =>
            {
                var menu = MenuAdder.AddMenu(
                    (RadicalOptionsMenu)Manager.menu.optionsMenu, 19987, "TreasureNet/Header");
                menu.AddOptionFromPath(TreasureNetMod.AssetBundle,
                    $"Assets/{TreasureNetMod.InternalName}/Prefabs/MenuOptions.prefab");
            };

            if (TreasureNetMod.CanModifyOptions)
                Load();
            else
                SetData(new OptionsData());

            _hasInit = true;
        }

        public void Update()
        {
            if (!_hasInit) return;

            if (MenuAdder.EntryGameObject == null && Manager.menu != null && Manager.menu.optionsMenu != null)
            {
                var menu = MenuAdder.AddMenu(
                    (RadicalOptionsMenu)Manager.menu.optionsMenu, 19987, "TreasureNet/Header");
                menu.AddOptionFromPath(TreasureNetMod.AssetBundle,
                    $"Assets/{TreasureNetMod.InternalName}/Prefabs/MenuOptions.prefab");
            }

            MenuAdder.EntryGameObject?.SetActive(true);

            if (_isDirty && Time.unscaledTime > _lastSavedTime + AutosaveInterval)
                Save();
        }

        public void SetDefaults()
        {
            SetData(new OptionsData());
            if (TreasureNetMod.CanModifyOptions)
                Save();
        }

        public void Save()
        {
            if (!TreasureNetMod.CanModifyOptions) return;

            if (!API.ConfigFilesystem.DirectoryExists(TreasureNetMod.InternalName))
                API.ConfigFilesystem.CreateDirectory(TreasureNetMod.InternalName);

            try
            {
                var serializedData = JsonConvert.SerializeObject(_data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(serializedData));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.Log($"[{TreasureNetMod.Name}]: Error while saving options");
                Debug.LogException(ex);
            }
        }

        private void Load()
        {
            if (!TreasureNetMod.CanModifyOptions)
            {
                SetData(new OptionsData());
                return;
            }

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
                Debug.Log($"[{TreasureNetMod.Name}]: Error while loading options, using defaults");
                Debug.LogException(ex);
                SetDefaults();
            }
        }

        public void SetFromRpc(bool fish, bool normal, bool kelp, bool treasure)
        {
            _data.EnableFish = fish;
            _data.EnableNormalLoot = normal;
            _data.EnableKelp = kelp;
            _data.EnableTreasure = treasure;
            _isDirty = false;
        }

        private class OptionsData
        {
            public int Version { get; set; } = CurrentVersion;
            public bool EnableFish { get; set; } = true;
            public bool EnableNormalLoot { get; set; } = true;
            public bool EnableKelp { get; set; } = true;
            public bool EnableTreasure { get; set; } = true;
        }
    }
}