using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ApiAIProvider : IAIProvider
{
    readonly ApiAISettings settings;

    public ApiAIProvider(ApiAISettings settings)
    {
        this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<CampusAIProviderResult> ResolveAsync(string userMessage, CampusAIProviderContext context)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "Mesajul utilizatorului este gol."
            );
        }

        if (context == null)
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "Contextul AI lipsește."
            );
        }

        string endpoint = NormalizeEndpoint(settings.apiBaseUrl);
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "apiBaseUrl nu este configurat."
            );
        }

        if (string.IsNullOrWhiteSpace(settings.modelName))
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "modelName nu este configurat."
            );
        }

        string systemPrompt = CampusAIPromptBuilder.BuildSystemPrompt(context);
        string userPrompt = CampusAIPromptBuilder.BuildUserPrompt(userMessage, context);

        var requestPayload = new ApiChatCompletionsRequest
        {
            model = settings.modelName,
            temperature = settings.temperature,
            max_completion_tokens = settings.maxTokens,
            messages = new[]
    {
        new ApiChatMessage
        {
            role = "system",
            content = systemPrompt
        },
        new ApiChatMessage
        {
            role = "user",
            content = userPrompt
        }
    }
        };

        string jsonBody = JsonUtility.ToJson(requestPayload);
        string rawResponse = string.Empty;

        using (var request = new UnityWebRequest(endpoint, UnityWebRequest.kHttpVerbPOST))
        {
            byte[] bodyBytes = Encoding.UTF8.GetBytes(jsonBody);

            request.uploadHandler = new UploadHandlerRaw(bodyBytes);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = Mathf.Max(5, settings.timeoutSeconds);

            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Accept", "application/json");

            if (!string.IsNullOrWhiteSpace(settings.apiKey))
                request.SetRequestHeader("Authorization", $"Bearer {settings.apiKey}");

            var operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            rawResponse = request.downloadHandler != null
                ? request.downloadHandler.text
                : string.Empty;

            if (request.result != UnityWebRequest.Result.Success)
            {
                return CampusAIProviderResult.CreateFailure(
                    "ApiAIProvider",
                    $"HTTP/Network error: {request.error}",
                    rawResponse
                );
            }
        }

        if (string.IsNullOrWhiteSpace(rawResponse))
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "Răspunsul API este gol."
            );
        }

        ApiChatCompletionsResponse parsedEnvelope;
        try
        {
            parsedEnvelope = JsonUtility.FromJson<ApiChatCompletionsResponse>(rawResponse);
        }
        catch (Exception ex)
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                $"Nu am putut parsa răspunsul envelope: {ex.Message}",
                rawResponse
            );
        }

        if (parsedEnvelope == null)
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "Envelope-ul API este null.",
                rawResponse
            );
        }

        if (parsedEnvelope.error != null && !string.IsNullOrWhiteSpace(parsedEnvelope.error.message))
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                $"API error: {parsedEnvelope.error.message}",
                rawResponse
            );
        }

        if (parsedEnvelope.choices == null || parsedEnvelope.choices.Length == 0 ||
            parsedEnvelope.choices[0] == null || parsedEnvelope.choices[0].message == null)
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "Răspunsul API nu conține choices valide.",
                rawResponse
            );
        }

        string content = parsedEnvelope.choices[0].message.content ?? string.Empty;
        string jsonPayload = ExtractJsonPayload(content);

        if (string.IsNullOrWhiteSpace(jsonPayload))
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "Nu am găsit un obiect JSON valid în conținutul modelului.",
                rawResponse
            );
        }

        ApiAIResponse parsedModelResponse;
        try
        {
            parsedModelResponse = JsonUtility.FromJson<ApiAIResponse>(jsonPayload);
        }
        catch (Exception ex)
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                $"Nu am putut parsa JSON-ul modelului: {ex.Message}",
                rawResponse
            );
        }

        if (parsedModelResponse == null)
        {
            return CampusAIProviderResult.CreateFailure(
                "ApiAIProvider",
                "JSON-ul modelului a fost parsată ca null.",
                rawResponse
            );
        }

        //Debug.Log($"[ApiAIProvider] Parsed model JSON => intent={parsedModelResponse.intent}, entity={parsedModelResponse.entity_id}, clarify={parsedModelResponse.requires_clarification}");

        return CampusAIProviderResult.CreateSuccess(
            providerName: "ApiAIProvider",
            intentName: parsedModelResponse.intent,
            entityId: parsedModelResponse.entity_id,
            message: parsedModelResponse.message,
            requiresClarification: parsedModelResponse.requires_clarification,
            clarificationOptions: parsedModelResponse.clarification_options,
            confidence: parsedModelResponse.confidence,
            rawResponse: rawResponse
        );
    }

    string NormalizeEndpoint(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return string.Empty;

        string trimmed = url.Trim();

        if (trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
            return trimmed;

        return trimmed.TrimEnd('/') + "/chat/completions";
    }

    string ExtractJsonPayload(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return string.Empty;

        string cleaned = content.Trim();

        // Scoate blocurile ```json ... ```
        if (cleaned.StartsWith("```"))
        {
            int firstNewLine = cleaned.IndexOf('\n');
            if (firstNewLine >= 0)
                cleaned = cleaned.Substring(firstNewLine + 1);

            if (cleaned.EndsWith("```"))
                cleaned = cleaned.Substring(0, cleaned.Length - 3).Trim();
        }

        int firstBrace = cleaned.IndexOf('{');
        int lastBrace = cleaned.LastIndexOf('}');

        if (firstBrace < 0 || lastBrace < firstBrace)
            return string.Empty;

        return cleaned.Substring(firstBrace, lastBrace - firstBrace + 1).Trim();
    }
}