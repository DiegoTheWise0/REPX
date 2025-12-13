using HarmonyLib;
using REPX.Data;
using REPX.Reflection.Game.Player;

namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PlayerController))]
internal class PlayerControllerPatch
{
    [HarmonyPatch(nameof(PlayerController_.Start))]
    [HarmonyPostfix]
    private static void Start_Postfix(PlayerController __instance)
    {
        if (__instance.playerAvatarScript.isLocal_Get())
        {
            if (Settings.Instance.SettingsData.b_NoCollision)
            {
                __instance.PlayerCollision.gameObject.layer = 13; // CollisionCheck Layer
            }
        }
    }

    [HarmonyPatch(nameof(PlayerController_.FixedUpdate))]
    [HarmonyPrefix]
    private static void FixedUpdate_Prefix(PlayerController __instance)
    {
        if (Settings.Instance.SettingsData.b_InfiniteStamina && __instance.EnergyCurrent <= 1f)
        {
            __instance.EnergyCurrent = 1f;
        }
    }

    [HarmonyPatch(nameof(PlayerController.ForceImpulse))]
    [HarmonyPrefix]
    private static bool ForceImpulse_Prefix()
    {
        if (Settings.Instance.SettingsData.b_AntiKnockBack)
        {
            return false;
        }

        return true;
    }
}
