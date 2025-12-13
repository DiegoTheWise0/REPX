using Photon.Pun;
using Photon.Voice.Unity;
using REPX.Extensions;
using UnityEngine;

namespace REPX.Reflection.Game.Player;

public static class PlayerVoiceChat_
{
    public static void Awake(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(Awake));

    public static void Start(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(Start));

    public static void OverrideClipLoudnessAnimationValueTick(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(OverrideClipLoudnessAnimationValueTick));

    public static void FixedUpdate(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(FixedUpdate));

    public static void Update(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(Update));

    public static void LateUpdate(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(LateUpdate));

    public static void OnDestroy(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(OnDestroy));

    public static void TtsFollowVoiceSettings(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(TtsFollowVoiceSettings));

    public static void OverridePitchTick(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(OverridePitchTick));

    public static void OverridePitchLogic(this PlayerVoiceChat playervoicechat)
        => playervoicechat.InvokeMethod(nameof(OverridePitchLogic));

    public static bool debug_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("debug");
    public static void debug_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("debug", value);

    public static float debugTalkingTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("debugTalkingTimer");
    public static void debugTalkingTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("debugTalkingTimer", value);

    public static float debugTalkingCooldown_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("debugTalkingCooldown");
    public static void debugTalkingCooldown_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("debugTalkingCooldown", value);

    public static bool inLobbyMixer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("inLobbyMixer");
    public static void inLobbyMixer_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("inLobbyMixer", value);

    public static bool inLobbyMixerTTS_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("inLobbyMixerTTS");
    public static void inLobbyMixerTTS_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("inLobbyMixerTTS", value);

    public static bool isTalking_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("isTalking");
    public static void isTalking_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("isTalking", value);

    public static bool isTalkingPrevious_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("isTalkingPrevious");
    public static void isTalkingPrevious_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("isTalkingPrevious", value);

    public static float isTalkingTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("isTalkingTimer");
    public static void isTalkingTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("isTalkingTimer", value);

    public static float isTalkingStartTime_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("isTalkingStartTime");
    public static void isTalkingStartTime_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("isTalkingStartTime", value);

    public static float voiceGain_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("voiceGain");
    public static void voiceGain_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("voiceGain", value);

    public static PhotonView photonView_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<PhotonView>("photonView");
    public static void photonView_Set(this PlayerVoiceChat playervoicechat, PhotonView value)
        => playervoicechat.SetField("photonView", value);

    public static PlayerAvatar playerAvatar_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<PlayerAvatar>("playerAvatar");
    public static void playerAvatar_Set(this PlayerVoiceChat playervoicechat, PlayerAvatar value)
        => playervoicechat.SetField("playerAvatar", value);

    public static AudioSource audioSource_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<AudioSource>("audioSource");
    public static void audioSource_Set(this PlayerVoiceChat playervoicechat, AudioSource value)
        => playervoicechat.SetField("audioSource", value);

    public static Recorder recorder_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<Recorder>("recorder");
    public static void recorder_Set(this PlayerVoiceChat playervoicechat, Recorder value)
        => playervoicechat.SetField("recorder", value);

    public static Speaker speaker_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<Speaker>("speaker");
    public static void speaker_Set(this PlayerVoiceChat playervoicechat, Speaker value)
        => playervoicechat.SetField("speaker", value);

    public static float SpatialDisableTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("SpatialDisableTimer");
    public static void SpatialDisableTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("SpatialDisableTimer", value);

    public static int sampleDataLength_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<int>("sampleDataLength");
    public static void sampleDataLength_Set(this PlayerVoiceChat playervoicechat, int value)
        => playervoicechat.SetField("sampleDataLength", value);

    public static float clipLoudnessNoTTS_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("clipLoudnessNoTTS");
    public static void clipLoudnessNoTTS_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("clipLoudnessNoTTS", value);

    public static float clipLoudnessTTS_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("clipLoudnessTTS");
    public static void clipLoudnessTTS_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("clipLoudnessTTS", value);

    public static float clipLoudness_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("clipLoudness");
    public static void clipLoudness_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("clipLoudness", value);

    public static float clipCheckTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("clipCheckTimer");
    public static void clipCheckTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("clipCheckTimer", value);

    public static string currentDeviceName_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<string>("currentDeviceName");
    public static void currentDeviceName_Set(this PlayerVoiceChat playervoicechat, string value)
        => playervoicechat.SetField("currentDeviceName", value);

