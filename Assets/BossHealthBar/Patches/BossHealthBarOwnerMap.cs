using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;
using BossHealthBar.Utilities;

namespace BossHealthBar.Patches
{
    public static class BossHealthBarOwnerMap
    {
        private static readonly Dictionary<HealthBar, EntityMonoBehaviour> _ownerMap =
            new Dictionary<HealthBar, EntityMonoBehaviour>();

        internal static IEnumerable<KeyValuePair<HealthBar, EntityMonoBehaviour>> Enumerate()
            => _ownerMap;

        public static bool TryGetOwner(HealthBar bar, out EntityMonoBehaviour owner)
            => _ownerMap.TryGetValue(bar, out owner);

        public static void Remove(HealthBar bar)
            => _ownerMap.Remove(bar);

        public static void ClearCache()
            => _ownerMap.Clear();

        public static void RegisterSpawned(Entity entity, EntityManager entityManager, GameObject graphicalObject)
        {
            if (graphicalObject == null) return;

            EntityMonoBehaviour mono = graphicalObject.GetComponent<EntityMonoBehaviour>();
            if (mono == null) mono = graphicalObject.GetComponentInChildren<EntityMonoBehaviour>(true);
            if (mono == null || mono.optionalHealthBar == null) return;

            _ownerMap[mono.optionalHealthBar] = mono;
            BossHealthBarPatch.EnsureBaseline(mono.optionalHealthBar);
        }

        public static void UnregisterDespawned(Entity entity, EntityManager entityManager, GameObject graphicalObject)
        {
            if (graphicalObject == null) return;

            EntityMonoBehaviour mono = graphicalObject.GetComponent<EntityMonoBehaviour>();
            if (mono == null) mono = graphicalObject.GetComponentInChildren<EntityMonoBehaviour>(true);
            if (mono == null || mono.optionalHealthBar == null) return;

            _ownerMap.Remove(mono.optionalHealthBar);
        }
    }
}