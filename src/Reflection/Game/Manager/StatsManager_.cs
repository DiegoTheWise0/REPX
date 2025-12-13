using REPX.Extensions;

namespace REPX.Reflection.Game.Manager;

public static class StatsManager_
{
    public static void Awake(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(Awake));

    public static void Update(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(Update));

    public static void Start(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(Start));

    public static void PlayerInventorySpotsInit(this StatsManager statsmanager, string _steamID)
        => statsmanager.InvokeMethod(nameof(PlayerInventorySpotsInit), _steamID);

    public static void SaveFileGetRunStat(this StatsManager statsmanager, string fileName, string _runStat)
        => statsmanager.InvokeMethod(nameof(SaveFileGetRunStat), fileName, _runStat);

    public static void RunStartStats(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(RunStartStats));

    public static void PlayerAddName(this StatsManager statsmanager, string _steamID, string _playerName)
        => statsmanager.InvokeMethod(nameof(PlayerAddName), _steamID, _playerName);

    public static void AddingItem(this StatsManager statsmanager, string itemName, int index, int photonViewID, ItemAttributes itemAttributes)
        => statsmanager.InvokeMethod(nameof(AddingItem), itemName, index, photonViewID, itemAttributes);

    public static void DebugSync(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(DebugSync));

    public static void LoadItemsFromFolder(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(LoadItemsFromFolder));

    public static void ManualEntry(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(ManualEntry));

    public static void PlayersAddAll(this StatsManager statsmanager)
        => statsmanager.InvokeMethod(nameof(PlayersAddAll));

    public static string dateAndTime_Get(this StatsManager statsmanager)
        => statsmanager.GetField<string>("dateAndTime");
    public static void dateAndTime_Set(this StatsManager statsmanager, string value)
        => statsmanager.SetField("dateAndTime", value);

    public static string teamName_Get(this StatsManager statsmanager)
        => statsmanager.GetField<string>("teamName");
    public static void teamName_Set(this StatsManager statsmanager, string value)
        => statsmanager.SetField("teamName", value);

    public static string totallyNormalString_Get(this StatsManager statsmanager)
        => statsmanager.GetField<string>("totallyNormalString");
    public static void totallyNormalString_Set(this StatsManager statsmanager, string value)
        => statsmanager.SetField("totallyNormalString", value);

    public static int playerColorIndex_Get(this StatsManager statsmanager)
        => statsmanager.GetField<int>("playerColorIndex");
    public static void playerColorIndex_Set(this StatsManager statsmanager, int value)
        => statsmanager.SetField("playerColorIndex", value);

    public static List<string> takenItemNames_Get(this StatsManager statsmanager)
        => statsmanager.GetField<List<string>>("takenItemNames");
    public static void takenItemNames_Set(this StatsManager statsmanager, List<string> value)
        => statsmanager.SetField("takenItemNames", value);

    public static float timePlayed_Get(this StatsManager statsmanager)
        => statsmanager.GetField<float>("timePlayed");
    public static void timePlayed_Set(this StatsManager statsmanager, float value)
        => statsmanager.SetField("timePlayed", value);

    public static string saveFileCurrent_Get(this StatsManager statsmanager)
        => statsmanager.GetField<string>("saveFileCurrent");
    public static void saveFileCurrent_Set(this StatsManager statsmanager, string value)
        => statsmanager.SetField("saveFileCurrent", value);

    public static bool saveFileReady_Get(this StatsManager statsmanager)
        => statsmanager.GetField<bool>("saveFileReady");
    public static void saveFileReady_Set(this StatsManager statsmanager, bool value)
        => statsmanager.SetField("saveFileReady", value);

    public static List<string> doNotSaveTheseDictionaries_Get(this StatsManager statsmanager)
        => statsmanager.GetField<List<string>>("doNotSaveTheseDictionaries");
    public static void doNotSaveTheseDictionaries_Set(this StatsManager statsmanager, List<string> value)
        => statsmanager.SetField("doNotSaveTheseDictionaries", value);

}
