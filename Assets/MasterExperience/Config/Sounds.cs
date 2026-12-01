using UnityEngine;

namespace MasterExp.Config
{
    public static class MasterExpSounds
    {
        public static void PlayOpen()
        {
            AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.6f, false, 1f, 0f);
        }

        public static void PlayClose()
        {
            AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.6f, false, 1f, 0f);
        }

        public static void PlayToggleOn()
        {
            AudioManager.Sfx(SfxTableID.inventorySFXSlotLock, Vector3.zero, 1.0f);
        }

        public static void PlayToggleOff()
        {
            AudioManager.SfxUI(SfxID.menu_denied, 0.9f, false, 0.9f, 0.05f);
        }

        public static void PlayNavigation()
        {
            AudioManager.Sfx(SfxTableID.inventorySFXCreativeModeCategory, Vector3.zero, 1.0f);
        }
    }
}