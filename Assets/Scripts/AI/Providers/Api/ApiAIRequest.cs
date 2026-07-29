using System;

[Serializable]
public class ApiAIRequest
{
    public string systemPrompt;
    public string userMessage;
    public CampusAIProviderContext context;
}