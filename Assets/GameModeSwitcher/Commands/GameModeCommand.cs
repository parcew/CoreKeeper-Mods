using Unity.Entities;
using Unity.Collections;
using CoreLib.Submodule.Command.Data;
using CoreLib.Submodule.Command.Interface;
using GameModeSwitcher.Managers;
using GameModeSwitcher.Components;

namespace GameModeSwitcher.Commands
{
    public class GameModeCommand : IServerCommandHandler
    {
        public CommandOutput Execute(string[] parameters, Entity sender)
        {
            if (!GameModeSwitcherMod.CanModifyOptions)
                return new CommandOutput($"[{GameModeSwitcherMod.Name}] Only the local host can change the game mode.", CommandStatus.Error);

            if (parameters == null || parameters.Length < 1)
            {
                WorldMode current = GameModeManager.GetCurrentMode();
                return $"[{GameModeSwitcherMod.Name}] Current game mode: {current}";
            }

            WorldMode newMode;
            switch (parameters[0].ToLowerInvariant())
            {
                case "creative":
                    newMode = WorldMode.Creative;
                    break;
                case "casual":
                    newMode = WorldMode.Casual;
                    break;
                case "normal":
                    newMode = WorldMode.Normal;
                    break;
                case "hard":
                    newMode = WorldMode.Hard;
                    break;
                default:
                    return new CommandOutput($"[{GameModeSwitcherMod.Name}] Unknown mode. Use creative, casual, normal or hard.", CommandStatus.Error);
            }

            GameModeManager.SetMode(newMode);

            if (!TryCreateRequest(newMode))
                return new CommandOutput($"[{GameModeSwitcherMod.Name}] Failed to create ECS request. Server world not available.", CommandStatus.Error);

            return $"[{GameModeSwitcherMod.Name}] Game mode set to {newMode}";
        }

        private bool TryCreateRequest(WorldMode newMode)
        {
            World serverWorld = Manager.ecs?.ServerWorld;
            if (serverWorld == null || !serverWorld.IsCreated)
                return false;

            EntityManager em = serverWorld.EntityManager;
            EntityQuery query = em.CreateEntityQuery(typeof(GameModeChangeRequest));

            if (query.CalculateEntityCount() == 0)
            {
                Entity singleton = em.CreateEntity(typeof(GameModeChangeRequest));
                em.SetComponentData(singleton, new GameModeChangeRequest { NewMode = newMode });
            }
            else
            {
                using (NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp))
                {
                    if (entities.Length > 0)
                    {
                        em.SetComponentData(entities[0], new GameModeChangeRequest { NewMode = newMode });
                    }
                }
            }

            return true;
        }

        public string GetDescription() => $"Use /gamemode to see current mode, or /gamemode <creative|casual|normal|hard> to change it.";
        public string[] GetTriggerNames() => new[] { "gamemode" };
    }
}