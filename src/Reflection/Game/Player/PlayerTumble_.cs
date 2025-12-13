using Photon.Pun;
using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Player;

public static class PlayerTumble_
{
    public static void Awake(this PlayerTumble playertumble)
        => playertumble.InvokeMethod(nameof(Awake));

    public static void Start(this PlayerTumble playertumble)
        => playertumble.InvokeMethod(nameof(Start));

    public static IEnumerator Setup(this PlayerTumble playertumble)
        => playertumble.GetCoroutine(nameof(Setup));

    public static void SetupDone(this PlayerTumble playertumble)
        => playertumble.InvokeMethod(nameof(SetupDone));

    public static void Update(this PlayerTumble playertumble)
        => playertumble.InvokeMethod(nameof(Update));

    public static void FixedUpdate(this PlayerTumble playertumble)
        => playertumble.InvokeMethod(nameof(FixedUpdate));

    public static void SetPosition(this PlayerTumble playertumble)
        => playertumble.InvokeMethod(nameof(SetPosition));

    public static void BreakFree(this PlayerTumble playertumble, Vector3 _direction)
        => playertumble.InvokeMethod(nameof(BreakFree), _direction);

    public static void BreakFreeRPC(this PlayerTumble playertumble, Vector3 _direction)
        => playertumble.InvokeMethod(nameof(BreakFreeRPC), _direction);

    public static void OnDrawGizmos(this PlayerTumble playertumble)
        => playertumble.InvokeMethod(nameof(OnDrawGizmos));

    public static bool setup_Get(this PlayerTumble playertumble)
        => playertumble.GetField<bool>("setup");
    public static void setup_Set(this PlayerTumble playertumble, bool value)
        => playertumble.SetField("setup", value);

    public static float customGravityOverrideTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("customGravityOverrideTimer");
    public static void customGravityOverrideTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("customGravityOverrideTimer", value);

    public static Rigidbody rb_Get(this PlayerTumble playertumble)
        => playertumble.GetField<Rigidbody>("rb");
    public static void rb_Set(this PlayerTumble playertumble, Rigidbody value)
        => playertumble.SetField("rb", value);

    public static PhysGrabObject physGrabObject_Get(this PlayerTumble playertumble)
        => playertumble.GetField<PhysGrabObject>("physGrabObject");
    public static void physGrabObject_Set(this PlayerTumble playertumble, PhysGrabObject value)
        => playertumble.SetField("physGrabObject", value);

    public static PhotonView photonView_Get(this PlayerTumble playertumble)
        => playertumble.GetField<PhotonView>("photonView");
    public static void photonView_Set(this PlayerTumble playertumble, PhotonView value)
        => playertumble.SetField("photonView", value);

    public static bool isTumbling_Get(this PlayerTumble playertumble)
        => playertumble.GetField<bool>("isTumbling");
    public static void isTumbling_Set(this PlayerTumble playertumble, bool value)
        => playertumble.SetField("isTumbling", value);

    public static bool isTumblingPrevious_Get(this PlayerTumble playertumble)
        => playertumble.GetField<bool>("isTumblingPrevious");
    public static void isTumblingPrevious_Set(this PlayerTumble playertumble, bool value)
        => playertumble.SetField("isTumblingPrevious", value);

    public static float tumbleSetTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("tumbleSetTimer");
    public static void tumbleSetTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("tumbleSetTimer", value);

    public static float notMovingTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("notMovingTimer");
    public static void notMovingTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("notMovingTimer", value);

    public static Vector3 notMovingPositionLast_Get(this PlayerTumble playertumble)
        => playertumble.GetField<Vector3>("notMovingPositionLast");
    public static void notMovingPositionLast_Set(this PlayerTumble playertumble, Vector3 value)
        => playertumble.SetField("notMovingPositionLast", value);

    public static Vector3 tumbleForce_Get(this PlayerTumble playertumble)
        => playertumble.GetField<Vector3>("tumbleForce");
    public static void tumbleForce_Set(this PlayerTumble playertumble, Vector3 value)
        => playertumble.SetField("tumbleForce", value);

    public static Vector3 tumbleTorque_Get(this PlayerTumble playertumble)
        => playertumble.GetField<Vector3>("tumbleTorque");
    public static void tumbleTorque_Set(this PlayerTumble playertumble, Vector3 value)
        => playertumble.SetField("tumbleTorque", value);

    public static float tumbleForceTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("tumbleForceTimer");
    public static void tumbleForceTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("tumbleForceTimer", value);

    public static float tumbleOverrideTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("tumbleOverrideTimer");
    public static void tumbleOverrideTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("tumbleOverrideTimer", value);

    public static bool tumbleOverride_Get(this PlayerTumble playertumble)
        => playertumble.GetField<bool>("tumbleOverride");
    public static void tumbleOverride_Set(this PlayerTumble playertumble, bool value)
        => playertumble.SetField("tumbleOverride", value);

    public static bool tumbleOverridePrevious_Get(this PlayerTumble playertumble)
        => playertumble.GetField<bool>("tumbleOverridePrevious");
    public static void tumbleOverridePrevious_Set(this PlayerTumble playertumble, bool value)
        => playertumble.SetField("tumbleOverridePrevious", value);

    public static float lookAtLerp_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("lookAtLerp");
    public static void lookAtLerp_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("lookAtLerp", value);

    public static float tumbleMoveSoundTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("tumbleMoveSoundTimer");
    public static void tumbleMoveSoundTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("tumbleMoveSoundTimer", value);

    public static float tumbleMoveSoundSpeed_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("tumbleMoveSoundSpeed");
    public static void tumbleMoveSoundSpeed_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("tumbleMoveSoundSpeed", value);

    public static int tumbleLaunch_Get(this PlayerTumble playertumble)
        => playertumble.GetField<int>("tumbleLaunch");
    public static void tumbleLaunch_Set(this PlayerTumble playertumble, int value)
        => playertumble.SetField("tumbleLaunch", value);

    public static float overrideEnemyHurtTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("overrideEnemyHurtTimer");
    public static void overrideEnemyHurtTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("overrideEnemyHurtTimer", value);

    public static float impactHurtTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("impactHurtTimer");
    public static void impactHurtTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("impactHurtTimer", value);

    public static int impactHurtDamage_Get(this PlayerTumble playertumble)
        => playertumble.GetField<int>("impactHurtDamage");
    public static void impactHurtDamage_Set(this PlayerTumble playertumble, int value)
        => playertumble.SetField("impactHurtDamage", value);

    public static float hurtColliderPauseTimer_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("hurtColliderPauseTimer");
    public static void hurtColliderPauseTimer_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("hurtColliderPauseTimer", value);

    public static float breakFreeCooldown_Get(this PlayerTumble playertumble)
        => playertumble.GetField<float>("breakFreeCooldown");
    public static void breakFreeCooldown_Set(this PlayerTumble playertumble, float value)
        => playertumble.SetField("breakFreeCooldown", value);

}
