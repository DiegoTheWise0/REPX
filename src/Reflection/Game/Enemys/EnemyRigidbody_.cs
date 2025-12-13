using Photon.Pun;
using REPX.Extensions;
using UnityEngine;

namespace REPX.Reflection.Game.Enemys;

public static class EnemyRigidbody_
{
    public static void Awake(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.InvokeMethod(nameof(Awake));

    public static void Update(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.InvokeMethod(nameof(Update));

    public static void FixedUpdate(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.InvokeMethod(nameof(FixedUpdate));

    public static void OnCollisionStay(this EnemyRigidbody enemyrigidbody, Collision other)
        => enemyrigidbody.InvokeMethod(nameof(OnCollisionStay), other);

    public static void GrabReleaseRPC(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.InvokeMethod(nameof(GrabReleaseRPC));

    public static void GrabReleaseShake(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.InvokeMethod(nameof(GrabReleaseShake));

    public static void GrabbedSet(this EnemyRigidbody enemyrigidbody, bool _grabbed)
        => enemyrigidbody.InvokeMethod(nameof(GrabbedSet), _grabbed);

    public static void GrabbedSetRPC(this EnemyRigidbody enemyrigidbody, bool _grabbed)
        => enemyrigidbody.InvokeMethod(nameof(GrabbedSetRPC), _grabbed);

    public static PhysGrabObject physGrabObject_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PhysGrabObject>("physGrabObject");
    public static void physGrabObject_Set(this EnemyRigidbody enemyrigidbody, PhysGrabObject value)
        => enemyrigidbody.SetField("physGrabObject", value);

    public static PhysGrabObjectImpactDetector impactDetector_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PhysGrabObjectImpactDetector>("impactDetector");
    public static void impactDetector_Set(this EnemyRigidbody enemyrigidbody, PhysGrabObjectImpactDetector value)
        => enemyrigidbody.SetField("impactDetector", value);

    public static PhotonView photonView_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PhotonView>("photonView");
    public static void photonView_Set(this EnemyRigidbody enemyrigidbody, PhotonView value)
        => enemyrigidbody.SetField("photonView", value);

    public static Rigidbody rb_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Rigidbody>("rb");
    public static void rb_Set(this EnemyRigidbody enemyrigidbody, Rigidbody value)
        => enemyrigidbody.SetField("rb", value);

    public static Vector3 velocity_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("velocity");
    public static void velocity_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("velocity", value);

    public static float grabForceTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("grabForceTimer");
    public static void grabForceTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("grabForceTimer", value);

    public static float grabShakeReleaseTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("grabShakeReleaseTimer");
    public static void grabShakeReleaseTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("grabShakeReleaseTimer", value);

    public static float grabStrengthTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("grabStrengthTimer");
    public static void grabStrengthTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("grabStrengthTimer", value);

    public static float grabTimeMaxRandom_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("grabTimeMaxRandom");
    public static void grabTimeMaxRandom_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("grabTimeMaxRandom", value);

    public static float grabTimeCurrent_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("grabTimeCurrent");
    public static void grabTimeCurrent_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("grabTimeCurrent", value);

    public static bool grabbed_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<bool>("grabbed");
    public static void grabbed_Set(this EnemyRigidbody enemyrigidbody, bool value)
        => enemyrigidbody.SetField("grabbed", value);

    public static bool grabbedPrevious_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<bool>("grabbedPrevious");
    public static void grabbedPrevious_Set(this EnemyRigidbody enemyrigidbody, bool value)
        => enemyrigidbody.SetField("grabbedPrevious", value);

    public static float positionSpeed_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("positionSpeed");
    public static void positionSpeed_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("positionSpeed", value);

    public static float positionSpeedCurrent_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("positionSpeedCurrent");
    public static void positionSpeedCurrent_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("positionSpeedCurrent", value);

    public static float positionSpeedLerp_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("positionSpeedLerp");
    public static void positionSpeedLerp_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("positionSpeedLerp", value);

    public static float positionSpeedLerpCurrent_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("positionSpeedLerpCurrent");
    public static void positionSpeedLerpCurrent_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("positionSpeedLerpCurrent", value);

    public static Vector3 positionForce_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("positionForce");
    public static void positionForce_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("positionForce", value);

    public static float rotationSpeed_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("rotationSpeed");
    public static void rotationSpeed_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("rotationSpeed", value);

    public static float rotationSpeedCurrent_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("rotationSpeedCurrent");
    public static void rotationSpeedCurrent_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("rotationSpeedCurrent", value);

    public static float rotationSpeedLerp_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("rotationSpeedLerp");
    public static void rotationSpeedLerp_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("rotationSpeedLerp", value);

    public static float distanceWarp_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("distanceWarp");
    public static void distanceWarp_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("distanceWarp", value);

    public static float timeSinceLastWarp_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("timeSinceLastWarp");
    public static void timeSinceLastWarp_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("timeSinceLastWarp", value);

    public static float notMovingTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("notMovingTimer");
    public static void notMovingTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("notMovingTimer", value);

    public static Vector3 lastMovingPosition_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("lastMovingPosition");
    public static void lastMovingPosition_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("lastMovingPosition", value);

    public static float stunFromFallTime_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("stunFromFallTime");
    public static void stunFromFallTime_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("stunFromFallTime", value);

    public static float stunFromFallTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("stunFromFallTimer");
    public static void stunFromFallTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("stunFromFallTimer", value);

    public static float disableFollowPositionTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("disableFollowPositionTimer");
    public static void disableFollowPositionTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("disableFollowPositionTimer", value);

    public static float disableFollowPositionResetSpeed_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("disableFollowPositionResetSpeed");
    public static void disableFollowPositionResetSpeed_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("disableFollowPositionResetSpeed", value);

    public static float disableFollowRotationTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("disableFollowRotationTimer");
    public static void disableFollowRotationTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("disableFollowRotationTimer", value);

    public static float disableFollowRotationResetSpeed_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("disableFollowRotationResetSpeed");
    public static void disableFollowRotationResetSpeed_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("disableFollowRotationResetSpeed", value);

    public static float disableNoGravityTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("disableNoGravityTimer");
    public static void disableNoGravityTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("disableNoGravityTimer", value);

    public static float overrideFollowPositionTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("overrideFollowPositionTimer");
    public static void overrideFollowPositionTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("overrideFollowPositionTimer", value);

    public static float overrideFollowPositionSpeed_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("overrideFollowPositionSpeed");
    public static void overrideFollowPositionSpeed_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("overrideFollowPositionSpeed", value);

    public static float overrideFollowPositionLerp_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("overrideFollowPositionLerp");
    public static void overrideFollowPositionLerp_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("overrideFollowPositionLerp", value);

    public static float overrideFollowRotationTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("overrideFollowRotationTimer");
    public static void overrideFollowRotationTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("overrideFollowRotationTimer", value);

    public static float overrideFollowRotationSpeed_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("overrideFollowRotationSpeed");
    public static void overrideFollowRotationSpeed_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("overrideFollowRotationSpeed", value);

    public static float idleTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("idleTimer");
    public static void idleTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("idleTimer", value);

    public static float timeSinceStun_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("timeSinceStun");
    public static void timeSinceStun_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("timeSinceStun", value);

    public static float colliderMaterialStunnedOverrideTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("colliderMaterialStunnedOverrideTimer");
    public static void colliderMaterialStunnedOverrideTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("colliderMaterialStunnedOverrideTimer", value);

    public static bool hasPlayerCollision_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<bool>("hasPlayerCollision");
    public static void hasPlayerCollision_Set(this EnemyRigidbody enemyrigidbody, bool value)
        => enemyrigidbody.SetField("hasPlayerCollision", value);

    public static bool playerCollisionActive_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<bool>("playerCollisionActive");
    public static void playerCollisionActive_Set(this EnemyRigidbody enemyrigidbody, bool value)
        => enemyrigidbody.SetField("playerCollisionActive", value);

    public static int materialState_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<int>("materialState");
    public static void materialState_Set(this EnemyRigidbody enemyrigidbody, int value)
        => enemyrigidbody.SetField("materialState", value);

    public static float teleportedTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("teleportedTimer");
    public static void teleportedTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("teleportedTimer", value);

    public static float touchingCartTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("touchingCartTimer");
    public static void touchingCartTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("touchingCartTimer", value);

    public static bool frozen_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<bool>("frozen");
    public static void frozen_Set(this EnemyRigidbody enemyrigidbody, bool value)
        => enemyrigidbody.SetField("frozen", value);

    public static Vector3 freezeVelocity_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("freezeVelocity");
    public static void freezeVelocity_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("freezeVelocity", value);

    public static Vector3 freezeAngularVelocity_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("freezeAngularVelocity");
    public static void freezeAngularVelocity_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("freezeAngularVelocity", value);

    public static Vector3 freezeForce_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("freezeForce");
    public static void freezeForce_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("freezeForce", value);

    public static Vector3 freezeTorque_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("freezeTorque");
    public static void freezeTorque_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("freezeTorque", value);

    public static float yOffset_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("yOffset");
    public static void yOffset_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("yOffset", value);

    public static PlayerAvatar onTouchPlayerAvatar_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PlayerAvatar>("onTouchPlayerAvatar");
    public static void onTouchPlayerAvatar_Set(this EnemyRigidbody enemyrigidbody, PlayerAvatar value)
        => enemyrigidbody.SetField("onTouchPlayerAvatar", value);

    public static PlayerAvatar onTouchPlayerGrabbedObjectAvatar_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PlayerAvatar>("onTouchPlayerGrabbedObjectAvatar");
    public static void onTouchPlayerGrabbedObjectAvatar_Set(this EnemyRigidbody enemyrigidbody, PlayerAvatar value)
        => enemyrigidbody.SetField("onTouchPlayerGrabbedObjectAvatar", value);

    public static PhysGrabObject onTouchPlayerGrabbedObjectPhysObject_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PhysGrabObject>("onTouchPlayerGrabbedObjectPhysObject");
    public static void onTouchPlayerGrabbedObjectPhysObject_Set(this EnemyRigidbody enemyrigidbody, PhysGrabObject value)
        => enemyrigidbody.SetField("onTouchPlayerGrabbedObjectPhysObject", value);

    public static Vector3 onTouchPlayerGrabbedObjectPosition_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("onTouchPlayerGrabbedObjectPosition");
    public static void onTouchPlayerGrabbedObjectPosition_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("onTouchPlayerGrabbedObjectPosition", value);

    public static PhysGrabObject onTouchPhysObjectPhysObject_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PhysGrabObject>("onTouchPhysObjectPhysObject");
    public static void onTouchPhysObjectPhysObject_Set(this EnemyRigidbody enemyrigidbody, PhysGrabObject value)
        => enemyrigidbody.SetField("onTouchPhysObjectPhysObject", value);

    public static Vector3 onTouchPhysObjectPosition_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("onTouchPhysObjectPosition");
    public static void onTouchPhysObjectPosition_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("onTouchPhysObjectPosition", value);

    public static PlayerAvatar onGrabbedPlayerAvatar_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<PlayerAvatar>("onGrabbedPlayerAvatar");
    public static void onGrabbedPlayerAvatar_Set(this EnemyRigidbody enemyrigidbody, PlayerAvatar value)
        => enemyrigidbody.SetField("onGrabbedPlayerAvatar", value);

    public static Vector3 onGrabbedPosition_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<Vector3>("onGrabbedPosition");
    public static void onGrabbedPosition_Set(this EnemyRigidbody enemyrigidbody, Vector3 value)
        => enemyrigidbody.SetField("onGrabbedPosition", value);

    public static float warpDisableTimer_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<float>("warpDisableTimer");
    public static void warpDisableTimer_Set(this EnemyRigidbody enemyrigidbody, float value)
        => enemyrigidbody.SetField("warpDisableTimer", value);

    public static EnemyParent enemyParent_Get(this EnemyRigidbody enemyrigidbody)
        => enemyrigidbody.GetField<EnemyParent>("enemyParent");
    public static void enemyParent_Set(this EnemyRigidbody enemyrigidbody, EnemyParent value)
        => enemyrigidbody.SetField("enemyParent", value);

}

