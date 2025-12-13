using Photon.Pun;
using REPX.Reflection.Game.Player;
using UnityEngine;

namespace REPX.Extensions;

internal static class PlayerAvatarExtension
{
    internal static void TeleportExploit(this PlayerAvatar pa, Vector3 pos, Quaternion? rot = null, RpcTarget target = RpcTarget.All)
    {
        rot ??= pa.transform.rotation;
        Quaternion rotation = (Quaternion)rot;

        if (SemiFunc.IsMultiplayer())
        {
            pa.photonView.RPC(nameof(PlayerAvatar_.SpawnRPC), target, pos, rotation);
        }
        else
        {
            pa.Spawn(pos, rotation);
        }
    }

    internal static void OutroExploit(this PlayerAvatar pa)
    {
        if (SemiFunc.IsMultiplayer())
        {
            pa.photonView.RPC(nameof(PlayerAvatar.OutroStartRPC), pa.photonView.Owner);
        }
        else
        {
            pa.OutroStartRPC();
        }
    }

    internal static void SetDisabledExploit(this PlayerAvatar pa, RpcTarget target = RpcTarget.All)
    {
        if (SemiFunc.IsMultiplayer())
        {
            pa.photonView.RPC(nameof(PlayerAvatar.SetDisabledRPC), target);
        }
        else
        {
            pa.isDisabled_Set(true);
        }
    }

    internal static void SetColorExploit(this PlayerAvatar pa, int colorIndex, RpcTarget target = RpcTarget.All)
    {
        if (SemiFunc.IsMultiplayer())
        {
            pa.photonView.RPC(nameof(PlayerAvatar_.SetColorRPC), target, colorIndex);
        }
        else
        {
            pa.SetColorRPC(colorIndex);
        }
    }

    internal static void SetNameExploit(this PlayerAvatar pa, string? name = null, string? steamId = null, RpcTarget target = RpcTarget.AllBuffered)
    {
        name ??= pa.playerName_Get();
        steamId ??= pa.steamID_Get();
        pa.photonView.RPC(nameof(PlayerAvatar.AddToStatsManagerRPC), target, name, steamId);
    }

    internal static void SetFakeDisconnect()
    {
        if (PlayerAvatar.instance != null && PlayerAvatar.instance.photonView.IsMine)
        {
            RemoveInstantiatedGO(PlayerAvatar.instance.gameObject);
            PlayerAvatar.instance.playerName_Set("<color=red>You're Disconnected</color>");
            CheatGUI.Instance._hasFakeDisconnect = true;
        }
    }

    private static void RemoveInstantiatedGO(GameObject obj)
    {
        List<PhotonView> foundPVs = [];
        obj.GetComponentsInChildren(includeInactive: true, foundPVs);

        PhotonView photonView = foundPVs[0];
        typeof(PhotonNetwork).InvokeStaticMethod("ServerCleanInstantiateAndDestroy", photonView);

        foreach (var pv in foundPVs)
        {
            if (pv == photonView) continue;

            PhotonNetwork.OpCleanRpcBuffer(pv);
        }
    }
}