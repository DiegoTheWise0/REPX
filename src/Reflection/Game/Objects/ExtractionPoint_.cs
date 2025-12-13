using Photon.Pun;
using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Objects;

public static class ExtractionPoint_
{
    public static void Start(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(Start));

    public static IEnumerator MapHideOnStart(this ExtractionPoint extractionpoint)
        => extractionpoint.GetCoroutine(nameof(MapHideOnStart));

    public static void SetLightsEmissionColor(this ExtractionPoint extractionpoint, Color color)
        => extractionpoint.InvokeMethod(nameof(SetLightsEmissionColor), color);

    public static void TextBlink(this ExtractionPoint extractionpoint, Color textColorOriginal, Color textColor, float time)
        => extractionpoint.InvokeMethod(nameof(TextBlink), textColorOriginal, textColor, time);

    public static void TextBlinkLogic(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(TextBlinkLogic));

    public static void ShopButtonAnimation(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ShopButtonAnimation));

    public static void EmojiScreenGlitch(this ExtractionPoint extractionpoint, Color color)
        => extractionpoint.InvokeMethod(nameof(EmojiScreenGlitch), color);

    public static void HaulGoalSet(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.InvokeMethod(nameof(HaulGoalSet), value);

    public static void ResetLights(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ResetLights));

    public static void EmojiScreenGlitchLogic(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(EmojiScreenGlitchLogic));

    public static void HaulInternalStatsUpdate(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(HaulInternalStatsUpdate));

    public static void HaulChecker(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(HaulChecker));

    public static void UpdateEmojiText(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(UpdateEmojiText));

    public static void ThirtyFPS(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ThirtyFPS));

    public static void Update(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(Update));

    public static void StateIdle(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateIdle));

    public static void StateActive(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateActive));

    public static void HaulBarAnimateScale(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(HaulBarAnimateScale));

    public static void SetHaulText(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(SetHaulText));

    public static void SetEmojiScreen(this ExtractionPoint extractionpoint, string emoji)
        => extractionpoint.InvokeMethod(nameof(SetEmojiScreen), emoji);

    public static void ShopButtonPushVisualsStart(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ShopButtonPushVisualsStart));

    public static void StateSuccess(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateSuccess));

    public static void StateSurplus(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateSurplus));

    public static void SpawnTaxReturn(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(SpawnTaxReturn));

    public static void CancelExtraction(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(CancelExtraction));

    public static void ResetLightIntensity(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ResetLightIntensity));

    public static void StateWarning(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateWarning));

    public static void SetSpotlightColor(this ExtractionPoint extractionpoint, Color color)
        => extractionpoint.InvokeMethod(nameof(SetSpotlightColor), color);

    public static void StateCancel(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateCancel));

    public static void StateExtracting(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateExtracting));

    public static void GlitchyText(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(GlitchyText));

    public static void ThiefPunishment(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ThiefPunishment));

    public static void StateTaxReturn(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateTaxReturn));

    public static void StateComplete(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(StateComplete));

    public static void ExtractionPointSurplus(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ExtractionPointSurplus));

    public static void CalculateSurplus(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(CalculateSurplus));

    public static void SurplusLightLogic(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(SurplusLightLogic));

    public static void StateSet(this ExtractionPoint extractionpoint, ExtractionPoint.State newState)
        => extractionpoint.InvokeMethod(nameof(StateSet), newState);

    public static void StateIs(this ExtractionPoint extractionpoint, ExtractionPoint.State state)
        => extractionpoint.InvokeMethod(nameof(StateIs), state);

    public static void DestroyTheFirstPhysObjectsInHaulList(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(DestroyTheFirstPhysObjectsInHaulList));

    public static void DestroyTheFirstPhysObjectsInShopList(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(DestroyTheFirstPhysObjectsInShopList));

    public static void DestroyAllPhysObjectsInShoppingList(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(DestroyAllPhysObjectsInShoppingList));

    public static void DestroyAllPhysObjectsInHaulList(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(DestroyAllPhysObjectsInHaulList));

    public static void TubeScreenTextChange(this ExtractionPoint extractionpoint, string text, Color color)
        => extractionpoint.InvokeMethod(nameof(TubeScreenTextChange), text, color);

    public static void TubeScreenTextChangeLogic(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(TubeScreenTextChangeLogic));

    public static void ButtonToggle(this ExtractionPoint extractionpoint, bool _active)
        => extractionpoint.InvokeMethod(nameof(ButtonToggle), _active);

    public static void ButtonDenyRPC(this ExtractionPoint extractionpoint)
        => extractionpoint.InvokeMethod(nameof(ButtonDenyRPC));

    public static float haulBarTargetScale_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("haulBarTargetScale");
    public static void haulBarTargetScale_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("haulBarTargetScale", value);

    public static bool stateStart_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("stateStart");
    public static void stateStart_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("stateStart", value);

    public static float tubeScreenChangeTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("tubeScreenChangeTimer");
    public static void tubeScreenChangeTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("tubeScreenChangeTimer", value);

    public static string tubeScreenTextString_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<string>("tubeScreenTextString");
    public static void tubeScreenTextString_Set(this ExtractionPoint extractionpoint, string value)
        => extractionpoint.SetField("tubeScreenTextString", value);

    public static Color tubeScreenTextColor_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Color>("tubeScreenTextColor");
    public static void tubeScreenTextColor_Set(this ExtractionPoint extractionpoint, Color value)
        => extractionpoint.SetField("tubeScreenTextColor", value);

    public static bool buttonActive_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("buttonActive");
    public static void buttonActive_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("buttonActive", value);

    public static float buttonDenyCooldown_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("buttonDenyCooldown");
    public static void buttonDenyCooldown_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("buttonDenyCooldown", value);

    public static bool buttonDenyActive_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("buttonDenyActive");
    public static void buttonDenyActive_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("buttonDenyActive", value);

    public static float buttonDenyLerp_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("buttonDenyLerp");
    public static void buttonDenyLerp_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("buttonDenyLerp", value);

    public static Color spotLightColor_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Color>("spotLightColor");
    public static void spotLightColor_Set(this ExtractionPoint extractionpoint, Color value)
        => extractionpoint.SetField("spotLightColor", value);

    public static float stateTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("stateTimer");
    public static void stateTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("stateTimer", value);

    public static bool stateEnd_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("stateEnd");
    public static void stateEnd_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("stateEnd", value);

    public static float tubeSlamDownEval_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("tubeSlamDownEval");
    public static void tubeSlamDownEval_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("tubeSlamDownEval", value);

    public static Vector3 tubeStartPosition_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Vector3>("tubeStartPosition");
    public static void tubeStartPosition_Set(this ExtractionPoint extractionpoint, Vector3 value)
        => extractionpoint.SetField("tubeStartPosition", value);

    public static bool thirtyFPSUpdate_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("thirtyFPSUpdate");
    public static void thirtyFPSUpdate_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("thirtyFPSUpdate", value);

    public static float thirtyFPSUpdateTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("thirtyFPSUpdateTimer");
    public static void thirtyFPSUpdateTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("thirtyFPSUpdateTimer", value);

    public static Vector3 rampStartPosition_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Vector3>("rampStartPosition");
    public static void rampStartPosition_Set(this ExtractionPoint extractionpoint, Vector3 value)
        => extractionpoint.SetField("rampStartPosition", value);

    public static float hurtColliderMainTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("hurtColliderMainTimer");
    public static void hurtColliderMainTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("hurtColliderMainTimer", value);

    public static bool tubeHit_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("tubeHit");
    public static void tubeHit_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("tubeHit", value);

    public static PhotonView photonView_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<PhotonView>("photonView");
    public static void photonView_Set(this ExtractionPoint extractionpoint, PhotonView value)
        => extractionpoint.SetField("photonView", value);

    public static int amountOfValuables_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("amountOfValuables");
    public static void amountOfValuables_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("amountOfValuables", value);

    public static float suckUpVariableTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("suckUpVariableTimer");
    public static void suckUpVariableTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("suckUpVariableTimer", value);

    public static float suckUpTimeLeft_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("suckUpTimeLeft");
    public static void suckUpTimeLeft_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("suckUpTimeLeft", value);

    public static float haulUpdateEffectTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("haulUpdateEffectTimer");
    public static void haulUpdateEffectTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("haulUpdateEffectTimer", value);

    public static int haulPrevious_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("haulPrevious");
    public static void haulPrevious_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("haulPrevious", value);

    public static int haulCurrent_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("haulCurrent");
    public static void haulCurrent_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("haulCurrent", value);

    public static bool deductedFromHaul_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("deductedFromHaul");
    public static void deductedFromHaul_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("deductedFromHaul", value);

    public static Color originalHaulColor_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Color>("originalHaulColor");
    public static void originalHaulColor_Set(this ExtractionPoint extractionpoint, Color value)
        => extractionpoint.SetField("originalHaulColor", value);

    public static bool resetHaulText_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("resetHaulText");
    public static void resetHaulText_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("resetHaulText", value);

    public static bool settingState_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("settingState");
    public static void settingState_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("settingState", value);

    public static float spotlight1Delay_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("spotlight1Delay");
    public static void spotlight1Delay_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("spotlight1Delay", value);

    public static float spotlight2Delay_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("spotlight2Delay");
    public static void spotlight2Delay_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("spotlight2Delay", value);

    public static float emojiDelay_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("emojiDelay");
    public static void emojiDelay_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("emojiDelay", value);

    public static float successDelay_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("successDelay");
    public static void successDelay_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("successDelay", value);

    public static bool surplusLightActive_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("surplusLightActive");
    public static void surplusLightActive_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("surplusLightActive", value);

    public static float surplusLightIntensity_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("surplusLightIntensity");
    public static void surplusLightIntensity_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("surplusLightIntensity", value);

    public static float surplusLightRange_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("surplusLightRange");
    public static void surplusLightRange_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("surplusLightRange", value);

    public static float surplusLightTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("surplusLightTimer");
    public static void surplusLightTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("surplusLightTimer", value);

    public static float surplusLightLerp_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("surplusLightLerp");
    public static void surplusLightLerp_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("surplusLightLerp", value);

    public static int haulSurplus_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("haulSurplus");
    public static void haulSurplus_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("haulSurplus", value);

    public static int haulSurplusAnimated_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("haulSurplusAnimated");
    public static void haulSurplusAnimated_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("haulSurplusAnimated", value);

    public static bool haulSurplusAnimatedDone_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("haulSurplusAnimatedDone");
    public static void haulSurplusAnimatedDone_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("haulSurplusAnimatedDone", value);

    public static int surplusLevel_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("surplusLevel");
    public static void surplusLevel_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("surplusLevel", value);

    public static bool surplusIntroText_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("surplusIntroText");
    public static void surplusIntroText_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("surplusIntroText", value);

    public static bool cancelExtraction_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("cancelExtraction");
    public static void cancelExtraction_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("cancelExtraction", value);

    public static Vector3 tubeCancelPosition_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Vector3>("tubeCancelPosition");
    public static void tubeCancelPosition_Set(this ExtractionPoint extractionpoint, Vector3 value)
        => extractionpoint.SetField("tubeCancelPosition", value);

    public static bool cancelTube_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("cancelTube");
    public static void cancelTube_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("cancelTube", value);

    public static Quaternion spotlight1StartRotation_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Quaternion>("spotlight1StartRotation");
    public static void spotlight1StartRotation_Set(this ExtractionPoint extractionpoint, Quaternion value)
        => extractionpoint.SetField("spotlight1StartRotation", value);

    public static Quaternion spotlight2StartRotation_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Quaternion>("spotlight2StartRotation");
    public static void spotlight2StartRotation_Set(this ExtractionPoint extractionpoint, Quaternion value)
        => extractionpoint.SetField("spotlight2StartRotation", value);

    public static Quaternion spotlight1CancelRotation_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Quaternion>("spotlight1CancelRotation");
    public static void spotlight1CancelRotation_Set(this ExtractionPoint extractionpoint, Quaternion value)
        => extractionpoint.SetField("spotlight1CancelRotation", value);

    public static Quaternion spotlight2CancelRotation_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Quaternion>("spotlight2CancelRotation");
    public static void spotlight2CancelRotation_Set(this ExtractionPoint extractionpoint, Quaternion value)
        => extractionpoint.SetField("spotlight2CancelRotation", value);

    public static bool cancelSpotlights_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("cancelSpotlights");
    public static void cancelSpotlights_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("cancelSpotlights", value);

    public static float cancelSpotlightEval_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("cancelSpotlightEval");
    public static void cancelSpotlightEval_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("cancelSpotlightEval", value);

    public static float spotlightIntensity_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("spotlightIntensity");
    public static void spotlightIntensity_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("spotlightIntensity", value);

    public static float spotLightRange_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("spotLightRange");
    public static void spotLightRange_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("spotLightRange", value);

    public static float emojiLightIntensity_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("emojiLightIntensity");
    public static void emojiLightIntensity_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("emojiLightIntensity", value);

    public static Color originalEmojiLightColor_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Color>("originalEmojiLightColor");
    public static void originalEmojiLightColor_Set(this ExtractionPoint extractionpoint, Color value)
        => extractionpoint.SetField("originalEmojiLightColor", value);

    public static float emojiScreenGlitchTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("emojiScreenGlitchTimer");
    public static void emojiScreenGlitchTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("emojiScreenGlitchTimer", value);

    public static string prevEmoji_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<string>("prevEmoji");
    public static void prevEmoji_Set(this ExtractionPoint extractionpoint, string value)
        => extractionpoint.SetField("prevEmoji", value);

    public static string currentEmoji_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<string>("currentEmoji");
    public static void currentEmoji_Set(this ExtractionPoint extractionpoint, string value)
        => extractionpoint.SetField("currentEmoji", value);

    public static float buttonDelay_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("buttonDelay");
    public static void buttonDelay_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("buttonDelay", value);

    public static float buttonPressEval_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("buttonPressEval");
    public static void buttonPressEval_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("buttonPressEval", value);

    public static bool buttonPressed_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("buttonPressed");
    public static void buttonPressed_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("buttonPressed", value);

    public static Vector3 buttonOriginalPosition_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Vector3>("buttonOriginalPosition");
    public static void buttonOriginalPosition_Set(this ExtractionPoint extractionpoint, Vector3 value)
        => extractionpoint.SetField("buttonOriginalPosition", value);

    public static bool tubeHitCeiling_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("tubeHitCeiling");
    public static void tubeHitCeiling_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("tubeHitCeiling", value);

    public static bool haulGoalFetched_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("haulGoalFetched");
    public static void haulGoalFetched_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("haulGoalFetched", value);

    public static float suckInRampEval_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("suckInRampEval");
    public static void suckInRampEval_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("suckInRampEval", value);

    public static Material buttonOriginalMaterial_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Material>("buttonOriginalMaterial");
    public static void buttonOriginalMaterial_Set(this ExtractionPoint extractionpoint, Material value)
        => extractionpoint.SetField("buttonOriginalMaterial", value);

    public static bool isShop_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("isShop");
    public static void isShop_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("isShop", value);

    public static bool taxReturn_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("taxReturn");
    public static void taxReturn_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("taxReturn", value);

    public static bool inStartRoom_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("inStartRoom");
    public static void inStartRoom_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("inStartRoom", value);

    public static float shopButtonAnimationEval_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("shopButtonAnimationEval");
    public static void shopButtonAnimationEval_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("shopButtonAnimationEval", value);

    public static bool shopButtonAnimation_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("shopButtonAnimation");
    public static void shopButtonAnimation_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("shopButtonAnimation", value);

    public static Vector3 shopButtonOriginalPosition_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Vector3>("shopButtonOriginalPosition");
    public static void shopButtonOriginalPosition_Set(this ExtractionPoint extractionpoint, Vector3 value)
        => extractionpoint.SetField("shopButtonOriginalPosition", value);

    public static float initialStateTime_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("initialStateTime");
    public static void initialStateTime_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("initialStateTime", value);

    public static float textBlinkTime_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("textBlinkTime");
    public static void textBlinkTime_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("textBlinkTime", value);

    public static Color textBlinkColor_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Color>("textBlinkColor");
    public static void textBlinkColor_Set(this ExtractionPoint extractionpoint, Color value)
        => extractionpoint.SetField("textBlinkColor", value);

    public static Color textBlinkColorOriginal_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<Color>("textBlinkColorOriginal");
    public static void textBlinkColorOriginal_Set(this ExtractionPoint extractionpoint, Color value)
        => extractionpoint.SetField("textBlinkColorOriginal", value);

    public static int extractionHaul_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("extractionHaul");
    public static void extractionHaul_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("extractionHaul", value);

    public static int runCurrencyBefore_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<int>("runCurrencyBefore");
    public static void runCurrencyBefore_Set(this ExtractionPoint extractionpoint, int value)
        => extractionpoint.SetField("runCurrencyBefore", value);

    public static float soundPingTimer_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<float>("soundPingTimer");
    public static void soundPingTimer_Set(this ExtractionPoint extractionpoint, float value)
        => extractionpoint.SetField("soundPingTimer", value);

    public static ExtractionPoint.State currentState_Get(this ExtractionPoint extractionpoint)
    => extractionpoint.GetField<ExtractionPoint.State>("currentState");
    public static void currentState_Set(this ExtractionPoint extractionpoint, ExtractionPoint.State value)
        => extractionpoint.SetField("currentState", value);

    public static bool isThief_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("isThief");
    public static void isThief_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("isThief", value);

    public static bool isCompletedRightAway_Get(this ExtractionPoint extractionpoint)
        => extractionpoint.GetField<bool>("isCompletedRightAway");
    public static void isCompletedRightAway_Set(this ExtractionPoint extractionpoint, bool value)
        => extractionpoint.SetField("isCompletedRightAway", value);

}
