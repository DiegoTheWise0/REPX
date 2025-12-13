using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Player;

public static class PlayerController_
{
    public static void Awake(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(Awake));

    public static void OnCollisionEnter(this PlayerController playercontroller, Collision other)
        => playercontroller.InvokeMethod(nameof(OnCollisionEnter), other);

    public static void Start(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(Start));

    public static IEnumerator LateStart(this PlayerController playercontroller)
        => playercontroller.GetCoroutine(nameof(LateStart));

    public static void OverrideSpeedTick(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(OverrideSpeedTick));

    public static void OverrideSpeedLogic(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(OverrideSpeedLogic));

    public static void OverrideTimeScaleTick(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(OverrideTimeScaleTick));

    public static void OverrideTimeScaleLogic(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(OverrideTimeScaleLogic));

    public static void OverrideLookSpeedTick(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(OverrideLookSpeedTick));

    public static void OverrideLookSpeedLogic(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(OverrideLookSpeedLogic));

    public static void OverrideVoicePitchTick(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(OverrideVoicePitchTick));

    public static void FixedUpdate(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(FixedUpdate));

    public static void Update(this PlayerController playercontroller)
        => playercontroller.InvokeMethod(nameof(Update));

    public static bool previousCrouchingState_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("previousCrouchingState");
    public static void previousCrouchingState_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("previousCrouchingState", value);

    public static bool previousCrawlingState_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("previousCrawlingState");
    public static void previousCrawlingState_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("previousCrawlingState", value);

    public static bool previousSprintingState_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("previousSprintingState");
    public static void previousSprintingState_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("previousSprintingState", value);

    public static bool previousSlidingState_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("previousSlidingState");
    public static void previousSlidingState_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("previousSlidingState", value);

    public static bool previousMovingState_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("previousMovingState");
    public static void previousMovingState_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("previousMovingState", value);

    public static bool GroundedPrevious_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("GroundedPrevious");
    public static void GroundedPrevious_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("GroundedPrevious", value);

    public static bool CanLand_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("CanLand");
    public static void CanLand_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("CanLand", value);

    public static float landCooldown_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("landCooldown");
    public static void landCooldown_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("landCooldown", value);

    public static Vector3 VelocityRelativeNew_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("VelocityRelativeNew");
    public static void VelocityRelativeNew_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("VelocityRelativeNew", value);

    public static bool VelocityIdle_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("VelocityIdle");
    public static void VelocityIdle_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("VelocityIdle", value);

    public static Vector3 VelocityImpulse_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("VelocityImpulse");
    public static void VelocityImpulse_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("VelocityImpulse", value);

    public static float SprintSpeedCurrent_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("SprintSpeedCurrent");
    public static void SprintSpeedCurrent_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("SprintSpeedCurrent", value);

    public static float SprintedTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("SprintedTimer");
    public static void SprintedTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("SprintedTimer", value);

    public static float SprintDrainTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("SprintDrainTimer");
    public static void SprintDrainTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("SprintDrainTimer", value);

    public static float CrouchActiveTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("CrouchActiveTimer");
    public static void CrouchActiveTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("CrouchActiveTimer", value);

    public static float CrouchInactiveTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("CrouchInactiveTimer");
    public static void CrouchInactiveTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("CrouchInactiveTimer", value);

    public static float SlideTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("SlideTimer");
    public static void SlideTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("SlideTimer", value);

    public static Vector3 SlideDirection_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("SlideDirection");
    public static void SlideDirection_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("SlideDirection", value);

    public static Vector3 SlideDirectionCurrent_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("SlideDirectionCurrent");
    public static void SlideDirectionCurrent_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("SlideDirectionCurrent", value);

    public static bool CanSlide_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("CanSlide");
    public static void CanSlide_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("CanSlide", value);

    public static int JumpExtra_Get(this PlayerController playercontroller)
        => playercontroller.GetField<int>("JumpExtra");
    public static void JumpExtra_Set(this PlayerController playercontroller, int value)
        => playercontroller.SetField("JumpExtra", value);

