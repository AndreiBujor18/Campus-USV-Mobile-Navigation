using System;
using UnityEngine;

public enum CampusAIProviderMode
{
    MockOnly,
    ApiOnly,
    ApiPreferredWithFallback,
    OllamaOnly,
    OllamaPreferredWithFallback
}

[Serializable]
public class ApiAISettings
{
    public CampusAIProviderMode providerMode = CampusAIProviderMode.ApiPreferredWithFallback;

    [TextArea(2, 4)]
    public string apiBaseUrl = "";

    public string apiKey = "";
    public string modelName = "";

    [Range(5, 120)]
    public int timeoutSeconds = 20;

    [Range(0f, 1f)]
    public float temperature = 0.2f;

    [Range(64, 2048)]
    public int maxTokens = 300;
}