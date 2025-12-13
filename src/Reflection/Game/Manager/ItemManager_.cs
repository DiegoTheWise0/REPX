using REPX.Extensions;
using System.Collections;

namespace REPX.Reflection.Game.Manager;

public static class ItemManager_
{
    public static void Awake(this ItemManager itemmanager)
        => itemmanager.InvokeMethod(nameof(Awake));

    public static void Start(this ItemManager itemmanager)
        => itemmanager.InvokeMethod(nameof(Start));

    public static IEnumerator TurnOffIconLights(this ItemManager itemmanager)
        => itemmanager.GetCoroutine(nameof(TurnOffIconLights));

    public static void GetPurchasedItems(this ItemManager itemmanager)
        => itemmanager.InvokeMethod(nameof(GetPurchasedItems));

    public static bool firstIcon_Get(this ItemManager itemmanager)
        => itemmanager.GetField<bool>("firstIcon");
    public static void firstIcon_Set(this ItemManager itemmanager, bool value)
        => itemmanager.SetField("firstIcon", value);

}