    public static int JumpExtraCurrent_Get(this PlayerController playercontroller)
        => playercontroller.GetField<int>("JumpExtraCurrent");
    public static void JumpExtraCurrent_Set(this PlayerController playercontroller, int value)
        => playercontroller.SetField("JumpExtraCurrent", value);

    public static bool JumpFirst_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("JumpFirst");
    public static void JumpFirst_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("JumpFirst", value);

    public static bool JumpImpulse_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("JumpImpulse");
    public static void JumpImpulse_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("JumpImpulse", value);

    public static float JumpCooldown_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("JumpCooldown");
    public static void JumpCooldown_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("JumpCooldown", value);

    public static float JumpGroundedBuffer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("JumpGroundedBuffer");
    public static void JumpGroundedBuffer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("JumpGroundedBuffer", value);

    public static List<PhysGrabObject> JumpGroundedObjects_Get(this PlayerController playercontroller)
        => playercontroller.GetField<List<PhysGrabObject>>("JumpGroundedObjects");
    public static void JumpGroundedObjects_Set(this PlayerController playercontroller, List<PhysGrabObject> value)
        => playercontroller.SetField("JumpGroundedObjects", value);

    public static float JumpInputBuffer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("JumpInputBuffer");
    public static void JumpInputBuffer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("JumpInputBuffer", value);

    public static float sprintRechargeTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("sprintRechargeTimer");
    public static void sprintRechargeTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("sprintRechargeTimer", value);

    public static float sprintRechargeTime_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("sprintRechargeTime");
    public static void sprintRechargeTime_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("sprintRechargeTime", value);

    public static float sprintRechargeAmount_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("sprintRechargeAmount");
    public static void sprintRechargeAmount_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("sprintRechargeAmount", value);

    public static float movingResetTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("movingResetTimer");
    public static void movingResetTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("movingResetTimer", value);

    public static Vector3 positionPrevious_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("positionPrevious");
    public static void positionPrevious_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("positionPrevious", value);

    public static Vector3 MoveForceDirection_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("MoveForceDirection");
    public static void MoveForceDirection_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("MoveForceDirection", value);

    public static float MoveForceAmount_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("MoveForceAmount");
    public static void MoveForceAmount_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("MoveForceAmount", value);

    public static float MoveForceTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("MoveForceTimer");
    public static void MoveForceTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("MoveForceTimer", value);

    public static float InputDisableTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("InputDisableTimer");
    public static void InputDisableTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("InputDisableTimer", value);

    public static float MoveMultiplier_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("MoveMultiplier");
    public static void MoveMultiplier_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("MoveMultiplier", value);

    public static float MoveMultiplierTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("MoveMultiplierTimer");
    public static void MoveMultiplierTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("MoveMultiplierTimer", value);

    public static string playerName_Get(this PlayerController playercontroller)
        => playercontroller.GetField<string>("playerName");
    public static void playerName_Set(this PlayerController playercontroller, string value)
        => playercontroller.SetField("playerName", value);

    public static string playerSteamID_Get(this PlayerController playercontroller)
        => playercontroller.GetField<string>("playerSteamID");
    public static void playerSteamID_Set(this PlayerController playercontroller, string value)
        => playercontroller.SetField("playerSteamID", value);

    public static float overrideSpeedTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideSpeedTimer");
    public static void overrideSpeedTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideSpeedTimer", value);

    public static float overrideSpeedMultiplier_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideSpeedMultiplier");
    public static void overrideSpeedMultiplier_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideSpeedMultiplier", value);

    public static float overrideLookSpeedTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideLookSpeedTimer");
    public static void overrideLookSpeedTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideLookSpeedTimer", value);

    public static float overrideLookSpeedTarget_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideLookSpeedTarget");
    public static void overrideLookSpeedTarget_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideLookSpeedTarget", value);

