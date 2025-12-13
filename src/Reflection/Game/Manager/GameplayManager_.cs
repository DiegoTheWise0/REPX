using REPX.Extensions;

namespace REPX.Reflection.Game.Manager;

public static class GameplayManager_
{
    public static void Awake(this GameplayManager gameplaymanager)
        => gameplaymanager.InvokeMethod(nameof(Awake));

    public static void Start(this GameplayManager gameplaymanager)
        => gameplaymanager.InvokeMethod(nameof(Start));

    public static void Update(this GameplayManager gameplaymanager)
        => gameplaymanager.InvokeMethod(nameof(Update));

    public static bool tips_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<bool>("tips");
    public static void tips_Set(this GameplayManager gameplaymanager, bool value)
        => gameplaymanager.SetField("tips", value);

    public static bool playerNames_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<bool>("playerNames");
    public static void playerNames_Set(this GameplayManager gameplaymanager, bool value)
        => gameplaymanager.SetField("playerNames", value);

    public static float cameraSmoothing_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("cameraSmoothing");
    public static void cameraSmoothing_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("cameraSmoothing", value);

    public static float aimSensitivity_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("aimSensitivity");
    public static void aimSensitivity_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("aimSensitivity", value);

    public static float cameraAnimation_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("cameraAnimation");
    public static void cameraAnimation_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("cameraAnimation", value);

    public static float cameraNoise_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("cameraNoise");
    public static void cameraNoise_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("cameraNoise", value);

    public static float cameraShake_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("cameraShake");
    public static void cameraShake_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("cameraShake", value);

    public static float cameraAnimationOverrideTimer_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("cameraAnimationOverrideTimer");
    public static void cameraAnimationOverrideTimer_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("cameraAnimationOverrideTimer", value);

    public static float cameraNoiseOverrideTimer_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("cameraNoiseOverrideTimer");
    public static void cameraNoiseOverrideTimer_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("cameraNoiseOverrideTimer", value);

    public static float cameraShakeOverrideTimer_Get(this GameplayManager gameplaymanager)
        => gameplaymanager.GetField<float>("cameraShakeOverrideTimer");
    public static void cameraShakeOverrideTimer_Set(this GameplayManager gameplaymanager, float value)
        => gameplaymanager.SetField("cameraShakeOverrideTimer", value);

}
