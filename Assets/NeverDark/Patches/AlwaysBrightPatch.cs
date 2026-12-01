using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;
using Pug.RP;

namespace NeverDark.Patches
{
    [HarmonyPatch(typeof(IndirectLightRenderFeature), "Execute")]
    public static class AlwaysBrightPatch
    {
        public static bool Enabled = true;

        static void Postfix(IndirectLightRenderFeature __instance, PugRPContext context, CommandBuffer cmd)
        {
            if (!Enabled || NeverDarkMod.AddWhiteMaterial == null) return;

            RenderTexture original = __instance.irradiance;
            if (original == null) return;

            if (NeverDarkMod.AdditiveRT == null ||
                NeverDarkMod.AdditiveRT.width != original.width ||
                NeverDarkMod.AdditiveRT.height != original.height)
            {
                if (NeverDarkMod.AdditiveRT != null)
                    NeverDarkMod.AdditiveRT.Release();

                NeverDarkMod.AdditiveRT = new RenderTexture(original.descriptor);
                NeverDarkMod.AdditiveRT.Create();
            }

            cmd.Blit(original, NeverDarkMod.AdditiveRT, NeverDarkMod.AddWhiteMaterial);

            int id = Shader.PropertyToID("_IndirectIrradiance");
            cmd.SetGlobalTexture(id, NeverDarkMod.AdditiveRT);
        }
    }
}