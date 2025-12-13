using Photon.Pun;
using UnityEngine;

namespace REPX.Extensions.Game.Director;

public static class ValuableDirector_
{
    public static void Awake(this ValuableDirector valuabledirector)
        => valuabledirector.InvokeMethod(nameof(Awake));

    public static void Start(this ValuableDirector valuabledirector)
        => valuabledirector.InvokeMethod(nameof(Start));

    public static void Spawn(this ValuableDirector valuabledirector, GameObject _valuable, ValuableVolume _volume, string _path)
        => valuabledirector.InvokeMethod(nameof(Spawn), _valuable, _volume, _path);

    public static void ValuablesTargetSetRPC(this ValuableDirector valuabledirector, int _amount)
        => valuabledirector.InvokeMethod(nameof(ValuablesTargetSetRPC), _amount);

    public static void PlayerReadyRPC(this ValuableDirector valuabledirector)
        => valuabledirector.InvokeMethod(nameof(PlayerReadyRPC));

    public static void VolumesAndSwitchSetupRPC(this ValuableDirector valuabledirector)
        => valuabledirector.InvokeMethod(nameof(VolumesAndSwitchSetupRPC));

    public static void VolumesAndSwitchReadyRPC(this ValuableDirector valuabledirector)
        => valuabledirector.InvokeMethod(nameof(VolumesAndSwitchReadyRPC));

    public static PhotonView PhotonView_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<PhotonView>("PhotonView");
    public static void PhotonView_Set(this ValuableDirector valuabledirector, PhotonView value)
        => valuabledirector.SetField("PhotonView", value);

    public static int valuableSpawnPlayerReady_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("valuableSpawnPlayerReady");
    public static void valuableSpawnPlayerReady_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("valuableSpawnPlayerReady", value);

    public static int valuableSpawnAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("valuableSpawnAmount");
    public static void valuableSpawnAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("valuableSpawnAmount", value);

    public static int valuableTargetAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("valuableTargetAmount");
    public static void valuableTargetAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("valuableTargetAmount", value);

    public static int switchSetupPlayerReady_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("switchSetupPlayerReady");
    public static void switchSetupPlayerReady_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("switchSetupPlayerReady", value);

    public static string resourcePath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("resourcePath");
    public static void resourcePath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("resourcePath", value);

    public static int totalMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("totalMaxAmount");
    public static void totalMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("totalMaxAmount", value);

    public static int tinyMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("tinyMaxAmount");
    public static void tinyMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("tinyMaxAmount", value);

    public static string tinyPath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("tinyPath");
    public static void tinyPath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("tinyPath", value);

    public static List<GameObject> tinyValuables_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<GameObject>>("tinyValuables");
    public static void tinyValuables_Set(this ValuableDirector valuabledirector, List<GameObject> value)
        => valuabledirector.SetField("tinyValuables", value);

    public static List<ValuableVolume> tinyVolumes_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<ValuableVolume>>("tinyVolumes");
    public static void tinyVolumes_Set(this ValuableDirector valuabledirector, List<ValuableVolume> value)
        => valuabledirector.SetField("tinyVolumes", value);

    public static int smallMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("smallMaxAmount");
    public static void smallMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("smallMaxAmount", value);

    public static string smallPath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("smallPath");
    public static void smallPath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("smallPath", value);

    public static List<GameObject> smallValuables_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<GameObject>>("smallValuables");
    public static void smallValuables_Set(this ValuableDirector valuabledirector, List<GameObject> value)
        => valuabledirector.SetField("smallValuables", value);

    public static List<ValuableVolume> smallVolumes_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<ValuableVolume>>("smallVolumes");
    public static void smallVolumes_Set(this ValuableDirector valuabledirector, List<ValuableVolume> value)
        => valuabledirector.SetField("smallVolumes", value);

    public static int mediumMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("mediumMaxAmount");
    public static void mediumMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("mediumMaxAmount", value);

    public static string mediumPath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("mediumPath");
    public static void mediumPath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("mediumPath", value);

    public static List<GameObject> mediumValuables_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<GameObject>>("mediumValuables");
    public static void mediumValuables_Set(this ValuableDirector valuabledirector, List<GameObject> value)
        => valuabledirector.SetField("mediumValuables", value);

    public static List<ValuableVolume> mediumVolumes_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<ValuableVolume>>("mediumVolumes");
    public static void mediumVolumes_Set(this ValuableDirector valuabledirector, List<ValuableVolume> value)
        => valuabledirector.SetField("mediumVolumes", value);

    public static int bigMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("bigMaxAmount");
    public static void bigMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("bigMaxAmount", value);

    public static string bigPath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("bigPath");
    public static void bigPath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("bigPath", value);

    public static List<GameObject> bigValuables_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<GameObject>>("bigValuables");
    public static void bigValuables_Set(this ValuableDirector valuabledirector, List<GameObject> value)
        => valuabledirector.SetField("bigValuables", value);

    public static List<ValuableVolume> bigVolumes_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<ValuableVolume>>("bigVolumes");
    public static void bigVolumes_Set(this ValuableDirector valuabledirector, List<ValuableVolume> value)
        => valuabledirector.SetField("bigVolumes", value);

    public static int wideMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("wideMaxAmount");
    public static void wideMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("wideMaxAmount", value);

    public static string widePath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("widePath");
    public static void widePath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("widePath", value);

    public static List<GameObject> wideValuables_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<GameObject>>("wideValuables");
    public static void wideValuables_Set(this ValuableDirector valuabledirector, List<GameObject> value)
        => valuabledirector.SetField("wideValuables", value);

    public static List<ValuableVolume> wideVolumes_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<ValuableVolume>>("wideVolumes");
    public static void wideVolumes_Set(this ValuableDirector valuabledirector, List<ValuableVolume> value)
        => valuabledirector.SetField("wideVolumes", value);

    public static int tallMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("tallMaxAmount");
    public static void tallMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("tallMaxAmount", value);

    public static string tallPath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("tallPath");
    public static void tallPath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("tallPath", value);

    public static List<GameObject> tallValuables_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<GameObject>>("tallValuables");
    public static void tallValuables_Set(this ValuableDirector valuabledirector, List<GameObject> value)
        => valuabledirector.SetField("tallValuables", value);

    public static List<ValuableVolume> tallVolumes_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<ValuableVolume>>("tallVolumes");
    public static void tallVolumes_Set(this ValuableDirector valuabledirector, List<ValuableVolume> value)
        => valuabledirector.SetField("tallVolumes", value);

    public static int veryTallMaxAmount_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<int>("veryTallMaxAmount");
    public static void veryTallMaxAmount_Set(this ValuableDirector valuabledirector, int value)
        => valuabledirector.SetField("veryTallMaxAmount", value);

    public static string veryTallPath_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<string>("veryTallPath");
    public static void veryTallPath_Set(this ValuableDirector valuabledirector, string value)
        => valuabledirector.SetField("veryTallPath", value);

    public static List<GameObject> veryTallValuables_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<GameObject>>("veryTallValuables");
    public static void veryTallValuables_Set(this ValuableDirector valuabledirector, List<GameObject> value)
        => valuabledirector.SetField("veryTallValuables", value);

    public static List<ValuableVolume> veryTallVolumes_Get(this ValuableDirector valuabledirector)
        => valuabledirector.GetField<List<ValuableVolume>>("veryTallVolumes");
    public static void veryTallVolumes_Set(this ValuableDirector valuabledirector, List<ValuableVolume> value)
        => valuabledirector.SetField("veryTallVolumes", value);

}