    public static float investigateTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("investigateTimer");
    public static void investigateTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("investigateTimer", value);

    public static bool TTSinstantiated_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("TTSinstantiated");
    public static void TTSinstantiated_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("TTSinstantiated", value);

    public static float TTSinstantiatedTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("TTSinstantiatedTimer");
    public static void TTSinstantiatedTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("TTSinstantiatedTimer", value);

    public static float TTSPitchChangeTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("TTSPitchChangeTimer");
    public static void TTSPitchChangeTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("TTSPitchChangeTimer", value);

    public static float TTSPitchChangeTarget_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("TTSPitchChangeTarget");
    public static void TTSPitchChangeTarget_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("TTSPitchChangeTarget", value);

    public static float TTSPitchChange_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("TTSPitchChange");
    public static void TTSPitchChange_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("TTSPitchChange", value);

    public static float TTSPitchChangeSpeed_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("TTSPitchChangeSpeed");
    public static void TTSPitchChangeSpeed_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("TTSPitchChangeSpeed", value);

    public static float switchDeviceTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("switchDeviceTimer");
    public static void switchDeviceTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("switchDeviceTimer", value);

    public static int microphoneVolumeSetting_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<int>("microphoneVolumeSetting");
    public static void microphoneVolumeSetting_Set(this PlayerVoiceChat playervoicechat, int value)
        => playervoicechat.SetField("microphoneVolumeSetting", value);

    public static int microphoneVolumeSettingPrevious_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<int>("microphoneVolumeSettingPrevious");
    public static void microphoneVolumeSettingPrevious_Set(this PlayerVoiceChat playervoicechat, int value)
        => playervoicechat.SetField("microphoneVolumeSettingPrevious", value);

    public static float microphoneVolumeMultiplier_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("microphoneVolumeMultiplier");
    public static void microphoneVolumeMultiplier_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("microphoneVolumeMultiplier", value);

    public static float pitchMultiplier_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("pitchMultiplier");
    public static void pitchMultiplier_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("pitchMultiplier", value);

    public static float overridePitchTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overridePitchTimer");
    public static void overridePitchTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overridePitchTimer", value);

    public static float overridePitchMultiplierTarget_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overridePitchMultiplierTarget");
    public static void overridePitchMultiplierTarget_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overridePitchMultiplierTarget", value);

    public static float overridePitchSpeedIn_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overridePitchSpeedIn");
    public static void overridePitchSpeedIn_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overridePitchSpeedIn", value);

    public static float overridePitchSpeedOut_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overridePitchSpeedOut");
    public static void overridePitchSpeedOut_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overridePitchSpeedOut", value);

    public static float overridePitchLerp_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overridePitchLerp");
    public static void overridePitchLerp_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overridePitchLerp", value);

    public static float overridePitchTime_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overridePitchTime");
    public static void overridePitchTime_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overridePitchTime", value);

    public static bool overridePitchIsActive_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("overridePitchIsActive");
    public static void overridePitchIsActive_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("overridePitchIsActive", value);

    public static float currentBoost_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("currentBoost");
    public static void currentBoost_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("currentBoost", value);

    public static float overrideAddToClipLoudnessTimer_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overrideAddToClipLoudnessTimer");
    public static void overrideAddToClipLoudnessTimer_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overrideAddToClipLoudnessTimer", value);

    public static float overrideAddToClipLoudness_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<float>("overrideAddToClipLoudness");
    public static void overrideAddToClipLoudness_Set(this PlayerVoiceChat playervoicechat, float value)
        => playervoicechat.SetField("overrideAddToClipLoudness", value);

    public static bool recordingEnabled_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("recordingEnabled");
    public static void recordingEnabled_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("recordingEnabled", value);

    public static bool microphoneEnabled_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("microphoneEnabled");
    public static void microphoneEnabled_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("microphoneEnabled", value);

    public static bool microphoneEnabledPrevious_Get(this PlayerVoiceChat playervoicechat)
        => playervoicechat.GetField<bool>("microphoneEnabledPrevious");
    public static void microphoneEnabledPrevious_Set(this PlayerVoiceChat playervoicechat, bool value)
        => playervoicechat.SetField("microphoneEnabledPrevious", value);

}
