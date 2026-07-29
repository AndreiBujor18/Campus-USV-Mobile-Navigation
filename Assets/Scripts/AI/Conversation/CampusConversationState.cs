using System;

[Serializable]
public class CampusConversationState
{
    public string lastUserQuery;
    public string lastAssistantMessage;

    public string lastIntentName;

    public string lastEntityId;
    public string lastEntityDisplayName;

    public bool lastCanShowOnMap;
    public bool lastCanStartNavigation;

    public bool awaitingClarification;
    public string[] lastClarificationOptions;

    public bool hasActiveContext;
    public string activeContextEntityId;
    public string activeContextDisplayName;
    public string activeContextSource;

    public void Reset()
    {
        lastUserQuery = string.Empty;
        lastAssistantMessage = string.Empty;

        lastIntentName = string.Empty;

        lastEntityId = string.Empty;
        lastEntityDisplayName = string.Empty;

        lastCanShowOnMap = false;
        lastCanStartNavigation = false;

        awaitingClarification = false;
        lastClarificationOptions = Array.Empty<string>();

        ResetActiveContext();
    }

    public void ResetActiveContext()
    {
        hasActiveContext = false;
        activeContextEntityId = string.Empty;
        activeContextDisplayName = string.Empty;
        activeContextSource = string.Empty;
    }

    public bool HasResolvedEntity()
    {
        return !string.IsNullOrWhiteSpace(lastEntityId) ||
               !string.IsNullOrWhiteSpace(lastEntityDisplayName);
    }

    public bool HasActiveContext()
    {
        return hasActiveContext &&
               (!string.IsNullOrWhiteSpace(activeContextEntityId) ||
                !string.IsNullOrWhiteSpace(activeContextDisplayName));
    }

    public CampusConversationState Clone()
    {
        return new CampusConversationState
        {
            lastUserQuery = lastUserQuery,
            lastAssistantMessage = lastAssistantMessage,

            lastIntentName = lastIntentName,

            lastEntityId = lastEntityId,
            lastEntityDisplayName = lastEntityDisplayName,

            lastCanShowOnMap = lastCanShowOnMap,
            lastCanStartNavigation = lastCanStartNavigation,

            awaitingClarification = awaitingClarification,
            lastClarificationOptions = lastClarificationOptions != null
                ? (string[])lastClarificationOptions.Clone()
                : Array.Empty<string>(),

            hasActiveContext = hasActiveContext,
            activeContextEntityId = activeContextEntityId,
            activeContextDisplayName = activeContextDisplayName,
            activeContextSource = activeContextSource
        };
    }
}