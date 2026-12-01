using HarmonyLib;
using Pug.Sprite;

[HarmonyPatch(typeof(SpriteObject), "OnEnable")]
public static class SpriteObjectOnEnableFix
{
    static bool Prefix(SpriteObject __instance)
    {
        var skin = __instance.currentSkin;
        if (skin != null && skin.targetAsset != __instance.asset)
        {
            __instance.skinRef = default(DataBlockAddress);
        }
        return true;
    }
}