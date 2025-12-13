using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Player;

public static class PlayerAvatar_
{
    public static void Awake(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(Awake));

    public static void OnDestroy(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(OnDestroy));

    public static void Start(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(Start));

    public static IEnumerator WaitForSteamID(this PlayerAvatar playeravatar)
        => playeravatar.GetCoroutine(nameof(WaitForSteamID));

    public static IEnumerator LateStart(this PlayerAvatar playeravatar)
        => playeravatar.GetCoroutine(nameof(LateStart));

    public static void AddToStatsManager(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(AddToStatsManager));

    public static void FinalHealCheck(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(FinalHealCheck));

    public static void FinalHeal(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(FinalHeal));

    public static void FixedUpdate(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(FixedUpdate));

    public static void Update(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(Update));

    public static void OverrideAnimationSpeedActivate(this PlayerAvatar playeravatar, bool active, float _speedMulti, float _in, float _out, float _time)
        => playeravatar.InvokeMethod(nameof(OverrideAnimationSpeedActivate), active, _speedMulti, _in, _out, _time);

    public static void OverrideAnimationSpeedTick(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(OverrideAnimationSpeedTick));

    public static void OverrideAnimationSpeedLogic(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(OverrideAnimationSpeedLogic));

    public static void OverridePupilSizeActivate(this PlayerAvatar playeravatar, bool active, float _multiplier, int _prio, float springSpeedIn, float dampIn, float springSpeedOut, float dampOut, float _time)
        => playeravatar.InvokeMethod(nameof(OverridePupilSizeActivate), active, _multiplier, _prio, springSpeedIn, dampIn, springSpeedOut, dampOut, _time);

    public static void OverridePupilSizeTick(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(OverridePupilSizeTick));

    public static void OverridePupilSizeLogic(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(OverridePupilSizeLogic));

    public static void SlideRPC(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(SlideRPC));

    public static void JumpRPC(this PlayerAvatar playeravatar, bool _powerupEffect)
        => playeravatar.InvokeMethod(nameof(JumpRPC), _powerupEffect);

    public static void LandRPC(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(LandRPC));

    public static void GetPitchMulti(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(GetPitchMulti));

    public static void PlayerGlitchShortRPC(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(PlayerGlitchShortRPC));

    public static void SpawnRPC(this PlayerAvatar playeravatar, Vector3 position, Quaternion rotation)
        => playeravatar.InvokeMethod(nameof(SpawnRPC), position, rotation);

    public static void PlayerDeathDone(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(PlayerDeathDone));

    public static void ForceImpulseRPC(this PlayerAvatar playeravatar, Vector3 _force)
        => playeravatar.InvokeMethod(nameof(ForceImpulseRPC), _force);

    public static void SetColorRPC(this PlayerAvatar playeravatar, int colorIndex)
        => playeravatar.InvokeMethod(nameof(SetColorRPC), colorIndex);

    public static void FallDamageResetLogic(this PlayerAvatar playeravatar)
        => playeravatar.InvokeMethod(nameof(FallDamageResetLogic));

    public static void FallDamageResetUpdateRPC(this PlayerAvatar playeravatar, bool _state)
        => playeravatar.InvokeMethod(nameof(FallDamageResetUpdateRPC), _state);

    public static void ChatMessageSpeak(this PlayerAvatar playeravatar, string _message, bool crouching)
        => playeravatar.InvokeMethod(nameof(ChatMessageSpeak), _message, crouching);
    public static IEnumerator WaitForSteamID_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<IEnumerator>("WaitForSteamID");
    public static void WaitForSteamID_Set(this PlayerAvatar playeravatar, IEnumerator value)
        => playeravatar.SetField("WaitForSteamID", value);

    public static IEnumerator LateStart_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<IEnumerator>("LateStart");
    public static void LateStart_Set(this PlayerAvatar playeravatar, IEnumerator value)
        => playeravatar.SetField("LateStart", value);
    public static Collider collider_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Collider>("collider");
    public static void collider_Set(this PlayerAvatar playeravatar, Collider value)
        => playeravatar.SetField("collider", value);

    public static string playerName_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<string>("playerName");
    public static void playerName_Set(this PlayerAvatar playeravatar, string value)
        => playeravatar.SetField("playerName", value);

