using REPX.Extensions;

namespace REPX.Reflection.Game.Manager;

public static class InputManager_
{
    public static void Awake(this InputManager inputmanager)
        => inputmanager.InvokeMethod(nameof(Awake));

    public static void Start(this InputManager inputmanager)
        => inputmanager.InvokeMethod(nameof(Start));

    public static void FixedUpdate(this InputManager inputmanager)
        => inputmanager.InvokeMethod(nameof(FixedUpdate));

    public static void InitializeInputs(this InputManager inputmanager)
        => inputmanager.InvokeMethod(nameof(InitializeInputs));

    public static void StoreDefaultBindings(this InputManager inputmanager)
        => inputmanager.InvokeMethod(nameof(StoreDefaultBindings));

    public static void ApplyLoadedKeyBindings(this InputManager inputmanager, KeyBindingSaveData saveData)
        => inputmanager.InvokeMethod(nameof(ApplyLoadedKeyBindings), saveData);

    public static void InputDisplayMouseStringGet(this InputManager inputmanager, string path)
        => inputmanager.InvokeMethod(nameof(InputDisplayMouseStringGet), path);

    public static float disableMovementTimer_Get(this InputManager inputmanager)
        => inputmanager.GetField<float>("disableMovementTimer");
    public static void disableMovementTimer_Set(this InputManager inputmanager, float value)
        => inputmanager.SetField("disableMovementTimer", value);

    public static float disableAimingTimer_Get(this InputManager inputmanager)
        => inputmanager.GetField<float>("disableAimingTimer");
    public static void disableAimingTimer_Set(this InputManager inputmanager, float value)
        => inputmanager.SetField("disableAimingTimer", value);

    public static float mouseSensitivity_Get(this InputManager inputmanager)
        => inputmanager.GetField<float>("mouseSensitivity");
    public static void mouseSensitivity_Set(this InputManager inputmanager, float value)
        => inputmanager.SetField("mouseSensitivity", value);

}
