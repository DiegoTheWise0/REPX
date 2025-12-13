using REPX.Modules;
using Unity.VisualScripting;

namespace REPX.Helpers;

internal class MonoHelper
{
    internal static List<PhysGrabObject> CatchedPhysGrabObjects = [];

    internal static void Init()
    {
        CatchedPhysGrabObjects = [.. UnityEngine.Object.FindObjectsOfType<PhysGrabObject>(true)];
        foreach (var playerA in UnityEngine.Object.FindObjectsOfType<PlayerAvatar>(true))
        {
            playerA.AddComponent<ExtendedPlayerData>();
        }
    }

    internal static void Dispose()
    {
        CatchedPhysGrabObjects.Clear();
        foreach (var _extendedPlayerData in ExtendedPlayerData._extendedPlayerData.Values)
        {
            UnityEngine.Object.DestroyImmediate(_extendedPlayerData);
        }
        ExtendedPlayerData._extendedPlayerData.Clear();
    }
}
