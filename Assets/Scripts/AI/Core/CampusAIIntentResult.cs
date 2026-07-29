using System;
using UnityEngine;

[Serializable]
public class CampusAIIntentResult
{
    [Header("Intent")]
    public CampusIntentType intent = CampusIntentType.Unknown;

    [Header("Target")]
    public string targetEntityId;

    [Header("Message")]
    [TextArea(2, 5)]
    public string message;

    [Header("Confidence")]
    [Range(0f, 1f)]
    public float confidence = 0f;

    [Header("Clarification")]
    public bool requiresClarification = false;
    public string[] clarificationOptions = Array.Empty<string>();

    [Header("Actions")]
    public CampusAIActionType[] allowedActions = Array.Empty<CampusAIActionType>();

    public bool HasTarget => !string.IsNullOrWhiteSpace(targetEntityId);

    public bool IsConfident(float minConfidence = 0.6f)
    {
        return confidence >= minConfidence;
    }

    public bool HasAction(CampusAIActionType action)
    {
        if (allowedActions == null || allowedActions.Length == 0)
            return false;

        for (int i = 0; i < allowedActions.Length; i++)
        {
            if (allowedActions[i] == action)
                return true;
        }

        return false;
    }

    public static CampusAIIntentResult CreateUnknown(string userFriendlyMessage = "Nu am reușit să înțeleg cererea.")
    {
        return new CampusAIIntentResult
        {
            intent = CampusIntentType.Unknown,
            targetEntityId = string.Empty,
            message = userFriendlyMessage,
            confidence = 0f,
            requiresClarification = false,
            clarificationOptions = Array.Empty<string>(),
            allowedActions = Array.Empty<CampusAIActionType>()
        };
    }

    public static CampusAIIntentResult CreateClarification(string message, params string[] options)
    {
        return new CampusAIIntentResult
        {
            intent = CampusIntentType.ClarifyDestination,
            targetEntityId = string.Empty,
            message = string.IsNullOrWhiteSpace(message)
                ? "Am nevoie de o clarificare."
                : message,
            confidence = 0.35f,
            requiresClarification = true,
            clarificationOptions = options ?? Array.Empty<string>(),
            allowedActions = new[] { CampusAIActionType.AskClarification }
        };
    }

    public override string ToString()
    {
        return $"CampusAIIntentResult(intent={intent}, target='{targetEntityId}', confidence={confidence:F2}, clarification={requiresClarification})";
    }
}