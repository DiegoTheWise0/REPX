using HarmonyLib;
using REPX.Helpers;

namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PhysGrabObject))]
internal class PhysGrabObjectPatch
{
    [HarmonyPatch("Awake")]
    [HarmonyPostfix]
    private static void Awake_Postfix(PhysGrabObject __instance)
    {
        MonoHelper.CatchedPhysGrabObjects.Add(__instance);
    }

    [HarmonyPatch("OnDestroy")]
    [HarmonyPostfix]
    private static void OnDestroy_Postfix(PhysGrabObject __instance)
    {
        MonoHelper.CatchedPhysGrabObjects.Remove(__instance);
    }
}
