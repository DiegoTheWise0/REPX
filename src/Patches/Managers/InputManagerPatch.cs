using HarmonyLib;
using REPX.Data;

namespace REPX.Patches.UI;

[HarmonyPatch(typeof(InputManager))]
internal class InputManagerPatch
{
    [HarmonyPatch(nameof(InputManager.KeyHold))]
    [HarmonyPrefix]
    private static bool KeyHold_Prefix(InputKey key)
    {
        return CheckKey(key);
    }

    [HarmonyPatch(nameof(InputManager.KeyDown))]
    [HarmonyPrefix]
    private static bool KeyDown_Prefix(InputKey key)
    {
        return CheckKey(key);
    }

    [HarmonyPatch(nameof(InputManager.KeyUp))]
    [HarmonyPrefix]
    private static bool KeyUp_Prefix(InputKey key)
    {
        return CheckKey(key);
    }

    [HarmonyPatch(nameof(InputManager.GetMovement))]
    [HarmonyPrefix]
    private static bool GetMovement_Prefix()
    {
        return CheckMovement();
    }

    [HarmonyPatch(nameof(InputManager.GetMovementY))]
    [HarmonyPrefix]
    private static bool GetMovementY_Prefix()
    {
        return CheckMovement();
    }

    [HarmonyPatch(nameof(InputManager.GetMovementX))]
    [HarmonyPrefix]
    private static bool GetMovementX_Prefix()
    {
        return CheckMovement();
    }

    [HarmonyPatch(nameof(InputManager.GetMouseX))]
    [HarmonyPrefix]
    private static bool GetMouseX_Prefix()
    {
        return CheckMouseMovement();
    }

    [HarmonyPatch(nameof(InputManager.GetMouseY))]
    [HarmonyPrefix]
    private static bool GetMouseY_Prefix()
    {
        return CheckMouseMovement();
    }

    private static bool CheckKey(InputKey key)
    {
        if (Settings.Instance.b_IsMenuOpen)
        {
            if (key is InputKey.Grab or InputKey.Interact)
            {
                return false;
            }

            if (Settings.Instance.SettingsData.b_IgnoreChat && key is InputKey.Chat or InputKey.ChatDelete or InputKey.Confirm)
            {
                return false;
            }

            if (Settings.Instance.SettingsData.b_IgnoreMovement && key is InputKey.Jump or InputKey.Crouch or InputKey.Tumble or InputKey.Movement)
            {
                return false;
            }

            if (key is InputKey.SpectateNext or InputKey.SpectatePrevious)
            {
                return false;
            }
        }

        return true;
    }

    private static bool CheckMovement()
    {
        if (Settings.Instance.b_IsMenuOpen)
        {
            if (Settings.Instance.SettingsData.b_IgnoreMovement)
            {
                return false;
            }
        }

        return true;
    }

    private static bool CheckMouseMovement()
    {
        if (Settings.Instance.b_IsMenuOpen)
        {
            if (Settings.Instance.SettingsData.b_IgnoreMouseMovement)
            {
                return false;
            }
        }

        return true;
    }
}
