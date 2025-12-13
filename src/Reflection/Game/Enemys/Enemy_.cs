using Photon.Pun;
using REPX.Extensions;
using UnityEngine;

namespace REPX.Reflection.Game.Enemys;

public static class Enemy_
{
    public static void Awake(this Enemy enemy)
        => enemy.InvokeMethod(nameof(Awake));

    public static void Start(this Enemy enemy)
        => enemy.InvokeMethod(nameof(Start));

    public static void Update(this Enemy enemy)
        => enemy.InvokeMethod(nameof(Update));

    public static void EnemyTeleportedRPC(this Enemy enemy, Vector3 teleportPosition)
        => enemy.InvokeMethod(nameof(EnemyTeleportedRPC), teleportPosition);

    public static PhotonView PhotonView_Get(this Enemy enemy)
        => enemy.GetField<PhotonView>("PhotonView");
    public static void PhotonView_Set(this Enemy enemy, PhotonView value)
        => enemy.SetField("PhotonView", value);

    public static EnemyParent EnemyParent_Get(this Enemy enemy)
        => enemy.GetField<EnemyParent>("EnemyParent");
    public static void EnemyParent_Set(this Enemy enemy, EnemyParent value)
        => enemy.SetField("EnemyParent", value);

    public static bool MasterClient_Get(this Enemy enemy)
        => enemy.GetField<bool>("MasterClient");
    public static void MasterClient_Set(this Enemy enemy, bool value)
        => enemy.SetField("MasterClient", value);

    public static EnemyState PreviousState_Get(this Enemy enemy)
        => enemy.GetField<EnemyState>("PreviousState");
    public static void PreviousState_Set(this Enemy enemy, EnemyState value)
        => enemy.SetField("PreviousState", value);

    public static int CurrentStateIndex_Get(this Enemy enemy)
        => enemy.GetField<int>("CurrentStateIndex");
    public static void CurrentStateIndex_Set(this Enemy enemy, int value)
        => enemy.SetField("CurrentStateIndex", value);

    public static LayerMask VisionMask_Get(this Enemy enemy)
        => enemy.GetField<LayerMask>("VisionMask");
    public static void VisionMask_Set(this Enemy enemy, LayerMask value)
        => enemy.SetField("VisionMask", value);

    public static Vector3 PositionTarget_Get(this Enemy enemy)
        => enemy.GetField<Vector3>("PositionTarget");
    public static void PositionTarget_Set(this Enemy enemy, Vector3 value)
        => enemy.SetField("PositionTarget", value);

    public static float PositionDistance_Get(this Enemy enemy)
        => enemy.GetField<float>("PositionDistance");
    public static void PositionDistance_Set(this Enemy enemy, float value)
        => enemy.SetField("PositionDistance", value);

    public static int StuckCount_Get(this Enemy enemy)
        => enemy.GetField<int>("StuckCount");
    public static void StuckCount_Set(this Enemy enemy, int value)
        => enemy.SetField("StuckCount", value);

    public static EnemyVision Vision_Get(this Enemy enemy)
        => enemy.GetField<EnemyVision>("Vision");
    public static void Vision_Set(this Enemy enemy, EnemyVision value)
        => enemy.SetField("Vision", value);

    public static bool HasVision_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasVision");
    public static void HasVision_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasVision", value);

    public static EnemyPlayerDistance PlayerDistance_Get(this Enemy enemy)
        => enemy.GetField<EnemyPlayerDistance>("PlayerDistance");
    public static void PlayerDistance_Set(this Enemy enemy, EnemyPlayerDistance value)
        => enemy.SetField("PlayerDistance", value);

    public static bool HasPlayerDistance_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasPlayerDistance");
    public static void HasPlayerDistance_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasPlayerDistance", value);

    public static EnemyOnScreen OnScreen_Get(this Enemy enemy)
        => enemy.GetField<EnemyOnScreen>("OnScreen");
    public static void OnScreen_Set(this Enemy enemy, EnemyOnScreen value)
        => enemy.SetField("OnScreen", value);

    public static bool HasOnScreen_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasOnScreen");
    public static void HasOnScreen_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasOnScreen", value);

