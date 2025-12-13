namespace REPX.Extensions.Game.Director;

public static class EnemyDirector_
{
    public static void Awake(this EnemyDirector enemydirector)
        => enemydirector.InvokeMethod(nameof(Awake));

    public static void Start(this EnemyDirector enemydirector)
        => enemydirector.InvokeMethod(nameof(Start));

    public static void Update(this EnemyDirector enemydirector)
        => enemydirector.InvokeMethod(nameof(Update));

    public static void PickEnemies(this EnemyDirector enemydirector, List<EnemySetup> _enemiesList)
        => enemydirector.InvokeMethod(nameof(PickEnemies), _enemiesList);

    public static float extractionDoneStateTimer_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("extractionDoneStateTimer");
    public static void extractionDoneStateTimer_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("extractionDoneStateTimer", value);

    public static bool extractionDoneStateImpulse_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("extractionDoneStateImpulse");
    public static void extractionDoneStateImpulse_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("extractionDoneStateImpulse", value);

    public static bool debugNoVision_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugNoVision");
    public static void debugNoVision_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugNoVision", value);

    public static float debugEnemyEnableTime_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("debugEnemyEnableTime");
    public static void debugEnemyEnableTime_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("debugEnemyEnableTime", value);

    public static float debugEnemyDisableTime_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("debugEnemyDisableTime");
    public static void debugEnemyDisableTime_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("debugEnemyDisableTime", value);

    public static bool debugEasyGrab_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugEasyGrab");
    public static void debugEasyGrab_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugEasyGrab", value);

    public static bool debugSpawnClose_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugSpawnClose");
    public static void debugSpawnClose_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugSpawnClose", value);

    public static bool debugDespawnClose_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugDespawnClose");
    public static void debugDespawnClose_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugDespawnClose", value);

    public static bool debugInvestigate_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugInvestigate");
    public static void debugInvestigate_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugInvestigate", value);

    public static bool debugShortActionTimer_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugShortActionTimer");
    public static void debugShortActionTimer_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugShortActionTimer", value);

    public static bool debugNoSpawnedPause_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugNoSpawnedPause");
    public static void debugNoSpawnedPause_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugNoSpawnedPause", value);

    public static bool debugNoSpawnIdlePause_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugNoSpawnIdlePause");
    public static void debugNoSpawnIdlePause_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugNoSpawnIdlePause", value);

    public static bool debugNoGrabMaxTime_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<bool>("debugNoGrabMaxTime");
    public static void debugNoGrabMaxTime_Set(this EnemyDirector enemydirector, bool value)
        => enemydirector.SetField("debugNoGrabMaxTime", value);

    public static int amountCurve1Value_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<int>("amountCurve1Value");
    public static void amountCurve1Value_Set(this EnemyDirector enemydirector, int value)
        => enemydirector.SetField("amountCurve1Value", value);

    public static int amountCurve2Value_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<int>("amountCurve2Value");
    public static void amountCurve2Value_Set(this EnemyDirector enemydirector, int value)
        => enemydirector.SetField("amountCurve2Value", value);

    public static int amountCurve3Value_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<int>("amountCurve3Value");
    public static void amountCurve3Value_Set(this EnemyDirector enemydirector, int value)
        => enemydirector.SetField("amountCurve3Value", value);

    public static int totalAmount_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<int>("totalAmount");
    public static void totalAmount_Set(this EnemyDirector enemydirector, int value)
        => enemydirector.SetField("totalAmount", value);

    public static List<EnemySetup> enemyList_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<List<EnemySetup>>("enemyList");
    public static void enemyList_Set(this EnemyDirector enemydirector, List<EnemySetup> value)
        => enemydirector.SetField("enemyList", value);

    public static int enemyListIndex_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<int>("enemyListIndex");
    public static void enemyListIndex_Set(this EnemyDirector enemydirector, int value)
        => enemydirector.SetField("enemyListIndex", value);

    public static float despawnedTimeMultiplier_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("despawnedTimeMultiplier");
    public static void despawnedTimeMultiplier_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("despawnedTimeMultiplier", value);

    public static float despawnedDecreaseTimer_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("despawnedDecreaseTimer");
    public static void despawnedDecreaseTimer_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("despawnedDecreaseTimer", value);

    public static float investigatePointTimer_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("investigatePointTimer");
    public static void investigatePointTimer_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("investigatePointTimer", value);

    public static float investigatePointTime_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("investigatePointTime");
    public static void investigatePointTime_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("investigatePointTime", value);

    public static float enemyActionAmount_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("enemyActionAmount");
    public static void enemyActionAmount_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("enemyActionAmount", value);

    public static float spawnIdlePauseTimer_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<float>("spawnIdlePauseTimer");
    public static void spawnIdlePauseTimer_Set(this EnemyDirector enemydirector, float value)
        => enemydirector.SetField("spawnIdlePauseTimer", value);

    public static List<EnemyValuable> enemyValuables_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<List<EnemyValuable>>("enemyValuables");
    public static void enemyValuables_Set(this EnemyDirector enemydirector, List<EnemyValuable> value)
        => enemydirector.SetField("enemyValuables", value);

    public static List<LevelPoint> enemyFirstSpawnPoints_Get(this EnemyDirector enemydirector)
        => enemydirector.GetField<List<LevelPoint>>("enemyFirstSpawnPoints");
    public static void enemyFirstSpawnPoints_Set(this EnemyDirector enemydirector, List<LevelPoint> value)
        => enemydirector.SetField("enemyFirstSpawnPoints", value);

}
