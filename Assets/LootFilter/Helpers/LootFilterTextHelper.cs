using System.Text.RegularExpressions;
using PugMod;

namespace LootFilter.Helpers
{
    public static class LootFilterTextHelper
    {
        public static string TruncateText(string text, int maxLength = 22)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
                return text;
            return text.Substring(0, maxLength - 3) + "...";
        }

        public static string GetLocalizedItemName(ObjectID id)
        {
            string key = $"Items/{id}";
            string localized = API.Localization.GetLocalizedTerm(key);
            if (!string.IsNullOrEmpty(localized) && localized != key)
                return localized;

            if (API.Authoring.ObjectProperties.TryGetPropertyString(id, "name", out string name))
                return name;

            return id.ToString();
        }

        public static string FormatCategoryName(string pascalCase)
        {
            if (string.IsNullOrEmpty(pascalCase))
                return pascalCase;
            string withSpaces = Regex.Replace(pascalCase, "(\\B[A-Z])", " $1");
            withSpaces = Regex.Replace(withSpaces, "\\s+", " ").Trim();
            return withSpaces;
        }
    }
}