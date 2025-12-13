using REPX.Extensions;
using System.Collections;

namespace REPX.Reflection.Game.Enemys;

public static class EnemyParent_
{
    public static void Awake(this EnemyParent enemyparent)
        => enemyparent.InvokeMethod(nameof(Awake));

    public static void Update(this EnemyParent enemyparent)
        => enemyparent.InvokeMethod(nameof(Update));

    public static IEnumerator Setup(this EnemyParent enemyparent)
        => enemyparent.GetCoroutine(nameof(Setup));

    public static IEnumerator Logic(this EnemyParent enemyparent)
        => enemyparent.GetCoroutine(nameof(Logic));

    public static IEnumerator PlayerCloseLogic(this EnemyParent enemyparent)
        => enemyparent.GetCoroutine(nameof(PlayerCloseLogic));

    public static void Spawn(this EnemyParent enemyparent)
        => enemyparent.InvokeMethod(nameof(Spawn));

    public static void SpawnRPC(this EnemyParent enemyparent)
        => enemyparent.InvokeMethod(nameof(SpawnRPC));

    public static void DespawnRPC(this EnemyParent enemyparent)
        => enemyparent.InvokeMethod(nameof(DespawnRPC));
    public static IEnumerator Setup_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<IEnumerator>("Setup");
    public static void Setup_Set(this EnemyParent enemyparent, IEnumerator value)
        => enemyparent.SetField("Setup", value);

    public static IEnumerator Logic_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<IEnumerator>("Logic");
    public static void Logic_Set(this EnemyParent enemyparent, IEnumerator value)
        => enemyparent.SetField("Logic", value);

    public static IEnumerator PlayerCloseLogic_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<IEnumerator>("PlayerCloseLogic");
    public static void PlayerCloseLogic_Set(this EnemyParent enemyparent, IEnumerator value)
        => enemyparent.SetField("PlayerCloseLogic", value);
    public static bool SetupDone_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<bool>("SetupDone");
    public static void SetupDone_Set(this EnemyParent enemyparent, bool value)
        => enemyparent.SetField("SetupDone", value);

    public static bool Spawned_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<bool>("Spawned");
    public static void Spawned_Set(this EnemyParent enemyparent, bool value)
        => enemyparent.SetField("Spawned", value);

    public static Enemy Enemy_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<Enemy>("Enemy");
    public static void Enemy_Set(this EnemyParent enemyparent, Enemy value)
        => enemyparent.SetField("Enemy", value);

    public static float spawnedTimerPauseTimer_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<float>("spawnedTimerPauseTimer");
    public static void spawnedTimerPauseTimer_Set(this EnemyParent enemyparent, float value)
        => enemyparent.SetField("spawnedTimerPauseTimer", value);

    public static float valuableSpawnTimer_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<float>("valuableSpawnTimer");
    public static void valuableSpawnTimer_Set(this EnemyParent enemyparent, float value)
        => enemyparent.SetField("valuableSpawnTimer", value);

    public static bool playerClose_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<bool>("playerClose");
    public static void playerClose_Set(this EnemyParent enemyparent, bool value)
        => enemyparent.SetField("playerClose", value);

    public static bool playerVeryClose_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<bool>("playerVeryClose");
    public static void playerVeryClose_Set(this EnemyParent enemyparent, bool value)
        => enemyparent.SetField("playerVeryClose", value);

    public static bool forceLeave_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<bool>("forceLeave");
    public static void forceLeave_Set(this EnemyParent enemyparent, bool value)
        => enemyparent.SetField("forceLeave", value);

    public static List<RoomVolume> currentRooms_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<List<RoomVolume>>("currentRooms");
    public static void currentRooms_Set(this EnemyParent enemyparent, List<RoomVolume> value)
        => enemyparent.SetField("currentRooms", value);

    public static LevelPoint firstSpawnPoint_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<LevelPoint>("firstSpawnPoint");
    public static void firstSpawnPoint_Set(this EnemyParent enemyparent, LevelPoint value)
        => enemyparent.SetField("firstSpawnPoint", value);

    public static bool firstSpawnPointUsed_Get(this EnemyParent enemyparent)
        => enemyparent.GetField<bool>("firstSpawnPointUsed");
    public static void firstSpawnPointUsed_Set(this EnemyParent enemyparent, bool value)
        => enemyparent.SetField("firstSpawnPointUsed", value);

}
