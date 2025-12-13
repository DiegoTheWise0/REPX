using REPX.Helpers;
using UnityEngine;

namespace REPX.Data;

[Serializable]
internal class SettingsData
{
    /* Self */
    public bool b_InfiniteStamina;
    public bool b_GodMode;
    public bool b_Invulnerable;
    public bool b_Invisibility;
    public bool b_NoCollision;
    public bool b_AntiKnockBack;
    public bool b_NoTumble;
    public bool b_IndestructibleObjects;
    public bool b_HearEveryone;

    /* Esp */
    public bool b_Esp;
    public float f_EspRange = 500f;
    public bool b_Tracer;
    public bool b_ItemEsp;
    public bool b_ItemNameEsp;
    public bool b_PlayerEsp;
    public bool b_PlayerNameEsp;
    public bool b_EnemyEsp;
    public bool b_EnemyNameEsp;

    /* Musc */
    public bool b_FakeDisconnect;
    public bool b_Spoofing;
    public string s_SpoofedName = "Name";
    public string s_SpoofedSteamId = "";
    public bool b_FakePing;
    public int i_FakePingNum = 50;

    /* Trigger Cheat */
    public int i_PlayerTriggerAction;
    public int i_ObjectTriggerAction;

    /* Settings */
    public bool b_IgnoreChat = true;
    public bool b_IgnoreMouseMovement = true;
    public bool b_IgnoreMovement;
    public bool b_AutoSave;
    public bool b_Tooltips = true;
    public Color c_Theme = new(1f, 1f, 1f, 1f);
    public Color c_PlayerEspColor = Color.white;
    public Color c_EnemyEspColor = Color.red;
    public Color c_ItemEspColor = Color.cyan;
}

internal class Settings
{
    private const string SettingsFileName = "REPX-Settings.json";
    private readonly string _settingsFilePath;

    internal static readonly float TextHeight = 30f;
    internal Rect WindowRect = new(50f, 50f, 545f, 715f);
    internal bool b_IsMenuOpen;
    internal static bool HasInit { get; private set; }

    internal SettingsData SettingsData { get; private set; }

    private static Settings? _instance;
    internal static Settings Instance
    {
        get
        {
            _instance ??= new();
            return _instance;
        }
    }


    internal Settings()
    {
        _settingsFilePath = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? Application.dataPath, SettingsFileName);
        LoadSettings();
    }

    private void LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                string json = File.ReadAllText(_settingsFilePath);
                SettingsData = JsonUtility.FromJson<SettingsData>(json) ?? new SettingsData();
                Log.LogInfo("Successfully loaded settings!");
                SaveSettings();
            }
            else
            {
                SettingsData = new SettingsData();
                SaveSettings();
            }
        }
        catch (Exception e)
        {
            Log.LogError($"[REPX] Failed to load settings: {e}");
            SettingsData = new SettingsData();
        }

        HasInit = true;
    }

    internal void SaveSettings()
    {
        try
        {
            string json = JsonUtility.ToJson(SettingsData, true);
            File.WriteAllText(_settingsFilePath, json);
        }
        catch (Exception e)
        {
            Log.LogError($"[REPX] Failed to save settings: {e}");
        }
    }
}