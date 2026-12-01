using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using PugMod;

namespace MasterCooking.Config
{
    public static class FavoritesManager
    {
        private static readonly string FilePath = MasterCookingMod.InternalName + "/Favorites.json";
        private const int CurrentVersion = 1;
        private const float AutosaveInterval = 5f;

        private static HashSet<FavoriteEntry> _favorites = new HashSet<FavoriteEntry>();
        private static bool _isDirty;
        private static float _lastSavedTime;
        private static bool _initialized;

        public static event Action OnFavoritesChanged;

        public static void Initialize()
        {
            if (_initialized) return;
            Load();
            _initialized = true;
        }

        public static bool IsFavorite(ObjectID objectID, int variation)
        {
            return _favorites.Contains(new FavoriteEntry(objectID, variation));
        }

        public static void ToggleFavorite(ObjectID objectID, int variation)
        {
            var entry = new FavoriteEntry(objectID, variation);
            if (_favorites.Contains(entry))
                _favorites.Remove(entry);
            else
                _favorites.Add(entry);

            _isDirty = true;
            OnFavoritesChanged?.Invoke();
        }

        public static List<DiscoveredObjectData> GetFavoriteRecipes()
        {
            var list = new List<DiscoveredObjectData>();
            foreach (var fav in _favorites)
            {
                list.Add(new DiscoveredObjectData
                {
                    objectID = fav.ObjectID,
                    variation = fav.Variation
                });
            }
            return list;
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
                var data = new FavoriteData
                {
                    Version = CurrentVersion,
                    Favorites = new List<FavoriteEntry>(_favorites)
                };
                string json = JsonConvert.SerializeObject(data);
                API.ConfigFilesystem.Write(FilePath, Encoding.UTF8.GetBytes(json));
                _isDirty = false;
                _lastSavedTime = Time.unscaledTime;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{MasterCookingMod.InternalName}] Error saving favorites: {ex}");
            }
        }

        private static void Load()
        {
            if (!API.ConfigFilesystem.FileExists(FilePath))
                return;

            try
            {
                byte[] bytes = API.ConfigFilesystem.Read(FilePath);
                string json = Encoding.UTF8.GetString(bytes);
                var loaded = JsonConvert.DeserializeObject<FavoriteData>(json);
                if (loaded?.Favorites != null && loaded.Version == CurrentVersion)
                    _favorites = new HashSet<FavoriteEntry>(loaded.Favorites);
                else
                    _favorites = new HashSet<FavoriteEntry>();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{MasterCookingMod.InternalName}] Error loading favorites: {ex}");
            }
        }

        [Serializable]
        public struct FavoriteEntry : IEquatable<FavoriteEntry>
        {
            public ObjectID ObjectID;
            public int Variation;

            public FavoriteEntry(ObjectID objectID, int variation)
            {
                ObjectID = objectID;
                Variation = variation;
            }

            public bool Equals(FavoriteEntry other) =>
                ObjectID == other.ObjectID && Variation == other.Variation;

            public override bool Equals(object obj) =>
                obj is FavoriteEntry other && Equals(other);

            public override int GetHashCode() =>
                HashCode.Combine(ObjectID, Variation);
        }

        [Serializable]
        private class FavoriteData
        {
            public int Version;
            public List<FavoriteEntry> Favorites = new List<FavoriteEntry>();
        }
    }
}