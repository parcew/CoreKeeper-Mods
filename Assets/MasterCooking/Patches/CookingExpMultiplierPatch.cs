using HarmonyLib;
using PlayerCommand;
using MasterCooking.Helpers;

namespace MasterCooking.Patches
{
    [HarmonyPatch(typeof(ClientSystem), "AddSkillValue")]
    public static class CookingExpMultiplierPatch
    {
        static void Prefix(SkillID skillID, ref int amount)
        {
            if (skillID == SkillID.Cooking && ConfigHelper.IsCookingExpMultiplierEnabled())
            {
                amount *= 2;
            }
        }
    }
}