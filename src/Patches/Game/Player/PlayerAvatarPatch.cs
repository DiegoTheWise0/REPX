using HarmonyLib;
using Photon.Pun;
using REPX.Data;
using REPX.Extensions;
using REPX.Modules;
using REPX.Reflection.Game.Player;
using Unity.VisualScripting;
using UnityEngine;

namespace REPX.Patches.Game.Player;

[HarmonyPatch(typeof(PlayerAvatar))]
internal class PlayerAvatarPatch
{
    private static bool _posNeedsToUpdate;

    [HarmonyPatch(nameof(PlayerAvatar_.Awake))]
    [HarmonyPostfix]
    private static void Start_Postfix(PlayerAvatar __instance)
    {
        __instance.AddComponent<ExtendedPlayerData>();
    }

    [HarmonyPatch(nameof(PlayerAvatar_.Update))]
    [HarmonyPostfix]
    private static void FixedUpdate_Postfix(PlayerAvatar __instance)
    {
        if (__instance.isLocal_Get())
        {
            if (Settings.HasInit)
            {
                if (Settings.Instance.SettingsData.b_FakePing)
                {
                    __instance.playerPing_Set(Settings.Instance.SettingsData.i_FakePingNum);
                }

                if (Settings.Instance.SettingsData.b_Invulnerable)
                {
                    __instance.transform.position += new Vector3(0f, -5f, 0f);
                }
            }

            if (CheatGUI.Instance._hasFakeDisconnect && SemiFunc.RunIsLevel() && GameDirector.instance.PlayerList.Count > 1)
            {
                if (GameDirector.instance.currentState == GameDirector.gameState.Main && !PlayerAvatar.instance.deadSet_Get())
                {
                    PlayerAvatar.instance.deadSet_Set(true);
                    GameDirector.instance.currentState = GameDirector.gameState.Death;
                }
            }
        }
    }

    [HarmonyPatch(nameof(PlayerAvatar.OnPhotonSerializeView))]
    [HarmonyPrefix]
    private static bool OnPhotonSerializeView_Prefix(PlayerAvatar __instance, PhotonStream stream)
    {
        if (!__instance.isLocal_Get()) return true;

        if (stream.IsWriting)
        {
            stream.SendNext(__instance.isCrouching_Get());
            stream.SendNext(__instance.isSprinting_Get());
            stream.SendNext(__instance.isCrawling_Get());
            stream.SendNext(__instance.isSliding_Get());
            stream.SendNext(__instance.isMoving_Get());
            stream.SendNext(__instance.isGrounded_Get());
            stream.SendNext(__instance.Interact_Get());
            stream.SendNext(__instance.InputDirection_Get());
            stream.SendNext(PlayerController.instance.VelocityRelative);
            stream.SendNext(__instance.rbVelocityRaw_Get());

            if (!Settings.Instance.SettingsData.b_Invisibility)
            {
                stream.SendNext(PlayerController.instance.transform.position);
                stream.SendNext(PlayerController.instance.transform.rotation);
                stream.SendNext(__instance.localCameraPosition_Get());
                stream.SendNext(__instance.localCameraRotation_Get());
            }
            else
            {
                stream.SendNext(new Vector3(0f, 100000f, 0f)); // player pos
                stream.SendNext(new Quaternion()); // player rot
                stream.SendNext(new Vector3(0f, 100000f, 0f)); // cam pos
                stream.SendNext(new Quaternion()); // cam rot
            }

            stream.SendNext(PlayerController.instance.CollisionGrounded.physRiding);
            stream.SendNext(PlayerController.instance.CollisionGrounded.physRidingID);
            stream.SendNext(PlayerController.instance.CollisionGrounded.physRidingPosition);
            stream.SendNext(__instance.flashlightLightAim.clientAimPoint);
            stream.SendNext(__instance.playerPing_Get());
            return false;
        }

        return true;
    }

    [HarmonyPatch(nameof(PlayerAvatar_.AddToStatsManager))]
    [HarmonyPrefix]
    private static bool AddToStatsManager_Prefix(PlayerAvatar __instance)
    {
        if (!Settings.Instance.SettingsData.b_Spoofing) return true;

        bool check = __instance.isLocal_Get();
        string name = !check ? SemiFunc.PlayerGetName(__instance) : Settings.Instance.SettingsData.s_SpoofedName;
        string steamId = Settings.Instance.SettingsData.s_SpoofedSteamId;
        if (GameManager.Multiplayer() && GameManager.instance.localTest)
        {
            int num = 0;
            var playerList = PhotonNetwork.PlayerList;
            for (int i = 0; i < playerList.Length; i++)
            {
                if (playerList[i].IsLocal)
                {
                    name = name + " " + num.ToString();
                    steamId += num.ToString();
                }
                num++;
            }
        }
        if (GameManager.Multiplayer())
        {
            if (__instance.photonView.IsMine)
            {
                __instance.photonView.RPC("AddToStatsManagerRPC", RpcTarget.AllBuffered, new object[]
                {
                    name,
                    steamId
                });
                return false;
            }
        }
        else
        {
            __instance.AddToStatsManagerRPC(name, steamId);
        }

        return false;
    }

    [HarmonyPatch(nameof(PlayerAvatar_.AddToStatsManager))]
    [HarmonyPostfix]
    private static void AddToStatsManager_Postfix(/*PlayerAvatar __instance*/)
    {
        if (Settings.Instance.SettingsData.b_FakeDisconnect)
        {
            PlayerAvatarExtension.SetFakeDisconnect();
        }
    }

    [HarmonyPatch(nameof(PlayerAvatar.PlayerDeath))]
    [HarmonyPrefix]
    private static bool PlayerDeath_Prefix(PlayerAvatar __instance)
    {
        if (Settings.Instance.SettingsData.b_GodMode && __instance.isLocal_Get())
        {
            return false;
        }

        return true;
    }

    [HarmonyPatch(nameof(PlayerAvatar.PlayerDeathRPC))]
    [HarmonyPrefix]
    private static bool PlayerDeathRPC_Prefix(PlayerAvatar __instance)
    {
        if (Settings.Instance.SettingsData.b_GodMode && __instance.isLocal_Get())
        {
            if (SemiFunc.IsMultiplayer())
            {
                __instance.photonView.RPC("ReviveRPC", RpcTarget.Others, false);
                __instance.playerHealth.photonView_Get().RPC("HealOtherRPC", RpcTarget.Others, __instance.playerHealth.health_Get() - 1, false);
            }
            return false;
        }

        return true;
    }
}
