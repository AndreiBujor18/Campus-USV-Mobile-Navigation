using System;

[Serializable]
public class CampusAIProviderResult
{
    public string providerName;

    public string intentName;
    public string entityId;
    public string message;

    public bool requiresClarification;
    public string[] clarificationOptions;

    public float confidence;

    public bool success;
    public string error;
    public string rawResponse;

    public static CampusAIProviderResult CreateFailure(
        string providerName,
        string error,
        string rawResponse = "")
    {
        return new CampusAIProviderResult
        {
            providerName = providerName,
            success = false,
            error = error ?? "Provider failure.",
            rawResponse = rawResponse ?? string.Empty,
            intentName = string.Empty,
            entityId = string.Empty,
            message = string.Empty,
            requiresClarification = false,
            clarificationOptions = Array.Empty<string>(),
            confidence = 0f
        };
    }

    public static CampusAIProviderResult CreateSuccess(
        string providerName,
        string intentName,
        string entityId,
        string message,
        bool requiresClarification,
        string[] clarificationOptions,
        float confidence,
        string rawResponse = "")
    {
        return new CampusAIProviderResult
        {
            providerName = providerName ?? string.Empty,
            success = true,
            error = string.Empty,
            rawResponse = rawResponse ?? string.Empty,
            intentName = intentName ?? string.Empty,
            entityId = entityId ?? string.Empty,
            message = message ?? string.Empty,
            requiresClarification = requiresClarification,
            clarificationOptions = clarificationOptions ?? Array.Empty<string>(),
            confidence = confidence
        };
    }
}