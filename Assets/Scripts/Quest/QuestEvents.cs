using System;
using UnityEngine;

public static class QuestEvents
{
    public static Action<QuestSO> OnQuestOfferAccepted;
    public static Action<QuestSO> OnQuestTurnInAccepted;
    public static Action<QuestSO> OnQuestAccepted;
    public static Func<QuestSO, bool> IsQuestComplete;
}
