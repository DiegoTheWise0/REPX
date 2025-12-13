using HarmonyLib;
using Photon.Pun;
using REPX.Cheats;
using REPX.Data;
using REPX.Extensions;
using REPX.Extensions.Game.Director;
using REPX.Helpers;
using REPX.Reflection.Game.Director;
using REPX.Reflection.Game.Manager;
using REPX.Reflection.Game.Objects;
using REPX.Reflection.Game.Player;
using UnityEngine;

namespace REPX;

internal class CheatGUI : MonoBehaviour
{

    internal static readonly string GUID = "com.repx.loader";
    internal static readonly string version = "1.2.0";

    internal static Harmony? harmony;
    private GUIStyle? _style;
    private SettingsData? _settingsData;
    private Vector2 _scrollPos;
    private bool _initialized;
    private static bool _styleInitialized;
    private static GUIStyle? _defaultStyle;

    internal static CheatGUI Instance { get; private set; }


    private void Awake()
    {
        if (harmony == null)
        {
            harmony = new Harmony(GUID);
            harmony?.PatchAll();
        }

        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        Initialize();
    }

    private void OnDestroy()
    {
        _initialized = false;
        harmony?.UnpatchSelf();
        _settingsData = null;
    }

    private void Initialize()
    {
        _settingsData = Settings.Instance.SettingsData;
        _initialized = true;
    }

    private void OnGUI()
    {
        if (!_initialized) return;

        _style ??= new GUIStyle(GUI.skin.label)
        {
            normal = { textColor = Color.white },
            fontStyle = FontStyle.Bold
        };

        DrawWatermark();

        if (Settings.Instance != null && Settings.Instance.b_IsMenuOpen)
        {
            Settings.Instance.WindowRect = GUILayout.Window(
                0,
                Settings.Instance.WindowRect,
                MenuContent,
                "REPX"
            );
        }

        if (!SemiFunc.IsMainMenu() && !SemiFunc.RunIsLobbyMenu() && !LoadingUI.instance.gameObject.activeSelf)
        {
            EspCheat.RenderEsp();
        }
    }

    private void Update()
    {
        MenuUpdate();
        SelectedPlayerUpdate();

        if (SemiFunc.IsMainMenu())
        {
            _shakeScreen = false;
            _deathLoop = false;
            _spamChatMessage = false;
            _fakeLag = false;
            _hasFakeDisconnect = false;
            if (_lagLastPos.Count > 0)
            {
                _lagLastPos.Clear();
            }
        }

        try
        {
            TriggerCheat.GetMonoTrigger();
        }
        catch (Exception ex)
        {
            Log.LogError(ex);
        }
    }

    private void MenuUpdate()
    {
        var isMenuOpen = Settings.Instance.b_IsMenuOpen;

        if (isMenuOpen)
        {
            if (!Cursor.visible)
            {
                Cursor.visible = true;
            }
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
            }
        }

