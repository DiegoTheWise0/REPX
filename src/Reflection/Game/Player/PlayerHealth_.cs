using Photon.Pun;
using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Player;

public static class PlayerHealth_
{
    public static void Awake(this PlayerHealth playerhealth)
        => playerhealth.InvokeMethod(nameof(Awake));

    public static void Start(this PlayerHealth playerhealth)
        => playerhealth.InvokeMethod(nameof(Start));

    public static IEnumerator Fetch(this PlayerHealth playerhealth)
        => playerhealth.GetCoroutine(nameof(Fetch));

    public static void Update(this PlayerHealth playerhealth)
        => playerhealth.InvokeMethod(nameof(Update));

    public static void EyeMaterialSetup(this PlayerHealth playerhealth)
        => playerhealth.InvokeMethod(nameof(EyeMaterialSetup));

    public static PlayerAvatar playerAvatar_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<PlayerAvatar>("playerAvatar");
    public static void playerAvatar_Set(this PlayerHealth playerhealth, PlayerAvatar value)
        => playerhealth.SetField("playerAvatar", value);

    public static PhotonView photonView_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<PhotonView>("photonView");
    public static void photonView_Set(this PlayerHealth playerhealth, PhotonView value)
        => playerhealth.SetField("photonView", value);

    public static bool hurtFreeze_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<bool>("hurtFreeze");
    public static void hurtFreeze_Set(this PlayerHealth playerhealth, bool value)
        => playerhealth.SetField("hurtFreeze", value);

    public static float hurtFreezeTimer_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<float>("hurtFreezeTimer");
    public static void hurtFreezeTimer_Set(this PlayerHealth playerhealth, float value)
        => playerhealth.SetField("hurtFreezeTimer", value);

    public static bool healthSet_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<bool>("healthSet");
    public static void healthSet_Set(this PlayerHealth playerhealth, bool value)
        => playerhealth.SetField("healthSet", value);

    public static int health_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<int>("health");
    public static void health_Set(this PlayerHealth playerhealth, int value)
        => playerhealth.SetField("health", value);

    public static int healthPrevious_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<int>("healthPrevious");
    public static void healthPrevious_Set(this PlayerHealth playerhealth, int value)
        => playerhealth.SetField("healthPrevious", value);

    public static int maxHealth_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<int>("maxHealth");
    public static void maxHealth_Set(this PlayerHealth playerhealth, int value)
        => playerhealth.SetField("maxHealth", value);

    public static bool godMode_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<bool>("godMode");
    public static void godMode_Set(this PlayerHealth playerhealth, bool value)
        => playerhealth.SetField("godMode", value);

    public static List<MeshRenderer> renderers_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<List<MeshRenderer>>("renderers");
    public static void renderers_Set(this PlayerHealth playerhealth, List<MeshRenderer> value)
        => playerhealth.SetField("renderers", value);

    public static List<Material> sharedMaterials_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<List<Material>>("sharedMaterials");
    public static void sharedMaterials_Set(this PlayerHealth playerhealth, List<Material> value)
        => playerhealth.SetField("sharedMaterials", value);

    public static List<Material> instancedMaterials_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<List<Material>>("instancedMaterials");
    public static void instancedMaterials_Set(this PlayerHealth playerhealth, List<Material> value)
        => playerhealth.SetField("instancedMaterials", value);

    public static int materialHurtAmount_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<int>("materialHurtAmount");
    public static void materialHurtAmount_Set(this PlayerHealth playerhealth, int value)
        => playerhealth.SetField("materialHurtAmount", value);

    public static int materialHurtColor_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<int>("materialHurtColor");
    public static void materialHurtColor_Set(this PlayerHealth playerhealth, int value)
        => playerhealth.SetField("materialHurtColor", value);

    public static Material bodyMaterial_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Material>("bodyMaterial");
    public static void bodyMaterial_Set(this PlayerHealth playerhealth, Material value)
        => playerhealth.SetField("bodyMaterial", value);

    public static Material eyeMaterial_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Material>("eyeMaterial");
    public static void eyeMaterial_Set(this PlayerHealth playerhealth, Material value)
        => playerhealth.SetField("eyeMaterial", value);

