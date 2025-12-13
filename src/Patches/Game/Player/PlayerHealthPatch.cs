using HarmonyLib;
using REPX.Data;
using REPX.Reflection.Game.Player;
namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PlayerHealth))]
internal class PlayerHealthPatch
{
    [HarmonyPatch(nameof(PlayerHealth.Death))]
    [HarmonyPrefix]
    private static bool Death_Prefix(PlayerHealth __instance)
    {
        if (Settings.Instance.SettingsData.b_GodMode && __instance.playerAvatar_Get().isLocal_Get())
        {
            return false;
        }

        return true;
    }

    [HarmonyPatch(nameof(PlayerHealth.Hurt))]
    [HarmonyPrefix]
    private static bool Hurt_Prefix(PlayerHealth __instance)
    {
        if (Settings.Instance.SettingsData.b_GodMode && __instance.playerAvatar_Get().isLocal_Get())
        {
            return false;
        }

        return true;
    }
}
