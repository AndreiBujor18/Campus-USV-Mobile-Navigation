using System;

[Serializable]
public class CampusAIProviderContext
{
    // Compatibilitate cu implementarea veche
    public string originalUserMessage;
    public CampusEntity[] candidateEntities;
    public string[] systemRules;
    public CampusIntentType[] allowedIntents;

    // Câmpuri noi pentru integrarea providerului real
    public string rawQuery;
    public string normalizedQuery;

    public string[] globalRules;
    public string[] allowedIntentNames;
    public string[] allowedActionNames;

    public int maxClarificationOptions = 5;
}