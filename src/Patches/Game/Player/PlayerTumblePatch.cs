using HarmonyLib;
using Photon.Pun;
using REPX.Data;
using REPX.Reflection.Game.Player;

namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PlayerTumble))]
internal class PlayerTumblePatch
{
    private static bool _byLocalPlayer;

    [HarmonyPatch(nameof(PlayerTumble.TumbleRequest))]
    [HarmonyPrefix]
    private static bool TumbleRequest_Prefix(PlayerTumble __instance, bool _isTumbling, bool _playerInput)
    {
        if (!__instance.playerAvatar.isLocal_Get())
            return true;

        if (Settings.Instance.SettingsData.b_NoTumble && !_playerInput)
            return false;

        _byLocalPlayer = true;

        return true;
    }

    [HarmonyPatch(nameof(PlayerTumble.TumbleSetRPC))]
    [HarmonyPrefix]
    private static bool TumbleSetRPC_Prefix(PlayerTumble __instance)
    {
        if (!__instance.playerAvatar.isLocal_Get())
            return true;

        if (Settings.Instance.SettingsData.b_NoTumble && !_byLocalPlayer)
        {
            if (SemiFunc.IsMultiplayer())
            {
                ReSyncTumbleState(__instance);
            }
            _byLocalPlayer = false;
            return false;
        }

        _byLocalPlayer = false;

        return true;
    }

    private static void ReSyncTumbleState(PlayerTumble __instance)
    {
        __instance.photonView_Get().RPC("TumbleSetRPC", RpcTarget.Others, false, true);
    }
}
