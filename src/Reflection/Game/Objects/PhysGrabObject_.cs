using Photon.Pun;
using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Objects;

public static class PhysGrabObject_
{
    public static void Awake(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(Awake));

    public static void Start(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(Start));

    public static void OverrideTimersTick(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(OverrideTimersTick));

    public static IEnumerator EnableRigidbody(this PhysGrabObject physgrabobject)
        => physgrabobject.GetCoroutine(nameof(EnableRigidbody));

    public static void TickImpactTimers(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(TickImpactTimers));

    public static void FixedUpdate(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(FixedUpdate));

    public static void OverrideGrabRelativePositionTick(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(OverrideGrabRelativePositionTick));

    public static void SetPositionRPC(this PhysGrabObject physgrabobject, Vector3 position, Quaternion rotation)
        => physgrabobject.InvokeMethod(nameof(SetPositionRPC), position, rotation);

    public static void Update(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(Update));

    public static void OnDestroy(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(OnDestroy));

    public static void DestroyPhysGrabObjectRPC(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(DestroyPhysGrabObjectRPC));

    public static void OnDisable(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(OnDisable));

    public static void OnEnable(this PhysGrabObject physgrabobject)
        => physgrabobject.InvokeMethod(nameof(OnEnable));

    public static void GrabLinkRPC(this PhysGrabObject physgrabobject, int playerPhotonID, int colliderID, Vector3 point, Vector3 cameraRelativeGrabbedForward, Vector3 cameraRelativeGrabbedUp)
        => physgrabobject.InvokeMethod(nameof(GrabLinkRPC), playerPhotonID, colliderID, point, cameraRelativeGrabbedForward, cameraRelativeGrabbedUp);

    public static void GrabPointSyncRPC(this PhysGrabObject physgrabobject, int playerPhotonID, Vector3 localPointInBox)
        => physgrabobject.InvokeMethod(nameof(GrabPointSyncRPC), playerPhotonID, localPointInBox);

    public static void GrabStartedRPC(this PhysGrabObject physgrabobject, int playerPhotonID)
        => physgrabobject.InvokeMethod(nameof(GrabStartedRPC), playerPhotonID);

    public static void GrabPlayerAddRPC(this PhysGrabObject physgrabobject, int photonViewID)
        => physgrabobject.InvokeMethod(nameof(GrabPlayerAddRPC), photonViewID);

    public static void GrabPlayerRemoveRPC(this PhysGrabObject physgrabobject, int photonViewID)
        => physgrabobject.InvokeMethod(nameof(GrabPlayerRemoveRPC), photonViewID);

    public static void Throw(this PhysGrabObject physgrabobject, PhysGrabber player)
        => physgrabobject.InvokeMethod(nameof(Throw), player);

    public static void GrabEndedRPC(this PhysGrabObject physgrabobject, int playerPhotonID)
        => physgrabobject.InvokeMethod(nameof(GrabEndedRPC), playerPhotonID);

    public static PhotonView photonView_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PhotonView>("photonView");
    public static void photonView_Set(this PhysGrabObject physgrabobject, PhotonView value)
        => physgrabobject.SetField("photonView", value);

    public static PhotonTransformView photonTransformView_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PhotonTransformView>("photonTransformView");
    public static void photonTransformView_Set(this PhysGrabObject physgrabobject, PhotonTransformView value)
        => physgrabobject.SetField("photonTransformView", value);

    public static bool isMaster_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isMaster");
    public static void isMaster_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isMaster", value);

    public static RoomVolumeCheck roomVolumeCheck_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<RoomVolumeCheck>("roomVolumeCheck");
    public static void roomVolumeCheck_Set(this PhysGrabObject physgrabobject, RoomVolumeCheck value)
        => physgrabobject.SetField("roomVolumeCheck", value);

    public static PhysGrabObjectImpactDetector impactDetector_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PhysGrabObjectImpactDetector>("impactDetector");
    public static void impactDetector_Set(this PhysGrabObject physgrabobject, PhysGrabObjectImpactDetector value)
        => physgrabobject.SetField("impactDetector", value);

    public static bool hasImpactDetector_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("hasImpactDetector");
    public static void hasImpactDetector_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("hasImpactDetector", value);

    public static Vector3 targetPos_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("targetPos");
    public static void targetPos_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("targetPos", value);

    public static float distance_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("distance");
    public static void distance_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("distance", value);

