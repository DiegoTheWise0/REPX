using UnityEngine;

namespace REPX.Extensions;

internal static class MiscExtension
{
    internal static void Despawn(this PhysGrabObject grabObject) => grabObject.Teleport(new(0f, -10000f, 0f), new Quaternion());

}
