namespace REPX.Extensions.Game.Director;

public static class GameDirector_
{
    public static void Awake(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(Awake));

    public static void Start(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(Start));

    public static void gameStateLoad(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(gameStateLoad));

    public static void gameStateStart(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(gameStateStart));

    public static void gameStateMain(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(gameStateMain));

    public static void gameStateOutro(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(gameStateOutro));

    public static void gameStateEnd(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(gameStateEnd));

    public static void gameStateDeath(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(gameStateDeath));

    public static void Update(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(Update));

    public static void LateUpdate(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(LateUpdate));

    public static void FPSImpulses(this GameDirector gamedirector)
        => gamedirector.InvokeMethod(nameof(FPSImpulses));

    public static float gameStateTimer_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("gameStateTimer");
    public static void gameStateTimer_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("gameStateTimer", value);

    public static bool gameStateStartImpulse_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("gameStateStartImpulse");
    public static void gameStateStartImpulse_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("gameStateStartImpulse", value);

    public static float DisableInputTimer_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("DisableInputTimer");
    public static void DisableInputTimer_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("DisableInputTimer", value);

    public static bool outroStart_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("outroStart");
    public static void outroStart_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("outroStart", value);

    public static float deathFreezeTime_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("deathFreezeTime");
    public static void deathFreezeTime_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("deathFreezeTime", value);

    public static float deathFreezeTimer_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("deathFreezeTimer");
    public static void deathFreezeTimer_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("deathFreezeTimer", value);

    public static float timer1FPS_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("timer1FPS");
    public static void timer1FPS_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("timer1FPS", value);

    public static float timer5FPS_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("timer5FPS");
    public static void timer5FPS_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("timer5FPS", value);

    public static float timer15FPS_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("timer15FPS");
    public static void timer15FPS_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("timer15FPS", value);

    public static float timer30FPS_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("timer30FPS");
    public static void timer30FPS_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("timer30FPS", value);

    public static float timer60FPS_Get(this GameDirector gamedirector)
        => gamedirector.GetField<float>("timer60FPS");
    public static void timer60FPS_Set(this GameDirector gamedirector, float value)
        => gamedirector.SetField("timer60FPS", value);

    public static bool fpsImpulse1_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("fpsImpulse1");
    public static void fpsImpulse1_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("fpsImpulse1", value);

    public static bool fpsImpulse5_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("fpsImpulse5");
    public static void fpsImpulse5_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("fpsImpulse5", value);

    public static bool fpsImpulse15_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("fpsImpulse15");
    public static void fpsImpulse15_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("fpsImpulse15", value);

    public static bool fpsImpulse30_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("fpsImpulse30");
    public static void fpsImpulse30_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("fpsImpulse30", value);

    public static bool fpsImpulse60_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("fpsImpulse60");
    public static void fpsImpulse60_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("fpsImpulse60", value);

    public static bool greenScreenActive_Get(this GameDirector gamedirector)
        => gamedirector.GetField<bool>("greenScreenActive");
    public static void greenScreenActive_Set(this GameDirector gamedirector, bool value)
        => gamedirector.SetField("greenScreenActive", value);

}