        if (Input.GetKeyDown(KeyCode.Insert))
        {
            Settings.Instance.b_IsMenuOpen = !isMenuOpen;
            UpdateCursorState();
        }
    }

    private float _msgTime = 0f;
    private float _fakeLagTime = 0f;
    private float _lagInterval = 4f;
    private Dictionary<PlayerAvatar, Vector3> _lagLastPos = [];
    private void SelectedPlayerUpdate()
    {
        if (SemiFunc.IsMainMenu()) return;

        var deltaTime = Time.deltaTime;
        bool isAll = _playerSel == 0;
        var players = GameDirector.instance.PlayerList;
        if (players.Count > 0)
        {
            List<PlayerAvatar> selectedPlayers = isAll ? GameDirector.instance.PlayerList : [players.ElementAt(_playerSel - 1)];

            if (_fakeLag)
            {
                _fakeLagTime += deltaTime;

                foreach (var selectedPlayer in selectedPlayers)
                {
                    if (_fakeLagTime > (_lagInterval * 0.75f))
                    {
                        if (!_lagLastPos.ContainsKey(selectedPlayer))
                        {
                            _lagLastPos[selectedPlayer] = selectedPlayer.transform.position;
                        }
                    }
                    if (_fakeLagTime > _lagInterval)
                    {
                        if (_lagLastPos.TryGetValue(selectedPlayer, out var pos))
                        {
                            selectedPlayer.TeleportExploit(pos);
                        }
                    }
                }

                if (_fakeLagTime > _lagInterval)
                {
                    _fakeLagTime = 0f;
                    _lagLastPos.Clear();
                }
            }
            else
            {
                _fakeLagTime = 0f;
                if (_lagLastPos.Count > 0)
                {
                    _lagLastPos.Clear();
                }
            }

            if (_shakeScreen)
            {
                foreach (var selectedPlayer in selectedPlayers)
                {
                    RoundDirector.instance.photonView_Get().RPC("ExtractionCompletedAllRPC", selectedPlayer.photonView.Owner);
                }
            }

            if (_deathLoop)
            {
                foreach (var selectedPlayer in selectedPlayers)
                {
                    if (!selectedPlayer.deadSet_Get())
                    {
                        selectedPlayer.PlayerDeath(-1);
                    }
                    else
                    {
                        selectedPlayer.Revive();
                    }
                }
            }

            if (_spamChatMessage && _msgTime > 0.25f)
            {
                foreach (var selectedPlayer in selectedPlayers)
                {
                    bool isCrouching = selectedPlayer.isCrouching_Get();
                    if (selectedPlayer.isDisabled_Get() || _deepPitchMessage)
                    {
                        isCrouching = true;
                    }
                    selectedPlayer.photonView.RPC("ChatMessageSendRPC", RpcTarget.All, _forceChatMessage, isCrouching);
                    _msgTime = 0f;
                }
            }

            _msgTime += deltaTime;
        }
    }

    private void UpdateCursorState()
    {
        if (Settings.Instance == null) return;

        bool menuOpen = Settings.Instance.b_IsMenuOpen;

        var state = menuOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = menuOpen;
        if (Cursor.lockState != state)
        {
            Cursor.lockState = state;
        }
    }

    private void DrawWatermark()
    {
        if (_style == null) return;

        GUI.backgroundColor = new Color(23f / 255f, 23f / 255f, 23f / 255f, 1f);
        GUI.contentColor = Color.white;
        GUI.color = _settingsData?.c_Theme ?? Color.white;

        string watermark = "REPX";
        if (_settingsData != null)
        {
            watermark += " | v" + version;
            if (Settings.Instance != null && !Settings.Instance.b_IsMenuOpen)
            {
                watermark += " | Press INSERT";
            }
        }

        GUI.Label(new Rect(10f, 5f, 500f, 25f), watermark, _style);
    }

    private Vector2 _menuScrollPos;
    private void MenuContent(int windowID)
    {
        if (_settingsData == null || Settings.Instance == null) return;

        GUI.DragWindow(new Rect(0, 0, Settings.Instance.WindowRect.width, 20));
        GUILayout.BeginHorizontal();
        UI.Tab("About", ref UI.nTab, UI.Tabs.About);
        UI.Tab("ESP", ref UI.nTab, UI.Tabs.ESP);
        if (!SemiFunc.IsMainMenu())
        {
            if (!SemiFunc.RunIsLobbyMenu())
            {
                UI.Tab("Self", ref UI.nTab, UI.Tabs.Self);
            }
            UI.Tab("Players", ref UI.nTab, UI.Tabs.Players);
            UI.Tab("Level", ref UI.nTab, UI.Tabs.Level);
        }
        UI.Tab("Misc", ref UI.nTab, UI.Tabs.Misc);
        if (!SemiFunc.IsMainMenu())
        {
            UI.Tab("Trolling", ref UI.nTab, UI.Tabs.Trolling);
        }
        UI.Tab("Trigger Cheats", ref UI.nTab, UI.Tabs.TriggerCheat);
        UI.Tab("Settings", ref UI.nTab, UI.Tabs.Settings);
        GUILayout.EndHorizontal();

        _menuScrollPos = GUILayout.BeginScrollView(_menuScrollPos);

        UI.Reset();
        switch (UI.nTab)
        {
            case UI.Tabs.About:
                DrawAboutTab();
                break;
            case UI.Tabs.ESP:
                DrawESPTab();
                break;
            case UI.Tabs.Self:
                if (SemiFunc.IsMainMenu() || SemiFunc.RunIsLobbyMenu())
                {
                    UI.nTab = UI.Tabs.About;
                    break;
                }
                DrawSelfTab();
                break;
            case UI.Tabs.Players:
                if (SemiFunc.IsMainMenu())
                {
                    UI.nTab = UI.Tabs.About;
                    break;
                }
                DrawPlayersTab();
                break;
            case UI.Tabs.Level:
                DrawLevelTab();
                break;
            case UI.Tabs.Misc:
                DrawMiscTab();
                break;
            case UI.Tabs.Trolling:
                if (SemiFunc.IsMainMenu())
                {
                    UI.nTab = UI.Tabs.About;
                    break;
                }
                DrawTrollingTab();
                break;
            case UI.Tabs.TriggerCheat:
                DrawTriggerCheatTab();
                break;
            case UI.Tabs.Settings:
                DrawSettingsTab();
                break;
        }

        GUILayout.EndScrollView();

        if (_settingsData.b_Tooltips)
        {
            UI.RenderTooltip();
        }

        GUI.DragWindow(new Rect(0, 0, 0, 20));
    }

    private void DrawAboutTab()
    {
        string aboutText =
            $"Welcome to REPX v{version} by DiegoTheWise\n\n" +
            "Features:\n" +
            "Information Spoofing\n" +
            "ESP\n" +
            "Misc Cheats\n" +
            "Savable Config\n" +
            "And more!";

        string changeLog = "\n\nChange Log:\n" +
            "Added: Level Tab.\n" +
            "Added: All Players option in Players Tab.\n" +
            "Added: Force Name in Players Tab.\n" +
            "Added: Force Message in Players Tab.\n" +
            "Added: Shake Screen in Players Tab.\n" +
            "Added: Fake Lag in Players Tab.\n" +
            "Added: Disable Player in Players Tab.\n" +
            "Added: Kick Player in Players Tab.\n" +
            "Added: Softlock Game in Trolling Tab.\n" +
            "And much more!";

        GUILayout.Label(aboutText + changeLog, GUI.skin.textArea, GUILayout.ExpandHeight(true));
    }

    private void DrawESPTab()
    {
        if (_settingsData != null)
        {
            UI.Checkbox(ref _settingsData.b_Esp, "Esp", "Toggle all ESP features on/off");
            UI.Slider(ref _settingsData.f_EspRange, 5f, 1000f, "Esp Range", "Set the maximum distance for ESP rendering.");
            UI.Checkbox(ref _settingsData.b_Tracer, "Esp Tracer", "Draw lines from player to ESP targets.");
            UI.Checkbox(ref _settingsData.b_ItemEsp, "Item Esp", "Highlight items in the world.");
            if (_settingsData.b_ItemEsp)
            {
                UI.Checkbox(ref _settingsData.b_ItemNameEsp, "Item Name Esp", "Show names above highlighted items.");
            }
            UI.Checkbox(ref _settingsData.b_PlayerEsp, "Player Esp", "Highlight other players.");
            if (_settingsData.b_PlayerEsp)
            {
                UI.Checkbox(ref _settingsData.b_PlayerNameEsp, "Player Name Esp", "Show names above highlighted players.");
            }
            UI.Checkbox(ref _settingsData.b_EnemyEsp, "Enemy Esp", "Highlight enemies.");
            if (_settingsData.b_EnemyEsp)
            {
                UI.Checkbox(ref _settingsData.b_EnemyNameEsp, "Enemy Name Esp", "Show names above highlighted enemies.");
            }
        }
    }

    private void DrawSelfTab()
    {
        if (_settingsData != null)
        {
            UI.Checkbox(ref _settingsData.b_InfiniteStamina, "Infinite Stamina", "Gives the local player Infinite Stamina.");
            UI.Checkbox(ref _settingsData.b_GodMode, "God Mode", "Puts the local player in a invulnerable state.");
            UI.Checkbox(ref _settingsData.b_Invulnerable, "Invulnerable", "Makes the local player be ignored by Enemy AI and other interactions.");
            UI.Checkbox(ref _settingsData.b_Invisibility, "Invisibility", "Makes the player invisible to other players, only works in multiplayer!");
            UI.Togggle(ref _settingsData.b_NoCollision, () =>
            {
                if (PlayerController.instance?.PlayerCollision != null)
                {
                    if (_settingsData.b_NoCollision)
                    {
                        PlayerController.instance.PlayerCollision.gameObject.layer = 13; // CollisionCheck Layer
                    }
                    else
                    {
                        PlayerController.instance.PlayerCollision.gameObject.layer = 11; // Player Layer
                    }
                }
            }, "No Collision", "Removes the Collision for the local player from everything other than the environment.");
            UI.Checkbox(ref _settingsData.b_AntiKnockBack, "Anti-Knock Back", "Prevents the local player from being able to be knocked back by force.");
            UI.Checkbox(ref _settingsData.b_NoTumble, "No Tumble", "Prevents the local player from tumbling by unvoluntary action.");
            UI.Checkbox(ref _settingsData.b_IndestructibleObjects, "Indestructible Objects", "Makes objects not take damage by local actions.");
            UI.Checkbox(ref _settingsData.b_HearEveryone, "Hear Everyone", "Makes it where you can hear everyone no matter the range.");
        }
    }

    private int _playerSel = 0;
    private float _dhAmount = 25;
    private bool _deathLoop;
    private bool _shakeScreen;
    private bool _fakeLag;
    private string _forcePlayerName = string.Empty;
    private string[] _showMessageType = ["All Players", "Other Then Selected Player", "Only Selected Player", "All To Selected Player"];
    private int _showMessageTypeNum;
    private bool _deepPitchMessage;
    private string _forceChatMessage = string.Empty;
    private bool _spamChatMessage;

    private void DrawPlayersTab()
    {
        if (_settingsData != null && GameDirector.instance != null)
        {
            var players = GameDirector.instance.PlayerList;
            if (players.Count > 0)
            {
                List<string> list = ["All Players"];
                UI.Dropdown(ref _playerSel, "Player", [.. list, .. players.Select(pa => pa.playerName_Get())]);
                bool isAll = _playerSel == 0;
                List<PlayerAvatar> selectedPlayers = isAll ? GameDirector.instance.PlayerList : [players.ElementAt(_playerSel - 1)];

                void KillButton()
                {
                    UI.Button("Kill", $"Kill the current selected player.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            if (selectedPlayer.deadSet_Get()) return;
                            selectedPlayer.PlayerDeath(-1);
                        }
                    });
                }

                void SoftlockButton()
                {
                    if (!GameDirector.instance.outroStart_Get())
                    {
                        UI.Button("Softlock Player", $"Soft locks the selected player by forcing outro state.", () =>
                        {
                            foreach (var selectedPlayer in selectedPlayers)
                            {
                                if (selectedPlayer.isLocal_Get()) continue;
                                selectedPlayer.OutroExploit();
                            }
                        });
                    }
                }

                string playerName = !isAll ? selectedPlayers[0].playerName_Get() : "All";
                GUILayout.Label($"Player: {playerName}", GUILayout.ExpandWidth(false));
                if (!isAll)
                {
                    string steamId = selectedPlayers[0].steamID_Get();
                    UI.TextBox(ref steamId, "Steam Id:");
                }

                if (!SemiFunc.RunIsLobbyMenu())
                {
                    UI.Header("Trolling");

                    UI.Checkbox(ref _shakeScreen, "Shake Screen", "Rapidly shakes the selected player screen.");
                    UI.Checkbox(ref _deathLoop, "Death Loop", "Puts the current selected player in to a endless death loop.");
                    UI.Slider(ref _lagInterval, 1f, 60f, "Lag Interval", "The interval that the fake leg uses to simulate.");
                    UI.Checkbox(ref _fakeLag, "Fake Lag", "Simulates fake lag by constantly teleporting the selected player back to a previous position.");

                    UI.Slider(ref _dhAmount, 0, 1000, "Damage/Heal Amount", "the Damage/Heal amount.", true);
                    UI.Button("Damage", $"Damage the player.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            if (selectedPlayer.deadSet_Get()) continue;
                            selectedPlayer.playerHealth.HurtOther((int)_dhAmount, Vector3.zero, false);
                        }
                    });
                    UI.Button("Heal", $"Heal the player.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            if (selectedPlayer.deadSet_Get()) continue;
                            selectedPlayer.playerHealth.HealOther((int)_dhAmount, false);
                        }
                    });
                    KillButton();
                    UI.Button("Revive", $"Revive player to full hp.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            if (!selectedPlayer.deadSet_Get()) continue;
                            selectedPlayer.Revive();
                            selectedPlayer.playerHealth.HealOther(100000, false);
                        }
                    });

                    UI.Button("Ragdall", $"Puts the current selected player in the Ragdoll state.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            if (selectedPlayer.isLocal_Get() && _settingsData.b_NoTumble) continue;
                            selectedPlayer.tumble.TumbleSet(true, false);
                        }
                    });

                    UI.Header("Destructive");

                    UI.Button("Disabled Player", $"Disable the selected players Player Avatar, which is a extremely buggy State when alive.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            selectedPlayer.SetDisabledExploit();
                        }
                    });

                    SoftlockButton();

                    if (!isAll)
                    {
                        UI.Button("Kick Player", $"Removes the selected player from the game by disabling their Player Avatar, Soft Locking them, and teleporting them outside the map.", () =>
                        {
                            foreach (var selectedPlayer in selectedPlayers)
                            {
                                if (selectedPlayer.isLocal_Get()) continue;
                                selectedPlayer.OutroExploit();
                                selectedPlayer.TeleportExploit(Vector3.one * 100000);
                                selectedPlayer.SetDisabledExploit();
                                selectedPlayer.SetNameExploit(steamId: "");
                            }
                        });
                    }
                }
                else
                {
                    UI.Header("Trolling");
                    UI.Checkbox(ref _shakeScreen, "Shake Screen", "Rapidly shakes the selected player screen.");
                    KillButton();

                    UI.Header("Destructive");
                    SoftlockButton();
                }

                if (SemiFunc.IsMultiplayer())
                {
                    UI.Header("Multiplayer");

                    if (!isAll)
                    {
                        UI.Button($"Teleport {playerName} To Self", "Teleports the selected player to the local player.", () =>
                        {
                            var selectedPlayer = selectedPlayers[0];

                            if (!selectedPlayer.isLocal_Get())
                            {
                                selectedPlayer.TeleportExploit(PlayerAvatar.instance.transform.position);
                            }
                        });
                        UI.Button($"Teleport All Players To {playerName}", "Teleports all players to the selected player.", () =>
                        {
                            var selectedPlayer = selectedPlayers[0];

                            foreach (var playerA in players)
                            {
                                if (playerA == selectedPlayer) continue;
                                playerA.TeleportExploit(selectedPlayer.transform.position);
                            }
                        });
                    }

                    UI.Divider();

                    UI.TextBox(ref _forcePlayerName, "New Player Name", "The new player named to set.");
                    UI.Button("Force Player Name", "Forcibly changes the selected player's name.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            selectedPlayer.SetNameExploit(_forcePlayerName);
                        }
                    });

                    UI.Divider();

                    UI.Dropdown(ref _showMessageTypeNum, "Send Message Type", _showMessageType, "Who can see the message.");
                    UI.Checkbox(ref _deepPitchMessage, "Deep Pitch Messag", "Forces the message sent to be deep pitch as if the player is crouching.");
                    UI.TextBox(ref _forceChatMessage, "Chat Message", "Contents of Force Chat Message.", 300, 100);
                    UI.Button("Force Chat Message", "Forces the selected player to send a chat message.", () =>
                    {
                        foreach (var selectedPlayer in selectedPlayers)
                        {
                            bool isCrouching = selectedPlayer.isCrouching_Get();
                            if (selectedPlayer.isDisabled_Get() || _deepPitchMessage)
                            {
                                isCrouching = true;
                            }

                            switch (_showMessageTypeNum)
                            {
                                case 0: // All
                                    {
                                        selectedPlayer.photonView.RPC("ChatMessageSendRPC", RpcTarget.All, _forceChatMessage, isCrouching);
                                    }
                                    break;
                                case 1: // Other Then Selected Player
                                    {
                                        foreach (var player in PhotonNetwork.PlayerList)
                                        {
                                            if (player == selectedPlayer.photonView.Owner) continue;

                                            selectedPlayer.photonView.RPC("ChatMessageSendRPC", player, _forceChatMessage, isCrouching);
                                        }
                                    }
                                    break;
                                case 2: // Only Selected Player
                                    {
                                        foreach (var player in PhotonNetwork.PlayerList)
                                        {
                                            if (player != selectedPlayer.photonView.Owner && !player.IsLocal) continue;

                                            selectedPlayer.photonView.RPC("ChatMessageSendRPC", player, _forceChatMessage, isCrouching);
                                        }
                                    }
                                    break;
                                case 3: // All To Selected Player
                                    {
                                        foreach (var playerA in GameDirector.instance.PlayerList)
                                        {
                                            playerA.photonView.RPC("ChatMessageSendRPC", selectedPlayer.photonView.Owner, _forceChatMessage, isCrouching);
                                            if (!selectedPlayer.isLocal_Get())
                                            {
                                                playerA.ChatMessageSendRPC(_forceChatMessage, isCrouching);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                    });
                    UI.Checkbox(ref _spamChatMessage, "Spam Chat Message", "Makes the selected player spam a chat message.");
                }

                if (!isAll)
                {
                    UI.Header("Upgrades");

                    var stats = PunManager.instance.statsManager_Get();

                    void DrawUpgradeButton(Dictionary<string, int> statDict, string statName, string buttonLabel, Action<string, int> upgradeAction)
                    {
                        var selectedPlayer = selectedPlayers[0];
                        var steamId = selectedPlayer.steamID_Get();
                        if (!statDict.ContainsKey(steamId))
                        {
                            statDict[steamId] = 0;
                        }

                        GUILayout.Label($"{statName}: {statDict[steamId]}", GUILayout.ExpandWidth(false));

                        UI.Button("+1 " + buttonLabel, $"Increase {statName} by 1", () =>
                        {
                            upgradeAction(steamId, 1);
                        });
                    }

                    DrawUpgradeButton(
                        stats.playerUpgradeHealth,
                        "Health Upgrade",
                        "Upgrade Health",
                        (str, num) =>
                        {
                            stats.playerUpgradeHealth[str] += num;
                            PunManager.instance.UpdateHealthRightAway(str);
                            PunManager.instance.photonView_Get().RPC("UpgradePlayerHealthRPC", RpcTarget.Others, str, stats.playerUpgradeHealth);
                        }
                    );

                    DrawUpgradeButton(
                        stats.playerUpgradeStrength,
                        "Grab Strength Upgrade",
                        "Upgrade Grab Strength",
                        (str, num) =>
                        {
                            stats.playerUpgradeStrength[str] += num;
                            PunManager.instance.UpdateGrabStrengthRightAway(str);
                            PunManager.instance.photonView_Get().RPC("UpgradePlayerGrabStrengthRPC", RpcTarget.Others, str, stats.playerUpgradeStrength);
                        }
                    );

                    DrawUpgradeButton(
                        stats.playerUpgradeStamina,
                        "Sprint Energy",
                        "Upgrade Energy",
                        (str, num) =>
                        {
                            stats.playerUpgradeStamina[str] += num;
                            PunManager.instance.UpdateEnergyRightAway(str);
                            PunManager.instance.photonView_Get().RPC("UpgradePlayerEnergyRPC", RpcTarget.Others, str, stats.playerUpgradeStamina);
                        }
                    );

                    DrawUpgradeButton(
                        stats.playerUpgradeSpeed,
                        "Sprint Speed Upgrade",
                        "Upgrade Sprint Speed",
                        (str, num) =>
                        {
                            stats.playerUpgradeSpeed[str] += num;
                            PunManager.instance.UpdateSprintSpeedRightAway(str);
                            PunManager.instance.photonView_Get().RPC("UpgradePlayerSprintSpeedRPC", RpcTarget.Others, str, stats.playerUpgradeSpeed);
                        }
                    );

                    DrawUpgradeButton(
                        stats.playerUpgradeExtraJump,
                        "Extra Jump Upgrade",
                        "Upgrade Extra Jump",
                        (str, num) =>
                        {
                            stats.playerUpgradeExtraJump[str] += num;
                            PunManager.instance.UpdateExtraJumpRightAway(str);
                            PunManager.instance.photonView_Get().RPC("UpgradePlayerExtraJumpRPC", RpcTarget.Others, str, stats.playerUpgradeExtraJump);
                        }
                    );

                    DrawUpgradeButton(
                        stats.playerUpgradeRange,
                        "Grab Range Upgrade",
                        "Upgrade Grab Range",
                        (str, num) =>
                        {
                            stats.playerUpgradeRange[str] += num;
                            PunManager.instance.UpdateGrabRangeRightAway(str);
                            PunManager.instance.photonView_Get().RPC("UpgradePlayerGrabRangeRPC", RpcTarget.Others, str, stats.playerUpgradeRange);
                        }
                    );
                }
            }
            else
            {
                GUILayout.Label("No players found.", GUILayout.ExpandWidth(false));
            }
        }
    }

    private int _newExtractionGoal;
    private int _surplusExtractionGoal;
    private int _extractionIndex;
    private void DrawLevelTab()
    {
        if (_settingsData != null)
        {
            UI.Button("Force Arena Game", $"Forces to load the Arena Game.", () =>
            {
                foreach (var playerA in GameDirector.instance.PlayerList)
                {
                    if (playerA.deadSet_Get()) continue;
                    playerA.PlayerDeath(-1);
                }
            });

            if (SemiFunc.RunIsLevel())
            {
                List<GameObject> extractionPoints = RoundDirector.instance.extractionPointList_Get();

                if (extractionPoints.Count > 0)
                {
                    string[] extractionPointNames = extractionPoints.Select((point, index) => $"Extraction Point {index + 1}").ToArray();

                    UI.Header("Extraction");
                    UI.Dropdown(ref _extractionIndex, "Extraction Points", extractionPointNames, "");

                    ExtractionPoint? selectedExtraction = extractionPoints.ElementAt(_extractionIndex)?.GetComponent<ExtractionPoint>();

                    if (selectedExtraction != null)
                    {
                        var state = selectedExtraction.currentState_Get();

                        if (state == ExtractionPoint.State.Complete)
                        {
                            return;
                        }

                        if (state != ExtractionPoint.State.Idle)
                        {
                            GUILayout.Label($"Current Goal: ({selectedExtraction.haulCurrent_Get()}/{selectedExtraction.haulGoal})", GUILayout.ExpandWidth(false));
                            UI.Slider(ref _newExtractionGoal, 0, 100000, "New Goal", "Amount of cash needed for new extraction goal.");
                            UI.Button("Set Extraction Goal", "Sets a new cash goal for the current selected extraction.", () =>
                            {
                                if (SemiFunc.IsMultiplayer())
                                {
                                    selectedExtraction.photonView_Get().RPC("HaulGoalSetRPC", RpcTarget.All, _newExtractionGoal);
                                }
                                else
                                {
                                    selectedExtraction.HaulGoalSetRPC(_newExtractionGoal);
                                }
                            });
                            UI.Slider(ref _surplusExtractionGoal, 0, 100000, "Surplus Amount", "Amount of cash set when activating extraction..");
                            UI.Button("Surplus Extraction", "Activates extraction to calculate input amount of cash.", () =>
                            {
                                if (SemiFunc.IsMultiplayer())
                                {
                                    selectedExtraction.photonView_Get().RPC("ExtractionPointSurplusRPC", RpcTarget.All, _surplusExtractionGoal);
                                }
                                else
                                {
                                    selectedExtraction.ExtractionPointSurplusRPC(_surplusExtractionGoal);
                                }
                            });
                        }
                        else
                        {
                            UI.Button("Activate Extraction", "Activates the current selected extraction.", () =>
                            {
                                if (SemiFunc.IsMultiplayer())
                                {
                                    selectedExtraction.photonView_Get().RPC("StateSetRPC", RpcTarget.All, ExtractionPoint.State.Active);
                                }
                                else
                                {
                                    selectedExtraction.StateSetRPC(ExtractionPoint.State.Active);
                                }
                            });
                        }
                    }
                }
            }
        }
    }

    public bool _hasFakeDisconnect;

    private void DrawMiscTab()
    {
        if (_settingsData != null)
        {
            if (!SemiFunc.IsMainMenu())
            {
                UI.Button("Force Exit Game", $"Forces the local player to exit the current game.", () =>
                {
                    NetworkManager.instance.LeavePhotonRoom();
                    PhotonNetwork.NetworkingClient.State = Photon.Realtime.ClientState.Disconnected;
                });
            }

            if (int.TryParse(DataDirector.instance.GetField<string>("playerBodyColor"), out var bodyColorIndex))
            {
                void toggleDAILM()
                {
                    if (bodyColorIndex >= 0)
                    {
                        DataDirector.instance.ColorSetBody(bodyColorIndex - 100);
                    }
                    else
                    {
                        DataDirector.instance.ColorSetBody(bodyColorIndex + 100);
                    }
                }

                bool b_bodyColor = bodyColorIndex < 0;
                UI.Button(bodyColorIndex >= 0 ? "Don't Appear In Lobby Menu: <color=red>Disabled</color>" : "Don't Appear In Lobby Menu: <color=green>Enabled</color>", "If enabled the local player will no longer appear in the lobby menu for everyone.", () =>
                {
                    toggleDAILM();
                });
            }

            UI.Checkbox(ref _settingsData.b_FakeDisconnect, "Fake Disconnect", $"When enabled and joining a Lobby your player will immediately\nbe despawned from the network removing you from the game for others,\nnote that this puts you in a buggy state.");
            UI.Checkbox(ref _settingsData.b_Spoofing, "Spoofing", "Enable identity spoofing features.");
            if (_settingsData.b_Spoofing)
            {
                UI.TextBox(ref _settingsData.s_SpoofedName, "Spoofed Name", "Enter the name you want to appear as.");
                UI.TextBox(ref _settingsData.s_SpoofedSteamId, "Spoofed Steam Id", "Enter the Steam ID you want to appear as.");
            }
            UI.Checkbox(ref _settingsData.b_FakePing, "Fake Ping", "Makes it where you have a fixed ping amount displayed.");
            if (_settingsData.b_FakePing)
            {
                UI.Slider(ref _settingsData.i_FakePingNum, 0, 100000, "Fake Ping Amount", "The fixed ping amount to use.");
            }
        }
    }

    private void DrawTrollingTab()
    {
        if (_settingsData != null)
        {
            if (!GameDirector.instance.outroStart_Get())
            {
                UI.Button("Softlock Game", "Soft locks the game by forcing outro state.", () =>
                {
                    foreach (var player in GameDirector.instance.PlayerList)
                    {
                        player.OutroExploit();
                    }
                });
            }

            if (!SemiFunc.RunIsLobbyMenu())
            {
                UI.Button("Teleport All To Void", $"Teleports all players to the Void.", () =>
                {
                    foreach (var playerA in GameDirector.instance.PlayerList)
                    {
                        playerA.TeleportExploit(new Vector3(0f, -1000f, 0f));
                    }
                });
                UI.Button("Teleport All To Spawn", $"Teleports all players to the Spawn Room.", () =>
                {
                    foreach (var playerA in GameDirector.instance.PlayerList)
                    {
                        var pos = LevelGenerator.Instance.Level.StartRooms.First().transform.position;
                        playerA.TeleportExploit(pos);
                    }
                });
                UI.Button("Despawn All Valuables", $"Despawns all valuables.", () =>
                {
                    foreach (var item in MonoHelper.CatchedPhysGrabObjects)
                    {
                        if (item == null || !item.isValuable_Get()) continue;
                        item.Despawn();
                    }
                });
                UI.Button("Despawn All Objects", $"Despawns all objects.", () =>
                {
                    foreach (var item in MonoHelper.CatchedPhysGrabObjects)
                    {
                        if (item == null) continue;
                        item.Despawn();
                    }
                });
            }
        }
    }

    private readonly string[] _playerTriggerActions = ["None", "Kill", "Ragdoll"];
    private readonly string[] _objectTriggerActions = ["None", "Despawn"];

    private void DrawTriggerCheatTab()
    {
        if (_settingsData != null)
        {
            GUIStyle textBoxStyle = new GUIStyle(GUI.skin.box)
            {
                wordWrap = true,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(8, 8, 8, 8),
                margin = new RectOffset(0, 0, 5, 10)
            };
            string description = "Custom actions that are done when the middle Mouse button is clicked while facing a valid object.";
            GUILayout.Box(description, textBoxStyle, GUILayout.ExpandWidth(true));

            UI.Dropdown(ref _settingsData.i_PlayerTriggerAction, "On Player Trigger", _playerTriggerActions, "Action taken when player is clicked on by trigger cheat");
            UI.Dropdown(ref _settingsData.i_ObjectTriggerAction, "On Object Trigger", _objectTriggerActions, "Action taken when object is clicked on by trigger cheat");
        }
    }

    private void DrawSettingsTab()
    {
        if (_settingsData != null)
        {
            UI.Button("Unload Menu", "Umloads the menu from the game.", Loader.Unload);
            UI.Button("Save Settings", "Saves all settings", Settings.Instance.SaveSettings);
            UI.Checkbox(ref _settingsData.b_AutoSave, "Auto Save", "Automatically saves config when a value changes.");
            UI.Checkbox(ref _settingsData.b_Tooltips, "Tooltips", "");
            UI.Checkbox(ref _settingsData.b_IgnoreChat, "Ignore Chat", "Ignore chat inputs while menu is open.");
            UI.Checkbox(ref _settingsData.b_IgnoreMouseMovement, "Ignore Mosue Movement", "Ignore mouse movement inputs while menu is open.");
            UI.Checkbox(ref _settingsData.b_IgnoreMovement, "Ignore Movement", "Ignore movement inputs while menu is open.");
            UI.ColorPicker(ref _settingsData.c_Theme, "Menu Theme");
            UI.ColorPicker(ref _settingsData.c_PlayerEspColor, "Player Esp Color");
            UI.ColorPicker(ref _settingsData.c_EnemyEspColor, "Enemy Esp Color");
            UI.ColorPicker(ref _settingsData.c_ItemEspColor, "Item Esp Color");
        }
    }

    internal static float Round(float value, int digits)
    {
        float mult = Mathf.Pow(10.0f, digits);
        return Mathf.Round(value * mult) / mult;
    }
}