    public static Material pupilMaterial_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Material>("pupilMaterial");
    public static void pupilMaterial_Set(this PlayerHealth playerhealth, Material value)
        => playerhealth.SetField("pupilMaterial", value);

    public static Material healthMaterial_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Material>("healthMaterial");
    public static void healthMaterial_Set(this PlayerHealth playerhealth, Material value)
        => playerhealth.SetField("healthMaterial", value);

    public static int healthMaterialAmount_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<int>("healthMaterialAmount");
    public static void healthMaterialAmount_Set(this PlayerHealth playerhealth, int value)
        => playerhealth.SetField("healthMaterialAmount", value);

    public static bool materialEffect_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<bool>("materialEffect");
    public static void materialEffect_Set(this PlayerHealth playerhealth, bool value)
        => playerhealth.SetField("materialEffect", value);

    public static Color materialEffectColor_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Color>("materialEffectColor");
    public static void materialEffectColor_Set(this PlayerHealth playerhealth, Color value)
        => playerhealth.SetField("materialEffectColor", value);

    public static AnimationCurve materialEffectCurve_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<AnimationCurve>("materialEffectCurve");
    public static void materialEffectCurve_Set(this PlayerHealth playerhealth, AnimationCurve value)
        => playerhealth.SetField("materialEffectCurve", value);

    public static float materialEffectLerp_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<float>("materialEffectLerp");
    public static void materialEffectLerp_Set(this PlayerHealth playerhealth, float value)
        => playerhealth.SetField("materialEffectLerp", value);

    public static float overrideEyeMaterialLerp_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<float>("overrideEyeMaterialLerp");
    public static void overrideEyeMaterialLerp_Set(this PlayerHealth playerhealth, float value)
        => playerhealth.SetField("overrideEyeMaterialLerp", value);

    public static float overrideEyeMaterialLerpPrevious_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<float>("overrideEyeMaterialLerpPrevious");
    public static void overrideEyeMaterialLerpPrevious_Set(this PlayerHealth playerhealth, float value)
        => playerhealth.SetField("overrideEyeMaterialLerpPrevious", value);

    public static float overrideEyeMaterialTimer_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<float>("overrideEyeMaterialTimer");
    public static void overrideEyeMaterialTimer_Set(this PlayerHealth playerhealth, float value)
        => playerhealth.SetField("overrideEyeMaterialTimer", value);

    public static Color overrideEyeMaterialColor_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Color>("overrideEyeMaterialColor");
    public static void overrideEyeMaterialColor_Set(this PlayerHealth playerhealth, Color value)
        => playerhealth.SetField("overrideEyeMaterialColor", value);

    public static Color overridePupilMaterialColor_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Color>("overridePupilMaterialColor");
    public static void overridePupilMaterialColor_Set(this PlayerHealth playerhealth, Color value)
        => playerhealth.SetField("overridePupilMaterialColor", value);

    public static Color overrideEyeLightColor_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<Color>("overrideEyeLightColor");
    public static void overrideEyeLightColor_Set(this PlayerHealth playerhealth, Color value)
        => playerhealth.SetField("overrideEyeLightColor", value);

    public static float overrideEyeLightIntensity_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<float>("overrideEyeLightIntensity");
    public static void overrideEyeLightIntensity_Set(this PlayerHealth playerhealth, float value)
        => playerhealth.SetField("overrideEyeLightIntensity", value);

    public static bool overrideEyeActive_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<bool>("overrideEyeActive");
    public static void overrideEyeActive_Set(this PlayerHealth playerhealth, bool value)
        => playerhealth.SetField("overrideEyeActive", value);

    public static bool overrideEyeActivePrevious_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<bool>("overrideEyeActivePrevious");
    public static void overrideEyeActivePrevious_Set(this PlayerHealth playerhealth, bool value)
        => playerhealth.SetField("overrideEyeActivePrevious", value);

    public static int overrideEyePriority_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<int>("overrideEyePriority");
    public static void overrideEyePriority_Set(this PlayerHealth playerhealth, int value)
        => playerhealth.SetField("overrideEyePriority", value);

    public static float invincibleTimer_Get(this PlayerHealth playerhealth)
        => playerhealth.GetField<float>("invincibleTimer");
    public static void invincibleTimer_Set(this PlayerHealth playerhealth, float value)
        => playerhealth.SetField("invincibleTimer", value);

}
