using Photon.Pun;
using REPX.Extensions;
using UnityEngine;

namespace REPX.Reflection.Game.Enemys;

public static class EnemyHealth_
{
    public static void Awake(this EnemyHealth enemyhealth)
        => enemyhealth.InvokeMethod(nameof(Awake));

    public static void Update(this EnemyHealth enemyhealth)
        => enemyhealth.InvokeMethod(nameof(Update));

    public static void Death(this EnemyHealth enemyhealth, Vector3 _deathDirection)
        => enemyhealth.InvokeMethod(nameof(Death), _deathDirection);

    public static PhotonView photonView_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<PhotonView>("photonView");
    public static void photonView_Set(this EnemyHealth enemyhealth, PhotonView value)
        => enemyhealth.SetField("photonView", value);

    public static Enemy enemy_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<Enemy>("enemy");
    public static void enemy_Set(this EnemyHealth enemyhealth, Enemy value)
        => enemyhealth.SetField("enemy", value);

    public static int healthCurrent_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<int>("healthCurrent");
    public static void healthCurrent_Set(this EnemyHealth enemyhealth, int value)
        => enemyhealth.SetField("healthCurrent", value);

    public static bool deadImpulse_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<bool>("deadImpulse");
    public static void deadImpulse_Set(this EnemyHealth enemyhealth, bool value)
        => enemyhealth.SetField("deadImpulse", value);

    public static bool dead_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<bool>("dead");
    public static void dead_Set(this EnemyHealth enemyhealth, bool value)
        => enemyhealth.SetField("dead", value);

    public static float deadImpulseTimer_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<float>("deadImpulseTimer");
    public static void deadImpulseTimer_Set(this EnemyHealth enemyhealth, float value)
        => enemyhealth.SetField("deadImpulseTimer", value);

    public static float objectHurtStunTime_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<float>("objectHurtStunTime");
    public static void objectHurtStunTime_Set(this EnemyHealth enemyhealth, float value)
        => enemyhealth.SetField("objectHurtStunTime", value);

    public static List<MeshRenderer> renderers_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<List<MeshRenderer>>("renderers");
    public static void renderers_Set(this EnemyHealth enemyhealth, List<MeshRenderer> value)
        => enemyhealth.SetField("renderers", value);

    public static List<Material> sharedMaterials_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<List<Material>>("sharedMaterials");
    public static void sharedMaterials_Set(this EnemyHealth enemyhealth, List<Material> value)
        => enemyhealth.SetField("sharedMaterials", value);

    public static List<Material> instancedMaterials_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<List<Material>>("instancedMaterials");
    public static void instancedMaterials_Set(this EnemyHealth enemyhealth, List<Material> value)
        => enemyhealth.SetField("instancedMaterials", value);

    public static int spawnValuableCurrent_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<int>("spawnValuableCurrent");
    public static void spawnValuableCurrent_Set(this EnemyHealth enemyhealth, int value)
        => enemyhealth.SetField("spawnValuableCurrent", value);

    public static Vector3 hurtDirection_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<Vector3>("hurtDirection");
    public static void hurtDirection_Set(this EnemyHealth enemyhealth, Vector3 value)
        => enemyhealth.SetField("hurtDirection", value);

    public static bool hurtEffect_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<bool>("hurtEffect");
    public static void hurtEffect_Set(this EnemyHealth enemyhealth, bool value)
        => enemyhealth.SetField("hurtEffect", value);

    public static AnimationCurve hurtCurve_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<AnimationCurve>("hurtCurve");
    public static void hurtCurve_Set(this EnemyHealth enemyhealth, AnimationCurve value)
        => enemyhealth.SetField("hurtCurve", value);

    public static float hurtLerp_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<float>("hurtLerp");
    public static void hurtLerp_Set(this EnemyHealth enemyhealth, float value)
        => enemyhealth.SetField("hurtLerp", value);

    public static bool onHurtImpulse_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<bool>("onHurtImpulse");
    public static void onHurtImpulse_Set(this EnemyHealth enemyhealth, bool value)
        => enemyhealth.SetField("onHurtImpulse", value);

    public static PlayerAvatar onObjectHurtPlayer_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<PlayerAvatar>("onObjectHurtPlayer");
    public static void onObjectHurtPlayer_Set(this EnemyHealth enemyhealth, PlayerAvatar value)
        => enemyhealth.SetField("onObjectHurtPlayer", value);

    public static int materialHurtColor_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<int>("materialHurtColor");
    public static void materialHurtColor_Set(this EnemyHealth enemyhealth, int value)
        => enemyhealth.SetField("materialHurtColor", value);

    public static int materialHurtAmount_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<int>("materialHurtAmount");
    public static void materialHurtAmount_Set(this EnemyHealth enemyhealth, int value)
        => enemyhealth.SetField("materialHurtAmount", value);

    public static float objectHurtDisableTimer_Get(this EnemyHealth enemyhealth)
        => enemyhealth.GetField<float>("objectHurtDisableTimer");
    public static void objectHurtDisableTimer_Set(this EnemyHealth enemyhealth, float value)
        => enemyhealth.SetField("objectHurtDisableTimer", value);

}
