using UnityEngine;

namespace REPX.Modules;

[RequireComponent(typeof(PlayerAvatar))]
internal class ExtendedPlayerData : MonoBehaviour
{
    internal static Dictionary<PlayerAvatar, ExtendedPlayerData> _extendedPlayerData = [];

    internal PlayerAvatar? PlayerAvatar { get; private set; }
    private void Awake()
    {
        PlayerAvatar = GetComponent<PlayerAvatar>();
        if (PlayerAvatar == null || _extendedPlayerData.ContainsKey(PlayerAvatar))
        {
            Destroy(this);
            return;
        }
        _extendedPlayerData[PlayerAvatar] = this;
    }

    private void OnDestroy()
    {
        if (PlayerAvatar != null)
        {
            _extendedPlayerData.Remove(PlayerAvatar);
        }
        else
        {
            foreach (var pa in _extendedPlayerData.Keys.ToList())
            {
                if (ReferenceEquals(pa, this))
                {
                    _extendedPlayerData.Remove(pa);
                    break;
                }
            }
        }
    }
}

internal static class ExtendedPlayerDataExtension
{
    internal static ExtendedPlayerData? TryExtendedData(this PlayerAvatar pa)
    {
        if (ExtendedPlayerData._extendedPlayerData.TryGetValue(pa, out var extended))
        {
            return extended;
        }

        return null;
    }

    internal static ExtendedPlayerData ExtendedData(this PlayerAvatar pa)
    {
        if (ExtendedPlayerData._extendedPlayerData.TryGetValue(pa, out var extended))
        {
            return extended;
        }

        throw new Exception();
    }
}
