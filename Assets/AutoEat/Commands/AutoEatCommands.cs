using UnityEngine;
using UnityEngine.Scripting;
using QFSW.QC;
using PugMod;

namespace AutoEat.Commands
{
    [CommandPrefix("autoeat/")]
    public static class AutoEatCommands
    {
        private const string EnabledKey = "AutoEat_Enabled";
        private const string ThresholdKey = "AutoEat_Threshold";
        private const int DefaultThreshold = 50;

        public static bool IsEnabled
        {
            get => PlayerPrefs.GetInt(EnabledKey, 1) == 1;
            set => PlayerPrefs.SetInt(EnabledKey, value ? 1 : 0);
        }

        public static int HungerThreshold
        {
            get => PlayerPrefs.GetInt(ThresholdKey, DefaultThreshold);
            set => PlayerPrefs.SetInt(ThresholdKey, Mathf.Clamp(value, 1, 100));
        }

        [Preserve]
        [CommandWithModSupport("on", "Activates AutoEat.", paramsInGlobalSuggestions: 0)]
        public static void TurnOn()
        {
            if (Manager.main.player == null)
            {
                Manager.menu.quantumConsole.LogToConsole("You must be in-game to use this command.");
                return;
            }

            IsEnabled = true;
            Manager.menu.quantumConsole.LogToConsole("AutoEat: ON");
        }

        [Preserve]
        [CommandWithModSupport("off", "Deactivates AutoEat.", paramsInGlobalSuggestions: 0)]
        public static void TurnOff()
        {
            if (Manager.main.player == null)
            {
                Manager.menu.quantumConsole.LogToConsole("You must be in-game to use this command.");
                return;
            }

            IsEnabled = false;
            Manager.menu.quantumConsole.LogToConsole("AutoEat: OFF");
        }

        [Preserve]
        [CommandWithModSupport("hunger", "Sets the hunger % at which AutoEat will eat (1-100).", paramsInGlobalSuggestions: 1)]
        public static void SetHunger(int value)
        {
            if (Manager.main.player == null)
            {
                Manager.menu.quantumConsole.LogToConsole("You must be in-game to use this command.");
                return;
            }

            HungerThreshold = value;
            Manager.menu.quantumConsole.LogToConsole($"AutoEat will eat when hunger ≤ {HungerThreshold}%");
        }
    }
}