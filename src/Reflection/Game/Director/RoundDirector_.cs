using Photon.Pun;
using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Director;

public static class RoundDirector_
{
    public static void Awake(this RoundDirector rounddirector)
        => rounddirector.InvokeMethod(nameof(Awake));

    public static IEnumerator StartRound(this RoundDirector rounddirector)
        => rounddirector.GetCoroutine(nameof(StartRound));

    public static void StartRoundLogic(this RoundDirector rounddirector, int value)
        => rounddirector.InvokeMethod(nameof(StartRoundLogic), value);

    public static void StartRoundRPC(this RoundDirector rounddirector, int value)
        => rounddirector.InvokeMethod(nameof(StartRoundRPC), value);

    public static void Start(this RoundDirector rounddirector)
        => rounddirector.InvokeMethod(nameof(Start));

    public static void Update(this RoundDirector rounddirector)
        => rounddirector.InvokeMethod(nameof(Update));

    public static void ExtractionCompletedAllRPC(this RoundDirector rounddirector)
        => rounddirector.InvokeMethod(nameof(ExtractionCompletedAllRPC));

    public static PhotonView photonView_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<PhotonView>("photonView");
    public static void photonView_Set(this RoundDirector rounddirector, PhotonView value)
        => rounddirector.SetField("photonView", value);

    public static bool debugLowHaul_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<bool>("debugLowHaul");
    public static void debugLowHaul_Set(this RoundDirector rounddirector, bool value)
        => rounddirector.SetField("debugLowHaul", value);

    public static int currentHaul_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("currentHaul");
    public static void currentHaul_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("currentHaul", value);

    public static int totalHaul_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("totalHaul");
    public static void totalHaul_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("totalHaul", value);

    public static int currentHaulMax_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("currentHaulMax");
    public static void currentHaulMax_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("currentHaulMax", value);

    public static int haulGoal_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("haulGoal");
    public static void haulGoal_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("haulGoal", value);

    public static int haulGoalMax_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("haulGoalMax");
    public static void haulGoalMax_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("haulGoalMax", value);

    public static int deadPlayers_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("deadPlayers");
    public static void deadPlayers_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("deadPlayers", value);

    public static int extractionPoints_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("extractionPoints");
    public static void extractionPoints_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("extractionPoints", value);

    public static int extractionPointSurplus_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("extractionPointSurplus");
    public static void extractionPointSurplus_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("extractionPointSurplus", value);

    public static int extractionPointsCompleted_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("extractionPointsCompleted");
    public static void extractionPointsCompleted_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("extractionPointsCompleted", value);

    public static int extractionHaulGoal_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<int>("extractionHaulGoal");
    public static void extractionHaulGoal_Set(this RoundDirector rounddirector, int value)
        => rounddirector.SetField("extractionHaulGoal", value);

    public static bool extractionPointActive_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<bool>("extractionPointActive");
    public static void extractionPointActive_Set(this RoundDirector rounddirector, bool value)
        => rounddirector.SetField("extractionPointActive", value);

    public static List<GameObject> extractionPointList_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<List<GameObject>>("extractionPointList");
    public static void extractionPointList_Set(this RoundDirector rounddirector, List<GameObject> value)
        => rounddirector.SetField("extractionPointList", value);

    public static ExtractionPoint extractionPointCurrent_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<ExtractionPoint>("extractionPointCurrent");
    public static void extractionPointCurrent_Set(this RoundDirector rounddirector, ExtractionPoint value)
        => rounddirector.SetField("extractionPointCurrent", value);

    public static bool extractionPointsFetched_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<bool>("extractionPointsFetched");
    public static void extractionPointsFetched_Set(this RoundDirector rounddirector, bool value)
        => rounddirector.SetField("extractionPointsFetched", value);

    public static bool allExtractionPointsCompleted_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<bool>("allExtractionPointsCompleted");
    public static void allExtractionPointsCompleted_Set(this RoundDirector rounddirector, bool value)
        => rounddirector.SetField("allExtractionPointsCompleted", value);

    public static List<PhysGrabObject> physGrabObjects_Get(this RoundDirector rounddirector)
        => rounddirector.GetField<List<PhysGrabObject>>("physGrabObjects");
    public static void physGrabObjects_Set(this RoundDirector rounddirector, List<PhysGrabObject> value)
        => rounddirector.SetField("physGrabObjects", value);

}