    public static string steamID_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<string>("steamID");
    public static void steamID_Set(this PlayerAvatar playeravatar, string value)
        => playeravatar.SetField("steamID", value);

    public static Camera localCamera_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Camera>("localCamera");
    public static void localCamera_Set(this PlayerAvatar playeravatar, Camera value)
        => playeravatar.SetField("localCamera", value);

    public static Vector3 localCameraPosition_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("localCameraPosition");
    public static void localCameraPosition_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("localCameraPosition", value);

    public static Quaternion localCameraRotation_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Quaternion>("localCameraRotation");
    public static void localCameraRotation_Set(this PlayerAvatar playeravatar, Quaternion value)
        => playeravatar.SetField("localCameraRotation", value);

    public static bool isLocal_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isLocal");
    public static void isLocal_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isLocal", value);

    public static bool isDisabled_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isDisabled");
    public static void isDisabled_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isDisabled", value);

    public static bool outroDone_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("outroDone");
    public static void outroDone_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("outroDone", value);

    public static bool spawned_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("spawned");
    public static void spawned_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("spawned", value);

    public static bool spawnImpulse_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("spawnImpulse");
    public static void spawnImpulse_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("spawnImpulse", value);

    public static int spawnFrames_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<int>("spawnFrames");
    public static void spawnFrames_Set(this PlayerAvatar playeravatar, int value)
        => playeravatar.SetField("spawnFrames", value);

    public static bool spawnDoneImpulse_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("spawnDoneImpulse");
    public static void spawnDoneImpulse_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("spawnDoneImpulse", value);

    public static Vector3 spawnPosition_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("spawnPosition");
    public static void spawnPosition_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("spawnPosition", value);

    public static Quaternion spawnRotation_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Quaternion>("spawnRotation");
    public static void spawnRotation_Set(this PlayerAvatar playeravatar, Quaternion value)
        => playeravatar.SetField("spawnRotation", value);

    public static bool finalHeal_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("finalHeal");
    public static void finalHeal_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("finalHeal", value);

    public static bool isCrouching_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isCrouching");
    public static void isCrouching_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isCrouching", value);

    public static bool isSprinting_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isSprinting");
    public static void isSprinting_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isSprinting", value);

    public static bool isCrawling_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isCrawling");
    public static void isCrawling_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isCrawling", value);

    public static bool isSliding_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isSliding");
    public static void isSliding_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isSliding", value);

    public static bool isMoving_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isMoving");
    public static void isMoving_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isMoving", value);

    public static bool isGrounded_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isGrounded");
    public static void isGrounded_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isGrounded", value);

    public static bool isTumbling_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("isTumbling");
    public static void isTumbling_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("isTumbling", value);

    public static bool Interact_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("Interact");
    public static void Interact_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("Interact", value);

    public static Vector3 InputDirection_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("InputDirection");
    public static void InputDirection_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("InputDirection", value);

    public static Vector3 LastNavmeshPosition_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("LastNavmeshPosition");
    public static void LastNavmeshPosition_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("LastNavmeshPosition", value);

    public static float LastNavMeshPositionTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("LastNavMeshPositionTimer");
    public static void LastNavMeshPositionTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("LastNavMeshPositionTimer", value);

    public static PlayerVoiceChat voiceChat_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<PlayerVoiceChat>("voiceChat");
    public static void voiceChat_Set(this PlayerAvatar playeravatar, PlayerVoiceChat value)
        => playeravatar.SetField("voiceChat", value);

    public static bool voiceChatFetched_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("voiceChatFetched");
    public static void voiceChatFetched_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("voiceChatFetched", value);

    public static Rigidbody rb_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Rigidbody>("rb");
    public static void rb_Set(this PlayerAvatar playeravatar, Rigidbody value)
        => playeravatar.SetField("rb", value);

    public static Vector3 rbVelocity_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("rbVelocity");
    public static void rbVelocity_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("rbVelocity", value);

    public static Vector3 rbVelocityRaw_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("rbVelocityRaw");
    public static void rbVelocityRaw_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("rbVelocityRaw", value);

    public static float rbDiscreteTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("rbDiscreteTimer");
    public static void rbDiscreteTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("rbDiscreteTimer", value);