    public static EnemyPlayerRoom PlayerRoom_Get(this Enemy enemy)
        => enemy.GetField<EnemyPlayerRoom>("PlayerRoom");
    public static void PlayerRoom_Set(this Enemy enemy, EnemyPlayerRoom value)
        => enemy.SetField("PlayerRoom", value);

    public static bool HasPlayerRoom_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasPlayerRoom");
    public static void HasPlayerRoom_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasPlayerRoom", value);

    public static EnemyRigidbody Rigidbody_Get(this Enemy enemy)
        => enemy.GetField<EnemyRigidbody>("Rigidbody");
    public static void Rigidbody_Set(this Enemy enemy, EnemyRigidbody value)
        => enemy.SetField("Rigidbody", value);

    public static bool HasRigidbody_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasRigidbody");
    public static void HasRigidbody_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasRigidbody", value);

    public static EnemyNavMeshAgent NavMeshAgent_Get(this Enemy enemy)
        => enemy.GetField<EnemyNavMeshAgent>("NavMeshAgent");
    public static void NavMeshAgent_Set(this Enemy enemy, EnemyNavMeshAgent value)
        => enemy.SetField("NavMeshAgent", value);

    public static bool HasNavMeshAgent_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasNavMeshAgent");
    public static void HasNavMeshAgent_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasNavMeshAgent", value);

    public static EnemyAttackStuckPhysObject AttackStuckPhysObject_Get(this Enemy enemy)
        => enemy.GetField<EnemyAttackStuckPhysObject>("AttackStuckPhysObject");
    public static void AttackStuckPhysObject_Set(this Enemy enemy, EnemyAttackStuckPhysObject value)
        => enemy.SetField("AttackStuckPhysObject", value);

    public static bool HasAttackPhysObject_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasAttackPhysObject");
    public static void HasAttackPhysObject_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasAttackPhysObject", value);

    public static EnemyStateInvestigate StateInvestigate_Get(this Enemy enemy)
        => enemy.GetField<EnemyStateInvestigate>("StateInvestigate");
    public static void StateInvestigate_Set(this Enemy enemy, EnemyStateInvestigate value)
        => enemy.SetField("StateInvestigate", value);

    public static bool HasStateInvestigate_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasStateInvestigate");
    public static void HasStateInvestigate_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasStateInvestigate", value);

    public static EnemyStateChaseBegin StateChaseBegin_Get(this Enemy enemy)
        => enemy.GetField<EnemyStateChaseBegin>("StateChaseBegin");
    public static void StateChaseBegin_Set(this Enemy enemy, EnemyStateChaseBegin value)
        => enemy.SetField("StateChaseBegin", value);

    public static bool HasStateChaseBegin_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasStateChaseBegin");
    public static void HasStateChaseBegin_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasStateChaseBegin", value);

    public static EnemyStateChase StateChase_Get(this Enemy enemy)
        => enemy.GetField<EnemyStateChase>("StateChase");
    public static void StateChase_Set(this Enemy enemy, EnemyStateChase value)
        => enemy.SetField("StateChase", value);

    public static bool HasStateChase_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasStateChase");
    public static void HasStateChase_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasStateChase", value);

    public static EnemyStateLookUnder StateLookUnder_Get(this Enemy enemy)
        => enemy.GetField<EnemyStateLookUnder>("StateLookUnder");
    public static void StateLookUnder_Set(this Enemy enemy, EnemyStateLookUnder value)
        => enemy.SetField("StateLookUnder", value);

    public static bool HasStateLookUnder_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasStateLookUnder");
    public static void HasStateLookUnder_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasStateLookUnder", value);

    public static EnemyStateDespawn StateDespawn_Get(this Enemy enemy)
        => enemy.GetField<EnemyStateDespawn>("StateDespawn");
    public static void StateDespawn_Set(this Enemy enemy, EnemyStateDespawn value)
        => enemy.SetField("StateDespawn", value);

    public static bool HasStateDespawn_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasStateDespawn");
    public static void HasStateDespawn_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasStateDespawn", value);

    public static EnemyStateSpawn StateSpawn_Get(this Enemy enemy)
        => enemy.GetField<EnemyStateSpawn>("StateSpawn");
    public static void StateSpawn_Set(this Enemy enemy, EnemyStateSpawn value)
        => enemy.SetField("StateSpawn", value);

