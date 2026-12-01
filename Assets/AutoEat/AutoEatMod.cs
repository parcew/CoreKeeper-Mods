using UnityEngine;
using PugMod;

namespace AutoEat
{
    public class AutoEatMod : IMod
    {
        public const string Name = "Auto Eat";
        public const string Version = "1.0.0";

        public void EarlyInit() 
        { 
            Manager.enableConsole = true;
            Debug.Log($"{Name} {Version} loaded.");
        }

        public void Init() { }
        public void ModObjectLoaded(Object obj) { }
        public void Update() { }
        public void Shutdown() { }
    }
}