    public static Vector3 clientPosition_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("clientPosition");
    public static void clientPosition_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("clientPosition", value);

    public static Vector3 clientPositionCurrent_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("clientPositionCurrent");
    public static void clientPositionCurrent_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("clientPositionCurrent", value);

    public static float clientPositionDelta_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("clientPositionDelta");
    public static void clientPositionDelta_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("clientPositionDelta", value);

    public static Quaternion clientRotation_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Quaternion>("clientRotation");
    public static void clientRotation_Set(this PlayerAvatar playeravatar, Quaternion value)
        => playeravatar.SetField("clientRotation", value);

    public static Quaternion clientRotationCurrent_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Quaternion>("clientRotationCurrent");
    public static void clientRotationCurrent_Set(this PlayerAvatar playeravatar, Quaternion value)
        => playeravatar.SetField("clientRotationCurrent", value);

    public static float clientRotationDelta_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("clientRotationDelta");
    public static void clientRotationDelta_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("clientRotationDelta", value);

    public static bool clientPhysRiding_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("clientPhysRiding");
    public static void clientPhysRiding_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("clientPhysRiding", value);

    public static int clientPhysRidingID_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<int>("clientPhysRidingID");
    public static void clientPhysRidingID_Set(this PlayerAvatar playeravatar, int value)
        => playeravatar.SetField("clientPhysRidingID", value);

    public static Vector3 clientPhysRidingPosition_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Vector3>("clientPhysRidingPosition");
    public static void clientPhysRidingPosition_Set(this PlayerAvatar playeravatar, Vector3 value)
        => playeravatar.SetField("clientPhysRidingPosition", value);

    public static Transform clientPhysRidingTransform_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Transform>("clientPhysRidingTransform");
    public static void clientPhysRidingTransform_Set(this PlayerAvatar playeravatar, Transform value)
        => playeravatar.SetField("clientPhysRidingTransform", value);

    public static bool spectating_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("spectating");
    public static void spectating_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("spectating", value);

    public static bool deadSet_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("deadSet");
    public static void deadSet_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("deadSet", value);

    public static float deadTime_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("deadTime");
    public static void deadTime_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("deadTime", value);

    public static float deadTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("deadTimer");
    public static void deadTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("deadTimer", value);

    public static float deadVoiceTime_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("deadVoiceTime");
    public static void deadVoiceTime_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("deadVoiceTime", value);

    public static float deadVoiceTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("deadVoiceTimer");
    public static void deadVoiceTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("deadVoiceTimer", value);

    public static float enemyVisionFreezeTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("enemyVisionFreezeTimer");
    public static void enemyVisionFreezeTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("enemyVisionFreezeTimer", value);

    public static Transform deadEnemyLookAtTransform_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<Transform>("deadEnemyLookAtTransform");
    public static void deadEnemyLookAtTransform_Set(this PlayerAvatar playeravatar, Transform value)
        => playeravatar.SetField("deadEnemyLookAtTransform", value);

    public static int steamIDshort_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<int>("steamIDshort");
    public static void steamIDshort_Set(this PlayerAvatar playeravatar, int value)
        => playeravatar.SetField("steamIDshort", value);

    public static PlayerAvatarCollision playerAvatarCollision_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<PlayerAvatarCollision>("playerAvatarCollision");
    public static void playerAvatarCollision_Set(this PlayerAvatar playeravatar, PlayerAvatarCollision value)
        => playeravatar.SetField("playerAvatarCollision", value);

    public static bool fallDamageResetState_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("fallDamageResetState");
    public static void fallDamageResetState_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("fallDamageResetState", value);

    public static bool fallDamageResetStatePrevious_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("fallDamageResetStatePrevious");
    public static void fallDamageResetStatePrevious_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("fallDamageResetStatePrevious", value);

    public static float fallDamageResetTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("fallDamageResetTimer");
    public static void fallDamageResetTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("fallDamageResetTimer", value);

    public static int playerPing_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<int>("playerPing");
    public static void playerPing_Set(this PlayerAvatar playeravatar, int value)
        => playeravatar.SetField("playerPing", value);

    public static float playerPingTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("playerPingTimer");
    public static void playerPingTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("playerPingTimer", value);

    public static bool quitApplication_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("quitApplication");
    public static void quitApplication_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("quitApplication", value);

    public static float overrrideAnimationSpeedTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overrrideAnimationSpeedTimer");
    public static void overrrideAnimationSpeedTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overrrideAnimationSpeedTimer", value);

    public static float overrrideAnimationSpeedTarget_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overrrideAnimationSpeedTarget");
    public static void overrrideAnimationSpeedTarget_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overrrideAnimationSpeedTarget", value);

    public static float overrrideAnimationSpeedIn_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overrrideAnimationSpeedIn");
    public static void overrrideAnimationSpeedIn_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overrrideAnimationSpeedIn", value);

    public static float overrrideAnimationSpeedOut_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overrrideAnimationSpeedOut");
    public static void overrrideAnimationSpeedOut_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overrrideAnimationSpeedOut", value);

    public static float overrideAnimationSpeedLerp_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overrideAnimationSpeedLerp");
    public static void overrideAnimationSpeedLerp_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overrideAnimationSpeedLerp", value);

    public static bool overrideAnimationSpeedActive_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("overrideAnimationSpeedActive");
    public static void overrideAnimationSpeedActive_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("overrideAnimationSpeedActive", value);

    public static float overrideAnimationSpeedTime_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overrideAnimationSpeedTime");
    public static void overrideAnimationSpeedTime_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overrideAnimationSpeedTime", value);

    public static SpringFloat overridePupilSizeSpring_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<SpringFloat>("overridePupilSizeSpring");
    public static void overridePupilSizeSpring_Set(this PlayerAvatar playeravatar, SpringFloat value)
        => playeravatar.SetField("overridePupilSizeSpring", value);

    public static bool overridePupilSizeActive_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("overridePupilSizeActive");
    public static void overridePupilSizeActive_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("overridePupilSizeActive", value);

    public static float overridePupilSizeTimer_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSizeTimer");
    public static void overridePupilSizeTimer_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSizeTimer", value);

    public static float overridePupilSizeTime_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSizeTime");
    public static void overridePupilSizeTime_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSizeTime", value);

    public static float overridePupilSizeMultiplier_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSizeMultiplier");
    public static void overridePupilSizeMultiplier_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSizeMultiplier", value);

    public static float overridePupilSizeMultiplierTarget_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSizeMultiplierTarget");
    public static void overridePupilSizeMultiplierTarget_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSizeMultiplierTarget", value);

    public static float overridePupilSpringSpeedIn_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSpringSpeedIn");
    public static void overridePupilSpringSpeedIn_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSpringSpeedIn", value);

    public static float overridePupilSpringDampIn_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSpringDampIn");
    public static void overridePupilSpringDampIn_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSpringDampIn", value);

    public static float overridePupilSpringSpeedOut_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSpringSpeedOut");
    public static void overridePupilSpringSpeedOut_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSpringSpeedOut", value);

    public static float overridePupilSpringDampOut_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<float>("overridePupilSpringDampOut");
    public static void overridePupilSpringDampOut_Set(this PlayerAvatar playeravatar, float value)
        => playeravatar.SetField("overridePupilSpringDampOut", value);

    public static int overridePupilSizePrio_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<int>("overridePupilSizePrio");
    public static void overridePupilSizePrio_Set(this PlayerAvatar playeravatar, int value)
        => playeravatar.SetField("overridePupilSizePrio", value);

    public static int upgradeMapPlayerCount_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<int>("upgradeMapPlayerCount");
    public static void upgradeMapPlayerCount_Set(this PlayerAvatar playeravatar, int value)
        => playeravatar.SetField("upgradeMapPlayerCount", value);

    public static bool levelAnimationCompleted_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<bool>("levelAnimationCompleted");
    public static void levelAnimationCompleted_Set(this PlayerAvatar playeravatar, bool value)
        => playeravatar.SetField("levelAnimationCompleted", value);

    public static WorldSpaceUIPlayerName worldSpaceUIPlayerName_Get(this PlayerAvatar playeravatar)
        => playeravatar.GetField<WorldSpaceUIPlayerName>("worldSpaceUIPlayerName");
    public static void worldSpaceUIPlayerName_Set(this PlayerAvatar playeravatar, WorldSpaceUIPlayerName value)
        => playeravatar.SetField("worldSpaceUIPlayerName", value);

}
