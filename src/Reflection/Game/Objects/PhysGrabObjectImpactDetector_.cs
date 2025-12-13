using Photon.Pun;
using REPX.Extensions;
using UnityEngine;

namespace REPX.Reflection.Game.Objects;

public static class PhysGrabObjectImpactDetector_
{
    public static void Start(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(Start));

    public static void ColliderGet(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Transform transform)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ColliderGet), transform);

    public static void InCartRPC(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool inCartState)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(InCartRPC), inCartState);

    public static void IndestructibleSpawnTimer(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(IndestructibleSpawnTimer));

    public static void Update(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(Update));

    public static void FixedUpdate(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(FixedUpdate));

    public static void EnemyInvestigate(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float radius)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(EnemyInvestigate), radius);

    public static void Break(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float valueLost, Vector3 _contactPoint, int breakLevel)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(Break), valueLost, _contactPoint, breakLevel);

    public static void HealLogic(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float healAmount, Vector3 healingPoint)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(HealLogic), healAmount, healingPoint);

    public static void HealRPC(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float healAmount, Vector3 healingPoint)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(HealRPC), healAmount, healingPoint);

    public static void ResetObject(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ResetObject));

    public static void BreakRPC(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float valueLost, Vector3 _contactPoint, int breakLevel, bool _loseValue)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(BreakRPC), valueLost, _contactPoint, breakLevel, _loseValue);

    public static void ImpactHeavyRPC(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float force, Vector3 contactPoint)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ImpactHeavyRPC), force, contactPoint);

    public static void ImpactMediumRPC(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float force, Vector3 contactPoint)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ImpactMediumRPC), force, contactPoint);

    public static void ImpactSoundGetVolume(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float force, float volume)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ImpactSoundGetVolume), force, volume);

    public static void ImpactLightRPC(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float force, Vector3 contactPoint)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ImpactLightRPC), force, contactPoint);

    public static void OnTriggerStay(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Collider other)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(OnTriggerStay), other);

    public static void OnCollisionStay(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Collision collision)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(OnCollisionStay), collision);

    public static void ImpactEffectRPC(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 _position)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ImpactEffectRPC), _position);

    public static void ImpactGetPlayer(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Collider _hit, PlayerController _playerController, PlayerTumble _playerTumble)
        => physgrabobjectimpactdetector.InvokeMethod(nameof(ImpactGetPlayer), _hit, _playerController, _playerTumble);

    public static int destroyDisableLaunches_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<int>("destroyDisableLaunches");
    public static void destroyDisableLaunches_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, int value)
        => physgrabobjectimpactdetector.SetField("destroyDisableLaunches", value);

    public static float destroyDisableLaunchesTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("destroyDisableLaunchesTimer");
    public static void destroyDisableLaunchesTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("destroyDisableLaunchesTimer", value);

    public static bool destroyDisableTeleport_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("destroyDisableTeleport");
    public static void destroyDisableTeleport_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("destroyDisableTeleport", value);

    public static List<Transform> colliderTransforms_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<List<Transform>>("colliderTransforms");
    public static void colliderTransforms_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, List<Transform> value)
        => physgrabobjectimpactdetector.SetField("colliderTransforms", value);

    public static EnemyRigidbody enemyRigidbody_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<EnemyRigidbody>("enemyRigidbody");
    public static void enemyRigidbody_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, EnemyRigidbody value)
        => physgrabobjectimpactdetector.SetField("enemyRigidbody", value);

    public static float enemyInteractionTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("enemyInteractionTimer");
    public static void enemyInteractionTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("enemyInteractionTimer", value);

    public static Rigidbody rb_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Rigidbody>("rb");
    public static void rb_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Rigidbody value)
        => physgrabobjectimpactdetector.SetField("rb", value);

    public static float impactLevel1_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactLevel1");
    public static void impactLevel1_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactLevel1", value);

    public static float impactLevel2_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactLevel2");
    public static void impactLevel2_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactLevel2", value);

    public static float impactLevel3_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactLevel3");
    public static void impactLevel3_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactLevel3", value);

    public static float breakLevel1Cooldown_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("breakLevel1Cooldown");
    public static void breakLevel1Cooldown_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("breakLevel1Cooldown", value);

    public static float breakLevel2Cooldown_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("breakLevel2Cooldown");
    public static void breakLevel2Cooldown_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("breakLevel2Cooldown", value);

    public static float breakLevel3Cooldown_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("breakLevel3Cooldown");
    public static void breakLevel3Cooldown_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("breakLevel3Cooldown", value);

    public static float impactLightCooldown_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactLightCooldown");
    public static void impactLightCooldown_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactLightCooldown", value);

    public static float impactMediumCooldown_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactMediumCooldown");
    public static void impactMediumCooldown_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactMediumCooldown", value);

    public static float impactHeavyCooldown_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactHeavyCooldown");
    public static void impactHeavyCooldown_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactHeavyCooldown", value);

    public static Vector3 previousPosition_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("previousPosition");
    public static void previousPosition_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("previousPosition", value);

    public static Vector3 previousRotation_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("previousRotation");
    public static void previousRotation_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("previousRotation", value);

    public static Camera mainCamera_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Camera>("mainCamera");
    public static void mainCamera_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Camera value)
        => physgrabobjectimpactdetector.SetField("mainCamera", value);

    public static float impactCooldown_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactCooldown");
    public static void impactCooldown_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactCooldown", value);

    public static bool isIndestructible_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("isIndestructible");
    public static void isIndestructible_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("isIndestructible", value);

    public static float impulseTimerDeactivateImpacts_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impulseTimerDeactivateImpacts");
    public static void impulseTimerDeactivateImpacts_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impulseTimerDeactivateImpacts", value);

    public static float highestVelocity_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("highestVelocity");
    public static void highestVelocity_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("highestVelocity", value);

    public static float impactForce_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactForce");
    public static void impactForce_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactForce", value);

    public static float resetPrevPositionTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("resetPrevPositionTimer");
    public static void resetPrevPositionTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("resetPrevPositionTimer", value);

    public static PhysGrabObject physGrabObject_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<PhysGrabObject>("physGrabObject");
    public static void physGrabObject_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, PhysGrabObject value)
        => physgrabobjectimpactdetector.SetField("physGrabObject", value);

    public static PhotonView photonView_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<PhotonView>("photonView");
    public static void photonView_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, PhotonView value)
        => physgrabobjectimpactdetector.SetField("photonView", value);

    public static bool isHinge_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("isHinge");
    public static void isHinge_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("isHinge", value);

    public static bool isBrokenHinge_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("isBrokenHinge");
    public static void isBrokenHinge_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("isBrokenHinge", value);

    public static ValuableObject valuableObject_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<ValuableObject>("valuableObject");
    public static void valuableObject_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, ValuableObject value)
        => physgrabobjectimpactdetector.SetField("valuableObject", value);

    public static NotValuableObject notValuableObject_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<NotValuableObject>("notValuableObject");
    public static void notValuableObject_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, NotValuableObject value)
        => physgrabobjectimpactdetector.SetField("notValuableObject", value);

    public static bool isNotValuable_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("isNotValuable");
    public static void isNotValuable_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("isNotValuable", value);

    public static bool breakLogic_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("breakLogic");
    public static void breakLogic_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("breakLogic", value);

    public static bool collisionsActive_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("collisionsActive");
    public static void collisionsActive_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("collisionsActive", value);

    public static float collisionsActiveTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("collisionsActiveTimer");
    public static void collisionsActiveTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("collisionsActiveTimer", value);

    public static float collisionActivatedBuffer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("collisionActivatedBuffer");
    public static void collisionActivatedBuffer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("collisionActivatedBuffer", value);

    public static float slidingTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("slidingTimer");
    public static void slidingTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("slidingTimer", value);

    public static float slidingGain_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("slidingGain");
    public static void slidingGain_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("slidingGain", value);

    public static float slidingSpeedThreshold_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("slidingSpeedThreshold");
    public static void slidingSpeedThreshold_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("slidingSpeedThreshold", value);

    public static float slidingAudioSpeed_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("slidingAudioSpeed");
    public static void slidingAudioSpeed_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("slidingAudioSpeed", value);

    public static Vector3 previousSlidingPosition_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("previousSlidingPosition");
    public static void previousSlidingPosition_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("previousSlidingPosition", value);

    public static Vector3 previousVelocity_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("previousVelocity");
    public static void previousVelocity_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("previousVelocity", value);

    public static Vector3 previousAngularVelocity_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("previousAngularVelocity");
    public static void previousAngularVelocity_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("previousAngularVelocity", value);

    public static Vector3 previousVelocityRaw_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("previousVelocityRaw");
    public static void previousVelocityRaw_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("previousVelocityRaw", value);

    public static Vector3 previousPreviousVelocityRaw_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("previousPreviousVelocityRaw");
    public static void previousPreviousVelocityRaw_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("previousPreviousVelocityRaw", value);

    public static bool impactHappened_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("impactHappened");
    public static void impactHappened_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("impactHappened", value);

    public static float impactDisabledTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactDisabledTimer");
    public static void impactDisabledTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactDisabledTimer", value);

    public static Vector3 contactPoint_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("contactPoint");
    public static void contactPoint_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("contactPoint", value);

    public static PhysAudio impactAudio_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<PhysAudio>("impactAudio");
    public static void impactAudio_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, PhysAudio value)
        => physgrabobjectimpactdetector.SetField("impactAudio", value);

    public static float impactAudioPitch_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactAudioPitch");
    public static void impactAudioPitch_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactAudioPitch", value);

    public static bool audioActive_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("audioActive");
    public static void audioActive_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("audioActive", value);

    public static float colliderVolume_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("colliderVolume");
    public static void colliderVolume_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("colliderVolume", value);

    public static float timerInCart_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("timerInCart");
    public static void timerInCart_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("timerInCart", value);

    public static int breakLevelHeavy_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<int>("breakLevelHeavy");
    public static void breakLevelHeavy_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, int value)
        => physgrabobjectimpactdetector.SetField("breakLevelHeavy", value);

    public static int breakLevelMedium_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<int>("breakLevelMedium");
    public static void breakLevelMedium_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, int value)
        => physgrabobjectimpactdetector.SetField("breakLevelMedium", value);

    public static int breakLevelLight_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<int>("breakLevelLight");
    public static void breakLevelLight_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, int value)
        => physgrabobjectimpactdetector.SetField("breakLevelLight", value);

    public static Vector3 prevPos_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("prevPos");
    public static void prevPos_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("prevPos", value);

    public static Quaternion prevRot_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Quaternion>("prevRot");
    public static void prevRot_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Quaternion value)
        => physgrabobjectimpactdetector.SetField("prevRot", value);

    public static bool isMoving_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("isMoving");
    public static void isMoving_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("isMoving", value);

    public static float breakForce_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("breakForce");
    public static void breakForce_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("breakForce", value);

    public static Vector3 originalPosition_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Vector3>("originalPosition");
    public static void originalPosition_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Vector3 value)
        => physgrabobjectimpactdetector.SetField("originalPosition", value);

    public static Quaternion originalRotation_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<Quaternion>("originalRotation");
    public static void originalRotation_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, Quaternion value)
        => physgrabobjectimpactdetector.SetField("originalRotation", value);

    public static bool inCartPrevious_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("inCartPrevious");
    public static void inCartPrevious_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("inCartPrevious", value);

    public static PhysGrabCart cart_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<PhysGrabCart>("cart");
    public static void cart_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, PhysGrabCart value)
        => physgrabobjectimpactdetector.SetField("cart", value);

    public static float inCartVolumeMultiplier_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("inCartVolumeMultiplier");
    public static void inCartVolumeMultiplier_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("inCartVolumeMultiplier", value);

    public static float impactCheckTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("impactCheckTimer");
    public static void impactCheckTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("impactCheckTimer", value);

    public static PhysGrabCart currentCart_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<PhysGrabCart>("currentCart");
    public static void currentCart_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, PhysGrabCart value)
        => physgrabobjectimpactdetector.SetField("currentCart", value);

    public static float indestructibleSpawnTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("indestructibleSpawnTimer");
    public static void indestructibleSpawnTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("indestructibleSpawnTimer", value);

    public static bool isColliding_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<bool>("isColliding");
    public static void isColliding_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, bool value)
        => physgrabobjectimpactdetector.SetField("isColliding", value);

    public static float isCollidingTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("isCollidingTimer");
    public static void isCollidingTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("isCollidingTimer", value);

    public static float playerHurtMultiplier_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("playerHurtMultiplier");
    public static void playerHurtMultiplier_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("playerHurtMultiplier", value);

    public static float playerHurtMultiplierTimer_Get(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector)
        => physgrabobjectimpactdetector.GetField<float>("playerHurtMultiplierTimer");
    public static void playerHurtMultiplierTimer_Set(this PhysGrabObjectImpactDetector physgrabobjectimpactdetector, float value)
        => physgrabobjectimpactdetector.SetField("playerHurtMultiplierTimer", value);

}
