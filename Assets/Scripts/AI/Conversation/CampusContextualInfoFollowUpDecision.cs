using System;

[Serializable]
public class CampusContextualInfoFollowUpDecision
{
    public bool success;

    public CampusContextualInfoFollowUpType followUpType;

    public string entityId;
    public string entityDisplayName;

    public string rewrittenQuery;
    public string reason;

    public static CampusContextualInfoFollowUpDecision None(string reason = "")
    {
        return new CampusContextualInfoFollowUpDecision
        {
            success = false,
            followUpType = CampusContextualInfoFollowUpType.None,
            entityId = string.Empty,
            entityDisplayName = string.Empty,
            rewrittenQuery = string.Empty,
            reason = reason ?? string.Empty
        };
    }

    public static CampusContextualInfoFollowUpDecision Create(
        CampusContextualInfoFollowUpType followUpType,
        string entityId,
        string entityDisplayName,
        string rewrittenQuery,
        string reason = "")
    {
        return new CampusContextualInfoFollowUpDecision
        {
            success = true,
            followUpType = followUpType,
            entityId = entityId ?? string.Empty,
            entityDisplayName = entityDisplayName ?? string.Empty,
            rewrittenQuery = rewrittenQuery ?? string.Empty,
            reason = reason ?? string.Empty
        };
    }
}