    public static Quaternion targetRot_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Quaternion>("targetRot");
    public static void targetRot_Set(this PhysGrabObject physgrabobject, Quaternion value)
        => physgrabobject.SetField("targetRot", value);

    public static float angle_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("angle");
    public static void angle_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("angle", value);

    public static Vector3 grabDisplacementCurrent_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("grabDisplacementCurrent");
    public static void grabDisplacementCurrent_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("grabDisplacementCurrent", value);

    public static PlayerAvatar lastPlayerGrabbing_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PlayerAvatar>("lastPlayerGrabbing");
    public static void lastPlayerGrabbing_Set(this PhysGrabObject physgrabobject, PlayerAvatar value)
        => physgrabobject.SetField("lastPlayerGrabbing", value);

    public static float grabbedTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("grabbedTimer");
    public static void grabbedTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("grabbedTimer", value);

    public static float angularDragOriginal_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("angularDragOriginal");
    public static void angularDragOriginal_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("angularDragOriginal", value);

    public static float dragOriginal_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("dragOriginal");
    public static void dragOriginal_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("dragOriginal", value);

    public static bool isValuable_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isValuable");
    public static void isValuable_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isValuable", value);

    public static bool isEnemy_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isEnemy");
    public static void isEnemy_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isEnemy", value);

    public static bool isPlayer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isPlayer");
    public static void isPlayer_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isPlayer", value);

    public static bool isMelee_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isMelee");
    public static void isMelee_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isMelee", value);

    public static bool isNonValuable_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isNonValuable");
    public static void isNonValuable_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isNonValuable", value);

    public static bool isKinematic_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isKinematic");
    public static void isKinematic_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isKinematic", value);

    public static float lastUpdateTime_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("lastUpdateTime");
    public static void lastUpdateTime_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("lastUpdateTime", value);

    public static float gradualLerp_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("gradualLerp");
    public static void gradualLerp_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("gradualLerp", value);

    public static Vector3 prevTargetPos_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("prevTargetPos");
    public static void prevTargetPos_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("prevTargetPos", value);

    public static Quaternion prevTargetRot_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Quaternion>("prevTargetRot");
    public static void prevTargetRot_Set(this PhysGrabObject physgrabobject, Quaternion value)
        => physgrabobject.SetField("prevTargetRot", value);

    public static Vector3 rbVelocity_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("rbVelocity");
    public static void rbVelocity_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("rbVelocity", value);

    public static Vector3 rbAngularVelocity_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("rbAngularVelocity");
    public static void rbAngularVelocity_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("rbAngularVelocity", value);

    public static Vector3 currentPosition_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("currentPosition");
    public static void currentPosition_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("currentPosition", value);

    public static Quaternion currentRotation_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Quaternion>("currentRotation");
    public static void currentRotation_Set(this PhysGrabObject physgrabobject, Quaternion value)
        => physgrabobject.SetField("currentRotation", value);

    public static bool hasHinge_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("hasHinge");
    public static void hasHinge_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("hasHinge", value);

    public static PhysGrabHinge hinge_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PhysGrabHinge>("hinge");
    public static void hinge_Set(this PhysGrabObject physgrabobject, PhysGrabHinge value)
        => physgrabobject.SetField("hinge", value);

    public static float timerZeroGravity_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("timerZeroGravity");
    public static void timerZeroGravity_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("timerZeroGravity", value);

    public static float timerAlterDrag_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("timerAlterDrag");
    public static void timerAlterDrag_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("timerAlterDrag", value);

    public static float alterDragValue_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("alterDragValue");
    public static void alterDragValue_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("alterDragValue", value);

    public static float timerAlterAngularDrag_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("timerAlterAngularDrag");
    public static void timerAlterAngularDrag_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("timerAlterAngularDrag", value);

    public static float alterAngularDragValue_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("alterAngularDragValue");
    public static void alterAngularDragValue_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("alterAngularDragValue", value);

    public static float timerAlterMass_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("timerAlterMass");
    public static void timerAlterMass_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("timerAlterMass", value);

    public static float alterMassValue_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("alterMassValue");
    public static void alterMassValue_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("alterMassValue", value);

    public static float timerAlterMaterial_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("timerAlterMaterial");
    public static void timerAlterMaterial_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("timerAlterMaterial", value);

    public static float timerAlterDeactivate_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("timerAlterDeactivate");
    public static void timerAlterDeactivate_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("timerAlterDeactivate", value);

