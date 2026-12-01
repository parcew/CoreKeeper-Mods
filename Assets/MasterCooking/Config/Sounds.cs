using UnityEngine;

namespace MasterCooking.Config
{
    public static class Sounds
    {
        public static void PlayOpen()
        {
            AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.6f, false, 1f, 0f);
        }

        public static void PlayClose()
        {
            AudioManager.SfxUI(SfxID.FIXME_menu_select, 0.6f, false, 1f, 0f);
        }

        public static void PlaySuccess(Vector3 position)
        {
            AudioManager.Sfx(SfxID.twitch, position, 0.7f, 0.55f, 0.1f, true);
        }

        public static void PlayFail(Vector3 position)
        {
            AudioManager.SfxUI(SfxID.menu_denied, 1.15f, false, 1.0f, 0.05f);
        }

        public static void PlayNavigation(Vector3 position)
        {
            AudioManager.Sfx(SfxTableID.inventorySFXCreativeModeCategory, position, 1.0f);
        }

        public static void PlayFavorite(Vector3 position)
        {
            AudioManager.Sfx(SfxTableID.inventorySFXSlotLock, position, 1.0f);
        }

        public static void PlayUnfavorite(Vector3 position)
        {
            AudioManager.Sfx(SfxTableID.inventorySFXSlotUnlock, position, 1.0f);
        }

        public static void PlayFilterEmpty(Vector3 position)
        {
            AudioManager.SfxUI(SfxID.menu_denied, 0.9f, false, 0.9f, 0.05f);
        }

        public static void PlayFilterToggle(Vector3 position)
        {
            AudioManager.Sfx(SfxTableID.inventorySFXInfoTab, position, 1.0f);
        }
    }
}