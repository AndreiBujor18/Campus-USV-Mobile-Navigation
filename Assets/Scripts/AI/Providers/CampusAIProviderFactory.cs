using UnityEngine;

public static class CampusAIProviderFactory
{
    public static CampusAIProviderSet Create(ApiAISettings settings)
    {
        //Debug.Log(
    //$"[CampusAIProviderFactory] mode={settings.providerMode}, baseUrl='{settings.apiBaseUrl}', model='{settings.modelName}', hasKey={!string.IsNullOrWhiteSpace(settings.apiKey)}"
//);

        settings ??= new ApiAISettings();

        var mock = new MockAIProvider();

        switch (settings.providerMode)
        {
            case CampusAIProviderMode.MockOnly:
                return new CampusAIProviderSet
                {
                    PrimaryProvider = mock,
                    FallbackProvider = mock,
                    Description = "MockOnly"
                };

            case CampusAIProviderMode.ApiOnly:
                if (IsApiConfigured(settings))
                {
                    var api = new ApiAIProvider(settings);
                    return new CampusAIProviderSet
                    {
                        PrimaryProvider = api,
                        FallbackProvider = api,
                        Description = "ApiOnly"
                    };
                }

                Debug.LogWarning("[CampusAIProviderFactory] ApiOnly este selectat, dar API-ul nu este configurat. Revin la MockOnly.");
                return new CampusAIProviderSet
                {
                    PrimaryProvider = mock,
                    FallbackProvider = mock,
                    Description = "MockOnly (fallback from ApiOnly)"
                };

            case CampusAIProviderMode.ApiPreferredWithFallback:
                if (IsApiConfigured(settings))
                {
                    var api = new ApiAIProvider(settings);
                    return new CampusAIProviderSet
                    {
                        PrimaryProvider = api,
                        FallbackProvider = mock,
                        Description = "ApiPreferredWithFallback"
                    };
                }

                Debug.LogWarning("[CampusAIProviderFactory] ApiPreferredWithFallback este selectat, dar API-ul nu este configurat. Revin la MockOnly.");
                return new CampusAIProviderSet
                {
                    PrimaryProvider = mock,
                    FallbackProvider = mock,
                    Description = "MockOnly (fallback from ApiPreferredWithFallback)"
                };

            case CampusAIProviderMode.OllamaOnly:
            case CampusAIProviderMode.OllamaPreferredWithFallback:
                Debug.LogWarning("[CampusAIProviderFactory] Modurile Ollama nu sunt implementate încă. Revin la MockOnly.");
                return new CampusAIProviderSet
                {
                    PrimaryProvider = mock,
                    FallbackProvider = mock,
                    Description = "MockOnly (fallback from Ollama mode)"
                };

            default:
                return new CampusAIProviderSet
                {
                    PrimaryProvider = mock,
                    FallbackProvider = mock,
                    Description = "MockOnly (default)"
                };
        }
    }

    static bool IsApiConfigured(ApiAISettings settings)
    {
        if (settings == null)
            return false;

        return !string.IsNullOrWhiteSpace(settings.apiBaseUrl) &&
               !string.IsNullOrWhiteSpace(settings.modelName);
    }
}