    public static float overrideLookSpeedTimeIn_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideLookSpeedTimeIn");
    public static void overrideLookSpeedTimeIn_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideLookSpeedTimeIn", value);

    public static float overrideLookSpeedTimeOut_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideLookSpeedTimeOut");
    public static void overrideLookSpeedTimeOut_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideLookSpeedTimeOut", value);

    public static float overrideLookSpeedLerp_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideLookSpeedLerp");
    public static void overrideLookSpeedLerp_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideLookSpeedLerp", value);

    public static float overrideLookSpeedProgress_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideLookSpeedProgress");
    public static void overrideLookSpeedProgress_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideLookSpeedProgress", value);

    public static float overrideVoicePitchTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideVoicePitchTimer");
    public static void overrideVoicePitchTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideVoicePitchTimer", value);

    public static float overrideVoicePitchMultiplier_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideVoicePitchMultiplier");
    public static void overrideVoicePitchMultiplier_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideVoicePitchMultiplier", value);

    public static float overrideTimeScaleTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideTimeScaleTimer");
    public static void overrideTimeScaleTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideTimeScaleTimer", value);

    public static float overrideTimeScaleMultiplier_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("overrideTimeScaleMultiplier");
    public static void overrideTimeScaleMultiplier_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("overrideTimeScaleMultiplier", value);

    public static Vector3 originalVelocity_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("originalVelocity");
    public static void originalVelocity_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("originalVelocity", value);

    public static Vector3 originalAngularVelocity_Get(this PlayerController playercontroller)
        => playercontroller.GetField<Vector3>("originalAngularVelocity");
    public static void originalAngularVelocity_Set(this PlayerController playercontroller, Vector3 value)
        => playercontroller.SetField("originalAngularVelocity", value);

    public static float antiGravityTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("antiGravityTimer");
    public static void antiGravityTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("antiGravityTimer", value);

    public static float featherTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("featherTimer");
    public static void featherTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("featherTimer", value);

    public static float deathSeenTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("deathSeenTimer");
    public static void deathSeenTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("deathSeenTimer", value);

    public static float tumbleInputDisableTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("tumbleInputDisableTimer");
    public static void tumbleInputDisableTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("tumbleInputDisableTimer", value);

    public static float kinematicTimer_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("kinematicTimer");
    public static void kinematicTimer_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("kinematicTimer", value);

    public static bool toggleSprint_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("toggleSprint");
    public static void toggleSprint_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("toggleSprint", value);

    public static bool toggleCrouch_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("toggleCrouch");
    public static void toggleCrouch_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("toggleCrouch", value);

    public static float rbOriginalMass_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("rbOriginalMass");
    public static void rbOriginalMass_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("rbOriginalMass", value);

    public static float rbOriginalDrag_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("rbOriginalDrag");
    public static void rbOriginalDrag_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("rbOriginalDrag", value);

    public static float playerOriginalMoveSpeed_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("playerOriginalMoveSpeed");
    public static void playerOriginalMoveSpeed_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("playerOriginalMoveSpeed", value);

    public static float playerOriginalCustomGravity_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("playerOriginalCustomGravity");
    public static void playerOriginalCustomGravity_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("playerOriginalCustomGravity", value);

    public static float playerOriginalSprintSpeed_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("playerOriginalSprintSpeed");
    public static void playerOriginalSprintSpeed_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("playerOriginalSprintSpeed", value);

    public static float playerOriginalCrouchSpeed_Get(this PlayerController playercontroller)
        => playercontroller.GetField<float>("playerOriginalCrouchSpeed");
    public static void playerOriginalCrouchSpeed_Set(this PlayerController playercontroller, float value)
        => playercontroller.SetField("playerOriginalCrouchSpeed", value);

    public static bool debugSlow_Get(this PlayerController playercontroller)
        => playercontroller.GetField<bool>("debugSlow");
    public static void debugSlow_Set(this PlayerController playercontroller, bool value)
        => playercontroller.SetField("debugSlow", value);

}
