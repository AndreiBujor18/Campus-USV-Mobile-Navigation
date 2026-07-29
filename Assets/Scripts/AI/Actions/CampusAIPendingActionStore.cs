using System;

[Serializable]
public class CampusAIPendingAction
{
    public string targetEntityId;
    public string destinationLabel;
    public CampusAIActionType actionType = CampusAIActionType.None;
    public string debugMessage;
}

public static class CampusAIPendingActionStore
{
    public static CampusAIPendingAction Pending { get; private set; }

    public static bool HasPending =>
        Pending != null &&
        !string.IsNullOrWhiteSpace(Pending.destinationLabel) &&
        Pending.actionType != CampusAIActionType.None;

    public static void Set(string targetEntityId, string destinationLabel, CampusAIActionType actionType, string debugMessage = "")
    {
        Pending = new CampusAIPendingAction
        {
            targetEntityId = targetEntityId?.Trim(),
            destinationLabel = destinationLabel?.Trim(),
            actionType = actionType,
            debugMessage = debugMessage ?? string.Empty
        };
    }

    public static void Clear()
    {
        Pending = null;
    }
}