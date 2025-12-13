using HarmonyLib;
using REPX.Data;
using REPX.Reflection.Game.Player;

namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PlayerVoiceChat))]
internal class PlayerVoiceChatPatch
{
    [HarmonyPatch("Update")]
    [HarmonyPrefix]
    private static void Update_Prefix(PlayerVoiceChat __instance)
    {
        if (SemiFunc.RunIsLobbyMenu()) return;

        bool inLobbyMixer = __instance.inLobbyMixer_Get();
        bool isDead = PlayerController.instance.playerAvatarScript.deadSet_Get();

        if (Settings.Instance.SettingsData.b_HearEveryone || CheatGUI.Instance._hasFakeDisconnect)
        {
            if (!isDead && !inLobbyMixer)
            {
                __instance.inLobbyMixer_Set(true);
            }

            return;
        }

        if (!isDead && inLobbyMixer)
        {
            __instance.inLobbyMixer_Set(false);
        }
    }
}