    public static float overrideFragilityTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideFragilityTimer");
    public static void overrideFragilityTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideFragilityTimer", value);

    public static float overrideDisableBreakEffectsTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideDisableBreakEffectsTimer");
    public static void overrideDisableBreakEffectsTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideDisableBreakEffectsTimer", value);

    public static bool isActive_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isActive");
    public static void isActive_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isActive", value);

    public static PhysicMaterial alterMaterialPrevious_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PhysicMaterial>("alterMaterialPrevious");
    public static void alterMaterialPrevious_Set(this PhysGrabObject physgrabobject, PhysicMaterial value)
        => physgrabobject.SetField("alterMaterialPrevious", value);

    public static PhysicMaterial alterMaterialCurrent_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PhysicMaterial>("alterMaterialCurrent");
    public static void alterMaterialCurrent_Set(this PhysGrabObject physgrabobject, PhysicMaterial value)
        => physgrabobject.SetField("alterMaterialCurrent", value);

    public static Vector3 grabRotation_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("grabRotation");
    public static void grabRotation_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("grabRotation", value);

    public static bool isHidden_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isHidden");
    public static void isHidden_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isHidden", value);

    public static float grabDisableTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("grabDisableTimer");
    public static void grabDisableTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("grabDisableTimer", value);

    public static bool heldByLocalPlayer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("heldByLocalPlayer");
    public static void heldByLocalPlayer_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("heldByLocalPlayer", value);

    public static CollisionDetectionMode previousCollisionDetectionMode_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<CollisionDetectionMode>("previousCollisionDetectionMode");
    public static void previousCollisionDetectionMode_Set(this PhysGrabObject physgrabobject, CollisionDetectionMode value)
        => physgrabobject.SetField("previousCollisionDetectionMode", value);

    public static Camera mainCamera_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Camera>("mainCamera");
    public static void mainCamera_Set(this PhysGrabObject physgrabobject, Camera value)
        => physgrabobject.SetField("mainCamera", value);

    public static float timerAlterIndestructible_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("timerAlterIndestructible");
    public static void timerAlterIndestructible_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("timerAlterIndestructible", value);

    public static Transform forceGrabPoint_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Transform>("forceGrabPoint");
    public static void forceGrabPoint_Set(this PhysGrabObject physgrabobject, Transform value)
        => physgrabobject.SetField("forceGrabPoint", value);

    public static MapCustom mapCustom_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<MapCustom>("mapCustom");
    public static void mapCustom_Set(this PhysGrabObject physgrabobject, MapCustom value)
        => physgrabobject.SetField("mapCustom", value);

    public static bool hasMapCustom_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("hasMapCustom");
    public static void hasMapCustom_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("hasMapCustom", value);

    public static bool isCart_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("isCart");
    public static void isCart_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("isCart", value);

    public static PhysGrabCart physGrabCart_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<PhysGrabCart>("physGrabCart");
    public static void physGrabCart_Set(this PhysGrabObject physgrabobject, PhysGrabCart value)
        => physgrabobject.SetField("physGrabCart", value);

    public static bool frozen_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("frozen");
    public static void frozen_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("frozen", value);

    public static float frozenTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("frozenTimer");
    public static void frozenTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("frozenTimer", value);

    public static Vector3 frozenPosition_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("frozenPosition");
    public static void frozenPosition_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("frozenPosition", value);

    public static Quaternion frozenRotation_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Quaternion>("frozenRotation");
    public static void frozenRotation_Set(this PhysGrabObject physgrabobject, Quaternion value)
        => physgrabobject.SetField("frozenRotation", value);

    public static Vector3 frozenVelocity_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("frozenVelocity");
    public static void frozenVelocity_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("frozenVelocity", value);

    public static Vector3 frozenAngularVelocity_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("frozenAngularVelocity");
    public static void frozenAngularVelocity_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("frozenAngularVelocity", value);

    public static Vector3 frozenForce_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("frozenForce");
    public static void frozenForce_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("frozenForce", value);

    public static Vector3 frozenTorque_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("frozenTorque");
    public static void frozenTorque_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("frozenTorque", value);

    public static float overrideDragGoDownTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideDragGoDownTimer");
    public static void overrideDragGoDownTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideDragGoDownTimer", value);

    public static float overrideAngularDragGoDownTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideAngularDragGoDownTimer");
    public static void overrideAngularDragGoDownTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideAngularDragGoDownTimer", value);

    public static float overrideMassGoDownTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideMassGoDownTimer");
    public static void overrideMassGoDownTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideMassGoDownTimer", value);

    public static float impactHappenedTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("impactHappenedTimer");
    public static void impactHappenedTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("impactHappenedTimer", value);

    public static float impactLightTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("impactLightTimer");
    public static void impactLightTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("impactLightTimer", value);

    public static float impactMediumTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("impactMediumTimer");
    public static void impactMediumTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("impactMediumTimer", value);

    public static float impactHeavyTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("impactHeavyTimer");
    public static void impactHeavyTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("impactHeavyTimer", value);

    public static float breakLightTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("breakLightTimer");
    public static void breakLightTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("breakLightTimer", value);

    public static float breakMediumTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("breakMediumTimer");
    public static void breakMediumTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("breakMediumTimer", value);

    public static float breakHeavyTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("breakHeavyTimer");
    public static void breakHeavyTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("breakHeavyTimer", value);

    public static bool hasNeverBeenGrabbed_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("hasNeverBeenGrabbed");
    public static void hasNeverBeenGrabbed_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("hasNeverBeenGrabbed", value);

    public static Vector3 spawnTorque_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<Vector3>("spawnTorque");
    public static void spawnTorque_Set(this PhysGrabObject physgrabobject, Vector3 value)
        => physgrabobject.SetField("spawnTorque", value);

    public static float smoothRotationDelta_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("smoothRotationDelta");
    public static void smoothRotationDelta_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("smoothRotationDelta", value);

    public static bool rbIsSleepingPrevious_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<bool>("rbIsSleepingPrevious");
    public static void rbIsSleepingPrevious_Set(this PhysGrabObject physgrabobject, bool value)
        => physgrabobject.SetField("rbIsSleepingPrevious", value);

    public static float overrideTorqueStrengthX_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrengthX");
    public static void overrideTorqueStrengthX_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrengthX", value);

    public static float overrideTorqueStrengthXTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrengthXTimer");
    public static void overrideTorqueStrengthXTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrengthXTimer", value);

    public static float overrideTorqueStrengthY_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrengthY");
    public static void overrideTorqueStrengthY_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrengthY", value);

    public static float overrideTorqueStrengthYTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrengthYTimer");
    public static void overrideTorqueStrengthYTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrengthYTimer", value);

    public static float overrideTorqueStrengthZ_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrengthZ");
    public static void overrideTorqueStrengthZ_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrengthZ", value);

    public static float overrideTorqueStrengthZTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrengthZTimer");
    public static void overrideTorqueStrengthZTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrengthZTimer", value);

    public static float overrideTorqueStrength_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrength");
    public static void overrideTorqueStrength_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrength", value);

    public static float overrideTorqueStrengthTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideTorqueStrengthTimer");
    public static void overrideTorqueStrengthTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideTorqueStrengthTimer", value);

    public static float overrideGrabStrength_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideGrabStrength");
    public static void overrideGrabStrength_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideGrabStrength", value);

    public static float overrideGrabStrengthTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideGrabStrengthTimer");
    public static void overrideGrabStrengthTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideGrabStrengthTimer", value);

    public static float overrideGrabRelativeVerticalPosition_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideGrabRelativeVerticalPosition");
    public static void overrideGrabRelativeVerticalPosition_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideGrabRelativeVerticalPosition", value);

    public static float overrideGrabRelativeVerticalPositionTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideGrabRelativeVerticalPositionTimer");
    public static void overrideGrabRelativeVerticalPositionTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideGrabRelativeVerticalPositionTimer", value);

    public static float overrideGrabRelativeHorizontalPosition_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideGrabRelativeHorizontalPosition");
    public static void overrideGrabRelativeHorizontalPosition_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideGrabRelativeHorizontalPosition", value);

    public static float overrideGrabRelativeHorizontalPositionTimer_Get(this PhysGrabObject physgrabobject)
        => physgrabobject.GetField<float>("overrideGrabRelativeHorizontalPositionTimer");
    public static void overrideGrabRelativeHorizontalPositionTimer_Set(this PhysGrabObject physgrabobject, float value)
        => physgrabobject.SetField("overrideGrabRelativeHorizontalPositionTimer", value);

}
