using UnityEngine;
using GameModeSwitcher.Components;

namespace GameModeSwitcher.Managers
{
    public static class GameModeManager
    {
        public static void SetMode(WorldMode mode)
        {
            if (Manager.saves == null)
            {
                Debug.LogWarning($"[{GameModeSwitcherMod.Name}] SaveManager null.");
                return;
            }

            Manager.saves.SetWorldMode(mode);
            Manager.saves.WriteWorldInfo();

            var serverWorld = Manager.ecs?.ServerWorld;
            if (serverWorld == null) return;

            var em = serverWorld.EntityManager;
            var entity = em.CreateEntity();
            em.AddComponentData(entity, new GameModeChangeRequest { NewMode = mode });
        }

        public static WorldMode GetCurrentMode()
        {
            if (Manager.saves == null)
            {
                return WorldMode.Normal;
            }
            return Manager.saves.GetWorldMode();
        }
    }
}