using HarmonyLib;
using REPX.Data;
using REPX.Reflection.Game.Objects;

namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector))]
internal class PhysGrabObjectImpactDetectorPatch
{
    [HarmonyPatch("Update")]
    [HarmonyPrefix]
    private static void Update_Prefix(PhysGrabObjectImpactDetector __instance)
    {
        if (Settings.Instance.SettingsData.b_IndestructibleObjects && __instance.isValuable)
        {
            __instance.indestructibleSpawnTimer_Set(0.1f);
            __instance.physGrabObject_Get()?.OverrideIndestructible();
        }
    }
}
