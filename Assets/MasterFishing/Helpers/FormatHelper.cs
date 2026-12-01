namespace MasterFishing.Helpers
{
    public static class FormatHelper
    {
        public static string FormatCount(long count)
        {
            if (count >= 1_000_000_000) return (count / 1_000_000_000d).ToString("0.#") + "B";
            if (count >= 1_000_000) return (count / 1_000_000d).ToString("0.#") + "M";
            if (count >= 1_000) return (count / 1_000d).ToString("0.#") + "K";

            return count.ToString();
        }

        public static string Localize(string keySuffix)
        {
            return PugText.ProcessText(
                $"{MasterFishingMod.InternalName}/{keySuffix}",
                null, true, false, false,
                PugTextStyle.Capitalization.normal, false, null
            );
        }

        public static TextManager.FontFace GetFontFaceForLanguage()
        {
            string lang = Manager.prefs.language;

            if (lang == "ja" || lang == "zh-CN" || lang == "zh-TW" || lang == "cn" || lang == "ko")
                return TextManager.FontFace.boldMedium;

            return TextManager.FontFace.thinSmall;
        }
    }
}