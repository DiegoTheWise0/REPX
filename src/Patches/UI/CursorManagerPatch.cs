using HarmonyLib;
using REPX.Reflection.Game.Manager;
using UnityEngine;

namespace REPX.Patches.UI;

[HarmonyPatch(typeof(CursorManager))]
internal class CursorManagerPatch
{
    [HarmonyPatch("Update")]
    [HarmonyPrefix]
    private static bool Update_Prefix(CursorManager __instance)
    {
        float unlockTimer = __instance.unlockTimer_Get();

        if (unlockTimer > 0f)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            __instance.unlockTimer_Set(unlockTimer - Time.deltaTime);
            return false;
        }
        if (unlockTimer != -1234f)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            __instance.unlockTimer_Set(-1234f);
        }
        return false;
    }

    [HarmonyPatch(nameof(CursorManager.Unlock))]
    [HarmonyPrefix]
    private static bool Unlock_Prefix(CursorManager __instance, float _time)
    {
        Cursor.lockState = CursorLockMode.None;
        __instance.unlockTimer_Set(_time);
        return false;
    }
}