    public static bool HasStateSpawn_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasStateSpawn");
    public static void HasStateSpawn_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasStateSpawn", value);

    public static bool Stunned_Get(this Enemy enemy)
        => enemy.GetField<bool>("Stunned");
    public static void Stunned_Set(this Enemy enemy, bool value)
        => enemy.SetField("Stunned", value);

    public static EnemyStateStunned StateStunned_Get(this Enemy enemy)
        => enemy.GetField<EnemyStateStunned>("StateStunned");
    public static void StateStunned_Set(this Enemy enemy, EnemyStateStunned value)
        => enemy.SetField("StateStunned", value);

    public static bool HasStateStunned_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasStateStunned");
    public static void HasStateStunned_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasStateStunned", value);

    public static EnemyGrounded Grounded_Get(this Enemy enemy)
        => enemy.GetField<EnemyGrounded>("Grounded");
    public static void Grounded_Set(this Enemy enemy, EnemyGrounded value)
        => enemy.SetField("Grounded", value);

    public static bool HasGrounded_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasGrounded");
    public static void HasGrounded_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasGrounded", value);

    public static EnemyJump Jump_Get(this Enemy enemy)
        => enemy.GetField<EnemyJump>("Jump");
    public static void Jump_Set(this Enemy enemy, EnemyJump value)
        => enemy.SetField("Jump", value);

    public static bool HasJump_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasJump");
    public static void HasJump_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasJump", value);

    public static EnemyHealth Health_Get(this Enemy enemy)
        => enemy.GetField<EnemyHealth>("Health");
    public static void Health_Set(this Enemy enemy, EnemyHealth value)
        => enemy.SetField("Health", value);

    public static bool HasHealth_Get(this Enemy enemy)
        => enemy.GetField<bool>("HasHealth");
    public static void HasHealth_Set(this Enemy enemy, bool value)
        => enemy.SetField("HasHealth", value);

    public static PlayerAvatar TargetPlayerAvatar_Get(this Enemy enemy)
        => enemy.GetField<PlayerAvatar>("TargetPlayerAvatar");
    public static void TargetPlayerAvatar_Set(this Enemy enemy, PlayerAvatar value)
        => enemy.SetField("TargetPlayerAvatar", value);

    public static int TargetPlayerViewID_Get(this Enemy enemy)
        => enemy.GetField<int>("TargetPlayerViewID");
    public static void TargetPlayerViewID_Set(this Enemy enemy, int value)
        => enemy.SetField("TargetPlayerViewID", value);

    public static float TeleportedTimer_Get(this Enemy enemy)
        => enemy.GetField<float>("TeleportedTimer");
    public static void TeleportedTimer_Set(this Enemy enemy, float value)
        => enemy.SetField("TeleportedTimer", value);

    public static Vector3 TeleportPosition_Get(this Enemy enemy)
        => enemy.GetField<Vector3>("TeleportPosition");
    public static void TeleportPosition_Set(this Enemy enemy, Vector3 value)
        => enemy.SetField("TeleportPosition", value);

    public static float ChaseTimer_Get(this Enemy enemy)
        => enemy.GetField<float>("ChaseTimer");
    public static void ChaseTimer_Set(this Enemy enemy, float value)
        => enemy.SetField("ChaseTimer", value);

    public static float DisableChaseTimer_Get(this Enemy enemy)
        => enemy.GetField<float>("DisableChaseTimer");
    public static void DisableChaseTimer_Set(this Enemy enemy, float value)
        => enemy.SetField("DisableChaseTimer", value);

    public static PhotonTransformView photonTransformView_Get(this Enemy enemy)
        => enemy.GetField<PhotonTransformView>("photonTransformView");
    public static void photonTransformView_Set(this Enemy enemy, PhotonTransformView value)
        => enemy.SetField("photonTransformView", value);

    public static Vector3 moveDirection_Get(this Enemy enemy)
        => enemy.GetField<Vector3>("moveDirection");
    public static void moveDirection_Set(this Enemy enemy, Vector3 value)
        => enemy.SetField("moveDirection", value);

}
