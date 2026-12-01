using System.Text.RegularExpressions;
using UnityEngine;
using PugMod;
using MasterCooking.Definitions;

namespace MasterCooking.Helpers
{
    public static class TextFormatHelper
    {
        public static string FormatSubCategoryName(string pascalCaseName)
        {
            if (string.IsNullOrEmpty(pascalCaseName))
                return pascalCaseName;

            string withSpaces = Regex.Replace(pascalCaseName, "(\\B[A-Z])", " $1");
            withSpaces = Regex.Replace(withSpaces, "(?<=[A-Za-z])(?=\\d)", " ");
            withSpaces = Regex.Replace(withSpaces, "\\s+", " ").Trim();
            return withSpaces;
        }

        public static string TruncateText(string text, int maxLength = 22)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
                return text;
            return text.Substring(0, maxLength - 3) + "...";
        }

        public static string FormatDuration(float seconds)
        {
            if (seconds <= 0 || float.IsInfinity(seconds))
                return "";

            int totalSec = Mathf.RoundToInt(seconds);
            int minutes = totalSec / 60;
            int secs = totalSec % 60;

            if (minutes > 0 && secs > 0)
                return $"{minutes}m {secs}s";
            if (minutes > 0)
                return $"{minutes}m";
            return $"{secs}s";
        }

        public static string FormatStatValue(float value)
        {
            if (Mathf.Abs(value % 1f) < 0.001f)
                return value.ToString("F0");
            return value.ToString("F1");
        }

        public static string GetLocalizedSubCategoryName(CookSubCategory sub)
        {
            string key = $"MasterCooking/{sub}";
            string localized = API.Localization.GetLocalizedTerm(key);

            if (string.IsNullOrEmpty(localized) || localized == key)
                return FormatSubCategoryName(sub.ToString());

            return localized;
        }

        public static string GetLocalizedTerm(string key, string fallback)
        {
            string localized = API.Localization.GetLocalizedTerm(key);
            if (string.IsNullOrEmpty(localized) || localized == key)
                return fallback;
            return localized;
        }
    }
}