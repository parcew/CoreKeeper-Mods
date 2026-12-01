using UnityEngine;
using MasterPet.Helpers;

namespace MasterPet.UI
{
    public class OpenMasterPetButton : UIelement
    {
        [SerializeField] private GameObject hoverObject;

        private static readonly Vector3 DefaultPosition = new Vector3(1.375f, -4.7f, -0.05f);
        private static readonly Vector3 ChinesePosition = new Vector3(1.375f, -5.065f, -0.05f);
        private static readonly Vector3 ThaiPosition = new Vector3(1.375f, -4.94f, -0.05f);
        private static readonly Vector3 JapanesePosition = new Vector3(1.375f, -4.94f, -0.05f);
        private static readonly Vector3 KoreanPosition = new Vector3(1.375f, -5.05f, -0.05f);

        public void Setup()
        {
            if (hoverObject == null)
            {
                Transform hoverChild = transform.Find("Hover");
                if (hoverChild != null)
                    hoverObject = hoverChild.gameObject;
            }
        }

        private void OnEnable()
        {
            UpdatePositionForLanguage();
        }

        private void UpdatePositionForLanguage()
        {
            transform.localPosition = GetPositionForLanguage(Manager.prefs.language);
        }

        private Vector3 GetPositionForLanguage(string language)
        {
            if (language == "zh-CN" || language == "zh-TW" || language == "cn")
                return ChinesePosition;

            if (language == "th")
                return ThaiPosition;

            if (language == "ja")
                return JapanesePosition;

            if (language == "ko")
                return KoreanPosition;

            return DefaultPosition;
        }

        public override void OnSelected()
        {
            if (hoverObject != null)
                hoverObject.SetActive(true);
        }

        public override void OnDeselected(bool playEffect = true)
        {
            if (hoverObject != null)
                hoverObject.SetActive(false);
        }

        public override void OnLeftClicked(bool mod1, bool mod2)
        {
            if (MasterPetMod.UIInstance == null) return;

            if (!MasterPetMod.UIInstance.activeSelf)
            {
                if (Manager.ui != null)
                    Manager.ui.TryHideAllInventoryAndCraftingUI(true);

                MasterPetSounds.PlayOpen();
                MasterPetMod.UIInstance.SetActive(true);
            }
        }
    }
}