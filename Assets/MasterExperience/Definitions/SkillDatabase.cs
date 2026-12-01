using System.Collections.Generic;
using System.Text.RegularExpressions;
using PugMod;

namespace MasterExp.Definitions
{
    public struct SkillInfo
    {
        public SkillID SkillID;
    }

    public static class MasterExpDatabase
    {
        public static readonly List<SkillInfo> AllSkills = new List<SkillInfo>
        {
            new SkillInfo { SkillID = SkillID.Mining },
            new SkillInfo { SkillID = SkillID.Running },
            new SkillInfo { SkillID = SkillID.Melee },
            new SkillInfo { SkillID = SkillID.Vitality },
            new SkillInfo { SkillID = SkillID.Crafting },
            new SkillInfo { SkillID = SkillID.Range },
            new SkillInfo { SkillID = SkillID.Gardening },
            new SkillInfo { SkillID = SkillID.Fishing },
            new SkillInfo { SkillID = SkillID.Cooking },
            new SkillInfo { SkillID = SkillID.Magic },
            new SkillInfo { SkillID = SkillID.Summoning },
            new SkillInfo { SkillID = SkillID.Explosives }
        };

        public static string GetSkillName(SkillID skill)
        {
            string key = $"Skills/{skill}";
            string localized = API.Localization.GetLocalizedTerm(key);
            if (!string.IsNullOrEmpty(localized) && localized != key)
                return localized;

            return Regex.Replace(skill.ToString(), "(\\B[A-Z])", " $1");
        }
    }
}