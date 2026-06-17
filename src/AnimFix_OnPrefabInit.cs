using HarmonyLib;

namespace FastInsulatedSelfSealingAirLock
{
    // Adds the "remote use" override animation to every Door on prefab init, so
    // the custom airlock plays the correct open/close animation set.
    [HarmonyPatch(typeof(Door), "OnPrefabInit")]
    internal class AnimFix_OnPrefabInit
    {
        private static void Postfix(ref Door __instance)
        {
            __instance.overrideAnims = new KAnimFile[]
            {
                Assets.GetAnim("anim_use_remote_kanim")
            };
        }
    }
}
