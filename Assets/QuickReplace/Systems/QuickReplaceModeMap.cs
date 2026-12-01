using System.Collections.Generic;
using Unity.Entities;

namespace QuickReplace.Systems
{
    public static class QuickReplaceModeMap
    {
        private static Dictionary<Entity, int> _modes = new Dictionary<Entity, int>();

        public static void SetMode(Entity playerEntity, int mode)
        {
            _modes[playerEntity] = mode;
        }

        public static int GetMode(Entity playerEntity)
        {
            return _modes.TryGetValue(playerEntity, out int mode) ? mode : 0;
        }

        public static void Clear()
        {
            _modes.Clear();
        }
    }
}