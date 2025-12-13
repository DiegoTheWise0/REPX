using Photon.Pun;
using REPX.Extensions;
using UnityEngine;

namespace REPX.Reflection.Game.Player;

public static class PlayerVisionTarget_
{
    public static void Awake(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.InvokeMethod(nameof(Awake));

    public static void Start(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.InvokeMethod(nameof(Start));

    public static void Update(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.InvokeMethod(nameof(Update));

    public static void OnDrawGizmos(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.InvokeMethod(nameof(OnDrawGizmos));

    public static PhotonView PhotonView_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<PhotonView>("PhotonView");
    public static void PhotonView_Set(this PlayerVisionTarget playervisiontarget, PhotonView value)
        => playervisiontarget.SetField("PhotonView", value);

    public static PlayerAvatar PlayerAvatar_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<PlayerAvatar>("PlayerAvatar");
    public static void PlayerAvatar_Set(this PlayerVisionTarget playervisiontarget, PlayerAvatar value)
        => playervisiontarget.SetField("PlayerAvatar", value);

    public static PlayerController PlayerController_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<PlayerController>("PlayerController");
    public static void PlayerController_Set(this PlayerVisionTarget playervisiontarget, PlayerController value)
        => playervisiontarget.SetField("PlayerController", value);

    public static Camera MainCamera_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<Camera>("MainCamera");
    public static void MainCamera_Set(this PlayerVisionTarget playervisiontarget, Camera value)
        => playervisiontarget.SetField("MainCamera", value);

    public static float TargetPosition_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<float>("TargetPosition");
    public static void TargetPosition_Set(this PlayerVisionTarget playervisiontarget, float value)
        => playervisiontarget.SetField("TargetPosition", value);

    public static Quaternion TargetRotation_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<Quaternion>("TargetRotation");
    public static void TargetRotation_Set(this PlayerVisionTarget playervisiontarget, Quaternion value)
        => playervisiontarget.SetField("TargetRotation", value);

    public static float CurrentPosition_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<float>("CurrentPosition");
    public static void CurrentPosition_Set(this PlayerVisionTarget playervisiontarget, float value)
        => playervisiontarget.SetField("CurrentPosition", value);

    public static Quaternion CurrentRotation_Get(this PlayerVisionTarget playervisiontarget)
        => playervisiontarget.GetField<Quaternion>("CurrentRotation");
    public static void CurrentRotation_Set(this PlayerVisionTarget playervisiontarget, Quaternion value)
        => playervisiontarget.SetField("CurrentRotation", value);

}