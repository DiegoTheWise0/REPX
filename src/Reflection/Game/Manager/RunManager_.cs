using REPX.Extensions;
using UnityEngine;

namespace REPX.Reflection.Game.Manager;

public static class RunManager_
{
    public static void Awake(this RunManager runmanager)
        => runmanager.InvokeMethod(nameof(Awake));

    public static void Update(this RunManager runmanager)
        => runmanager.InvokeMethod(nameof(Update));

    public static void OnApplicationQuit(this RunManager runmanager)
        => runmanager.InvokeMethod(nameof(OnApplicationQuit));

    public static int saveLevel_Get(this RunManager runmanager)
        => runmanager.GetField<int>("saveLevel");
    public static void saveLevel_Set(this RunManager runmanager, int value)
        => runmanager.SetField("saveLevel", value);

    public static int loadLevel_Get(this RunManager runmanager)
        => runmanager.GetField<int>("loadLevel");
    public static void loadLevel_Set(this RunManager runmanager, int value)
        => runmanager.SetField("loadLevel", value);

    public static Level debugLevel_Get(this RunManager runmanager)
        => runmanager.GetField<Level>("debugLevel");
    public static void debugLevel_Set(this RunManager runmanager, Level value)
        => runmanager.SetField("debugLevel", value);

    public static bool skipMainMenu_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("skipMainMenu");
    public static void skipMainMenu_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("skipMainMenu", value);

    public static bool localMultiplayerTest_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("localMultiplayerTest");
    public static void localMultiplayerTest_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("localMultiplayerTest", value);

    public static bool runStarted_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("runStarted");
    public static void runStarted_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("runStarted", value);

    public static RunManagerPUN runManagerPUN_Get(this RunManager runmanager)
        => runmanager.GetField<RunManagerPUN>("runManagerPUN");
    public static void runManagerPUN_Set(this RunManager runmanager, RunManagerPUN value)
        => runmanager.SetField("runManagerPUN", value);

    public static Level levelPrevious_Get(this RunManager runmanager)
        => runmanager.GetField<Level>("levelPrevious");
    public static void levelPrevious_Set(this RunManager runmanager, Level value)
        => runmanager.SetField("levelPrevious", value);

    public static Level previousRunLevel_Get(this RunManager runmanager)
        => runmanager.GetField<Level>("previousRunLevel");
    public static void previousRunLevel_Set(this RunManager runmanager, Level value)
        => runmanager.SetField("previousRunLevel", value);

    public static bool restarting_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("restarting");
    public static void restarting_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("restarting", value);

    public static bool restartingDone_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("restartingDone");
    public static void restartingDone_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("restartingDone", value);

    public static int levelsMax_Get(this RunManager runmanager)
        => runmanager.GetField<int>("levelsMax");
    public static void levelsMax_Set(this RunManager runmanager, int value)
        => runmanager.SetField("levelsMax", value);

    public static int runLives_Get(this RunManager runmanager)
        => runmanager.GetField<int>("runLives");
    public static void runLives_Set(this RunManager runmanager, int value)
        => runmanager.SetField("runLives", value);

    public static bool levelFailed_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("levelFailed");
    public static void levelFailed_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("levelFailed", value);

    public static bool waitToChangeScene_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("waitToChangeScene");
    public static void waitToChangeScene_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("waitToChangeScene", value);

    public static bool lobbyJoin_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("lobbyJoin");
    public static void lobbyJoin_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("lobbyJoin", value);

    public static bool masterSwitched_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("masterSwitched");
    public static void masterSwitched_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("masterSwitched", value);

    public static bool gameOver_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("gameOver");
    public static void gameOver_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("gameOver", value);

    public static bool allPlayersDead_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("allPlayersDead");
    public static void allPlayersDead_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("allPlayersDead", value);

    public static List<EnemySetup> enemiesSpawnedToDelete_Get(this RunManager runmanager)
        => runmanager.GetField<List<EnemySetup>>("enemiesSpawnedToDelete");
    public static void enemiesSpawnedToDelete_Set(this RunManager runmanager, List<EnemySetup> value)
        => runmanager.SetField("enemiesSpawnedToDelete", value);

    public static bool skipLoadingUI_Get(this RunManager runmanager)
        => runmanager.GetField<bool>("skipLoadingUI");
    public static void skipLoadingUI_Set(this RunManager runmanager, bool value)
        => runmanager.SetField("skipLoadingUI", value);

    public static Color loadingFadeColor_Get(this RunManager runmanager)
        => runmanager.GetField<Color>("loadingFadeColor");
    public static void loadingFadeColor_Set(this RunManager runmanager, Color value)
        => runmanager.SetField("loadingFadeColor", value);

    public static float loadingAnimationTime_Get(this RunManager runmanager)
        => runmanager.GetField<float>("loadingAnimationTime");
    public static void loadingAnimationTime_Set(this RunManager runmanager, float value)
        => runmanager.SetField("loadingAnimationTime", value);

    public static List<PlayerVoiceChat> voiceChats_Get(this RunManager runmanager)
        => runmanager.GetField<List<PlayerVoiceChat>>("voiceChats");
    public static void voiceChats_Set(this RunManager runmanager, List<PlayerVoiceChat> value)
        => runmanager.SetField("voiceChats", value);

}
