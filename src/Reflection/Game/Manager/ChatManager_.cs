using REPX.Extensions;
using System.Collections;
using UnityEngine;

namespace REPX.Reflection.Game.Manager;

public static class ChatManager_
{
    public static void Awake(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(Awake));

    public static void SetChatColor(this ChatManager chatmanager, Color color)
        => chatmanager.InvokeMethod(nameof(SetChatColor), color);

    public static void CharRemoveEffect(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(CharRemoveEffect));

    public static void ChatReset(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(ChatReset));

    public static void PossessChatLovePotion(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(PossessChatLovePotion));

    public static void PossessChatCustomLogic(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(PossessChatCustomLogic));

    public static void EnqueuePossessBatch(this ChatManager chatmanager, ChatManager.PossessMessageBatch batch)
        => chatmanager.InvokeMethod(nameof(EnqueuePossessBatch), batch);

    public static void StartPossessBatch(this ChatManager chatmanager, ChatManager.PossessMessageBatch batch)
        => chatmanager.InvokeMethod(nameof(StartPossessBatch), batch);

    public static void InterruptCurrentPossessBatch(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(InterruptCurrentPossessBatch));

    public static void StartPossessMessage(this ChatManager chatmanager, ChatManager.PossessMessage message)
        => chatmanager.InvokeMethod(nameof(StartPossessMessage), message);

    public static void PossessionReset(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(PossessionReset));

    public static void TypeEffect(this ChatManager chatmanager, Color _color)
        => chatmanager.InvokeMethod(nameof(TypeEffect), _color);

    public static void StateInactive(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(StateInactive));

    public static void StateActive(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(StateActive));

    public static void StatePossessed(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(StatePossessed));

    public static void SelfDestruct(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(SelfDestruct));

    public static void BetrayalSelfDestruct(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(BetrayalSelfDestruct));

    public static IEnumerator BetrayalSelfDestructCoroutine(this ChatManager chatmanager, float delay)
        => chatmanager.GetCoroutine(nameof(BetrayalSelfDestructCoroutine), delay);

    public static IEnumerator SelfDestructCoroutine(this ChatManager chatmanager, float delay)
        => chatmanager.GetCoroutine(nameof(SelfDestructCoroutine), delay);

    public static void StateSend(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(StateSend));

    public static void StateSet(this ChatManager chatmanager, ChatManager.ChatState state)
        => chatmanager.InvokeMethod(nameof(StateSet), state);

    public static void ImportantFetches(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(ImportantFetches));

    public static void NewLevelResets(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(NewLevelResets));

    public static void PossessionActive(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(PossessionActive));

    public static void Update(this ChatManager chatmanager)
        => chatmanager.InvokeMethod(nameof(Update));

    public static void MessageSend(this ChatManager chatmanager, bool _possessed)
        => chatmanager.InvokeMethod(nameof(MessageSend), _possessed);

    public static bool chatActive_Get(this ChatManager chatmanager)
        => chatmanager.GetField<bool>("chatActive");
    public static void chatActive_Set(this ChatManager chatmanager, bool value)
        => chatmanager.SetField("chatActive", value);

    public static bool localPlayerAvatarFetched_Get(this ChatManager chatmanager)
        => chatmanager.GetField<bool>("localPlayerAvatarFetched");
    public static void localPlayerAvatarFetched_Set(this ChatManager chatmanager, bool value)
        => chatmanager.SetField("localPlayerAvatarFetched", value);

    public static bool textMeshFetched_Get(this ChatManager chatmanager)
        => chatmanager.GetField<bool>("textMeshFetched");
    public static void textMeshFetched_Set(this ChatManager chatmanager, bool value)
        => chatmanager.SetField("textMeshFetched", value);

    public static PlayerAvatar playerAvatar_Get(this ChatManager chatmanager)
        => chatmanager.GetField<PlayerAvatar>("playerAvatar");
    public static void playerAvatar_Set(this ChatManager chatmanager, PlayerAvatar value)
        => chatmanager.SetField("playerAvatar", value);

    public static string prevChatMessage_Get(this ChatManager chatmanager)
        => chatmanager.GetField<string>("prevChatMessage");
    public static void prevChatMessage_Set(this ChatManager chatmanager, string value)
        => chatmanager.SetField("prevChatMessage", value);

    public static string chatMessage_Get(this ChatManager chatmanager)
        => chatmanager.GetField<string>("chatMessage");
    public static void chatMessage_Set(this ChatManager chatmanager, string value)
        => chatmanager.SetField("chatMessage", value);

    public static float spamTimer_Get(this ChatManager chatmanager)
        => chatmanager.GetField<float>("spamTimer");
    public static void spamTimer_Set(this ChatManager chatmanager, float value)
        => chatmanager.SetField("spamTimer", value);

    public static List<string> chatHistory_Get(this ChatManager chatmanager)
        => chatmanager.GetField<List<string>>("chatHistory");
    public static void chatHistory_Set(this ChatManager chatmanager, List<string> value)
        => chatmanager.SetField("chatHistory", value);

    public static int chatHistoryIndex_Get(this ChatManager chatmanager)
        => chatmanager.GetField<int>("chatHistoryIndex");
    public static void chatHistoryIndex_Set(this ChatManager chatmanager, int value)
        => chatmanager.SetField("chatHistoryIndex", value);

    public static float possessLetterDelay_Get(this ChatManager chatmanager)
        => chatmanager.GetField<float>("possessLetterDelay");
    public static void possessLetterDelay_Set(this ChatManager chatmanager, float value)
        => chatmanager.SetField("possessLetterDelay", value);

    public static bool wasPossessed_Get(this ChatManager chatmanager)
        => chatmanager.GetField<bool>("wasPossessed");
    public static void wasPossessed_Set(this ChatManager chatmanager, bool value)
        => chatmanager.SetField("wasPossessed", value);

    public static int wasPossessedPrio_Get(this ChatManager chatmanager)
        => chatmanager.GetField<int>("wasPossessedPrio");
    public static void wasPossessedPrio_Set(this ChatManager chatmanager, int value)
        => chatmanager.SetField("wasPossessedPrio", value);

    public static bool betrayalActive_Get(this ChatManager chatmanager)
        => chatmanager.GetField<bool>("betrayalActive");
    public static void betrayalActive_Set(this ChatManager chatmanager, bool value)
        => chatmanager.SetField("betrayalActive", value);

    public static float activePossessionTimer_Get(this ChatManager chatmanager)
        => chatmanager.GetField<float>("activePossessionTimer");
    public static void activePossessionTimer_Set(this ChatManager chatmanager, float value)
        => chatmanager.SetField("activePossessionTimer", value);

    public static int currentMessageIndex_Get(this ChatManager chatmanager)
        => chatmanager.GetField<int>("currentMessageIndex");
    public static void currentMessageIndex_Set(this ChatManager chatmanager, int value)
        => chatmanager.SetField("currentMessageIndex", value);

    public static bool isScheduling_Get(this ChatManager chatmanager)
        => chatmanager.GetField<bool>("isScheduling");
    public static void isScheduling_Set(this ChatManager chatmanager, bool value)
        => chatmanager.SetField("isScheduling", value);

    public static float isSpeakingTimer_Get(this ChatManager chatmanager)
        => chatmanager.GetField<float>("isSpeakingTimer");
    public static void isSpeakingTimer_Set(this ChatManager chatmanager, float value)
        => chatmanager.SetField("isSpeakingTimer", value);

}
