using System;

[Serializable]
public class CampusFollowUpDecision
{
    public bool success;

    public CampusFollowUpActionType actionType;

    public string entityId;
    public string entityDisplayName;

    public string reason;

    public static CampusFollowUpDecision None(string reason = "")
    {
        return new CampusFollowUpDecision
        {
            success = false,
            actionType = CampusFollowUpActionType.None,
            entityId = string.Empty,
            entityDisplayName = string.Empty,
            reason = reason ?? string.Empty
        };
    }

    public static CampusFollowUpDecision Create(
        CampusFollowUpActionType actionType,
        string entityId,
        string entityDisplayName,
        string reason = "")
    {
        return new CampusFollowUpDecision
        {
            success = true,
            actionType = actionType,
            entityId = entityId ?? string.Empty,
            entityDisplayName = entityDisplayName ?? string.Empty,
            reason = reason ?? string.Empty
        };
    }
}