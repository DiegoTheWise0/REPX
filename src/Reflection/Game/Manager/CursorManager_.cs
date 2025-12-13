using REPX.Extensions;

namespace REPX.Reflection.Game.Manager;

public static class CursorManager_
{
    public static void Awake(this CursorManager cursormanager)
        => cursormanager.InvokeMethod(nameof(Awake));

    public static void Update(this CursorManager cursormanager)
        => cursormanager.InvokeMethod(nameof(Update));

    public static float unlockTimer_Get(this CursorManager cursormanager)
        => cursormanager.GetField<float>("unlockTimer");
    public static void unlockTimer_Set(this CursorManager cursormanager, float value)
        => cursormanager.SetField("unlockTimer", value);

}
