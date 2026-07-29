using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public class CampusConversationMemoryService
{
    static readonly CampusConversationMemoryService instance = new CampusConversationMemoryService();
    public static CampusConversationMemoryService Instance => instance;

    readonly CampusConversationState state = new CampusConversationState();

    CampusConversationMemoryService()
    {
        state.Reset();
    }

    public CampusConversationState GetSnapshot()
    {
        return state.Clone();
    }

    public void Reset()
    {
        state.Reset();
    }

    public void ResetActiveContext()
    {
        state.ResetActiveContext();
    }

    public void SetActiveContext(string entityId, string displayName, string source = "")
    {
        SetActiveContextInternal(entityId, displayName, source);
    }

    public void PromoteLastResolvedEntityToActiveContext(string source = "")
    {
        if (!state.HasResolvedEntity())
            return;

        string entityId = !string.IsNullOrWhiteSpace(state.lastEntityId)
            ? state.lastEntityId
            : state.lastEntityDisplayName;

        string displayName = !string.IsNullOrWhiteSpace(state.lastEntityDisplayName)
            ? state.lastEntityDisplayName
            : state.lastEntityId;

        SetActiveContextInternal(entityId, displayName, source);
    }

    public void MarkActiveContextSource(string source)
    {
        if (!state.HasActiveContext())
            return;

        state.activeContextSource = source ?? string.Empty;
    }

    public void UpdateFromResult(string userQuery, object result)
    {
        state.lastUserQuery = userQuery ?? string.Empty;

        if (result == null)
            return;

        string assistantMessage = ReadString(result, "message", "responseMessage", "assistantMessage");
        if (!string.IsNullOrWhiteSpace(assistantMessage))
            state.lastAssistantMessage = assistantMessage;

        string intentName = ReadString(result, "intentName", "intent", "resolvedIntentName");
        if (!string.IsNullOrWhiteSpace(intentName))
            state.lastIntentName = intentName;

        string entityId = ReadString(result, "entityId", "resolvedEntityId", "targetEntityId");
        string entityDisplayName = ReadString(result, "entityDisplayName", "resolvedEntityDisplayName", "targetEntityDisplayName");

        if (!string.IsNullOrWhiteSpace(entityId))
            state.lastEntityId = entityId;

        if (!string.IsNullOrWhiteSpace(entityDisplayName))
            state.lastEntityDisplayName = entityDisplayName;

        if (string.IsNullOrWhiteSpace(state.lastEntityDisplayName) && !string.IsNullOrWhiteSpace(state.lastEntityId))
            state.lastEntityDisplayName = state.lastEntityId;

        bool requiresClarification = ReadBool(result, "requiresClarification", "awaitingClarification");
        state.awaitingClarification = requiresClarification;

        string[] clarificationOptions = ReadStringArray(result, "clarificationOptions", "options");
        state.lastClarificationOptions = clarificationOptions ?? Array.Empty<string>();

        string[] actionNames = ReadActionNames(result);

        if (actionNames.Length > 0)
        {
            state.lastCanShowOnMap = ContainsAction(actionNames, "ShowOnMap", "show_on_map");
            state.lastCanStartNavigation = ContainsAction(actionNames, "StartNavigation", "start_navigation");
        }
        else
        {
            bool canShowOnMap = ReadBool(result, "canShowOnMap");
            bool canStartNavigation = ReadBool(result, "canStartNavigation");

            if (canShowOnMap || canStartNavigation)
            {
                state.lastCanShowOnMap = canShowOnMap;
                state.lastCanStartNavigation = canStartNavigation;
            }
        }

        if (requiresClarification)
        {
            state.ResetActiveContext();
            return;
        }

        bool hasCurrentEntity =
            !string.IsNullOrWhiteSpace(entityId) ||
            !string.IsNullOrWhiteSpace(entityDisplayName);

        if (!hasCurrentEntity)
            return;

        string currentEntityId = !string.IsNullOrWhiteSpace(entityId)
            ? entityId
            : entityDisplayName;

        string currentDisplayName = !string.IsNullOrWhiteSpace(entityDisplayName)
            ? entityDisplayName
            : entityId;

        SetActiveContextInternal(
            currentEntityId,
            currentDisplayName,
            ResolveActiveContextSource(intentName)
        );
    }

    void SetActiveContextInternal(string entityId, string displayName, string source)
    {
        if (string.IsNullOrWhiteSpace(entityId) && string.IsNullOrWhiteSpace(displayName))
            return;

        state.hasActiveContext = true;
        state.activeContextEntityId = entityId ?? string.Empty;
        state.activeContextDisplayName = displayName ?? string.Empty;
        state.activeContextSource = source ?? string.Empty;
    }

    string ResolveActiveContextSource(string intentName)
    {
        string normalized = Normalize(intentName);
        return string.IsNullOrWhiteSpace(normalized) ? "ai_result" : normalized;
    }

    string[] ReadActionNames(object result)
    {
        object raw = ReadMemberValue(result, "allowedActionNames", "allowedActions", "actionNames");
        if (raw == null)
            return Array.Empty<string>();

        if (raw is string single)
            return new[] { single };

        if (raw is IEnumerable enumerable)
        {
            var list = new List<string>();

            foreach (object item in enumerable)
            {
                if (item == null)
                    continue;

                string text = item.ToString();
                if (!string.IsNullOrWhiteSpace(text))
                    list.Add(text.Trim());
            }

            return list.ToArray();
        }

        return Array.Empty<string>();
    }

    bool ContainsAction(string[] values, params string[] candidates)
    {
        if (values == null || values.Length == 0 || candidates == null || candidates.Length == 0)
            return false;

        for (int i = 0; i < values.Length; i++)
        {
            string value = Normalize(values[i]);

            for (int j = 0; j < candidates.Length; j++)
            {
                if (value == Normalize(candidates[j]))
                    return true;
            }
        }

        return false;
    }

    string ReadString(object target, params string[] memberNames)
    {
        object value = ReadMemberValue(target, memberNames);
        return value != null ? value.ToString() : string.Empty;
    }

    bool ReadBool(object target, params string[] memberNames)
    {
        object value = ReadMemberValue(target, memberNames);
        if (value == null)
            return false;

        if (value is bool b)
            return b;

        bool.TryParse(value.ToString(), out bool parsed);
        return parsed;
    }

    string[] ReadStringArray(object target, params string[] memberNames)
    {
        object value = ReadMemberValue(target, memberNames);
        if (value == null)
            return Array.Empty<string>();

        if (value is string s)
            return new[] { s };

        if (value is IEnumerable enumerable)
        {
            var list = new List<string>();

            foreach (object item in enumerable)
            {
                if (item == null)
                    continue;

                string text = item.ToString();
                if (!string.IsNullOrWhiteSpace(text))
                    list.Add(text.Trim());
            }

            return list.ToArray();
        }

        return Array.Empty<string>();
    }

    object ReadMemberValue(object target, params string[] memberNames)
    {
        if (target == null || memberNames == null || memberNames.Length == 0)
            return null;

        Type type = target.GetType();

        for (int i = 0; i < memberNames.Length; i++)
        {
            string name = memberNames[i];
            if (string.IsNullOrWhiteSpace(name))
                continue;

            PropertyInfo property = type.GetProperty(
                name,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            );

            if (property != null)
                return property.GetValue(target);

            FieldInfo field = type.GetField(
                name,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            );

            if (field != null)
                return field.GetValue(target);
        }

        return null;
    }

    string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = value.Trim().ToLowerInvariant();
        s = s.Replace("ă", "a").Replace("â", "a").Replace("î", "i");
        s = s.Replace("ș", "s").Replace("ş", "s");
        s = s.Replace("ț", "t").Replace("ţ", "t");
        return s;
    }

    public void ResetConversationContextOnly()
    {
        state.lastIntentName = string.Empty;

        state.lastEntityId = string.Empty;
        state.lastEntityDisplayName = string.Empty;

        state.lastCanShowOnMap = false;
        state.lastCanStartNavigation = false;

        state.awaitingClarification = false;
        state.lastClarificationOptions = Array.Empty<string>();

        state.ResetActiveContext();
    }
}