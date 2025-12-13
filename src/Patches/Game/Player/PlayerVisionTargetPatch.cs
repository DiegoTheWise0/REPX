using HarmonyLib;
using REPX.Data;
using REPX.Reflection.Game.Player;
using UnityEngine;

namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PlayerVisionTarget))]
internal class PlayerVisionTargetPatch
{
    [HarmonyPatch("Update")]
    [HarmonyPrefix]
    private static bool Update_Prefix(PlayerVisionTarget __instance)
    {
        if (__instance.PlayerAvatar_Get().isLocal_Get())
        {
            if (Settings.Instance.SettingsData.b_Invulnerable)
            {
                __instance.TargetPosition_Set(-100000f);
                __instance.TargetRotation_Set(new Quaternion());
                __instance.VisionTransform.localPosition = new Vector3(0f, -100000f, 0f);
                __instance.VisionTransform.rotation = new Quaternion();

                return false;
            }
        }

        return true;
    }
}
