using System;
using System.Collections.Generic;
using System.Linq;

public class CampusAIResultValidator
{
    readonly CampusKnowledgeBase knowledgeBase;

    public CampusAIResultValidator(CampusKnowledgeBase knowledgeBase)
    {
        this.knowledgeBase = knowledgeBase ?? throw new ArgumentNullException(nameof(knowledgeBase));
        this.knowledgeBase.Initialize();
    }

    public bool TryValidate(
        CampusAIProviderResult providerResult,
        CampusAIProviderContext context,
        out CampusAIIntentResult finalResult,
        out string validationError)
    {
        finalResult = null;
        validationError = null;

        if (providerResult == null)
        {
            validationError = "Provider result is null.";
            return false;
        }

        if (!providerResult.success)
        {
            validationError = string.IsNullOrWhiteSpace(providerResult.error)
                ? "Provider returned failure."
                : providerResult.error;
            return false;
        }

        string intentName = NormalizeIntent(providerResult.intentName);

        if (string.IsNullOrWhiteSpace(intentName))
        {
            validationError = "Intent name is empty.";
            return false;
        }

        if (!IsAllowedIntent(intentName))
        {
            validationError = $"Intent '{intentName}' is not allowed.";
            return false;
        }

        if (intentName == CampusAIIntentNames.Clarify || providerResult.requiresClarification)
            return TryBuildClarificationResult(providerResult, context, out finalResult, out validationError);

        if (intentName == CampusAIIntentNames.NotFound)
        {
            string notFoundMessage = !string.IsNullOrWhiteSpace(providerResult.message)
                ? providerResult.message
                : "Nu am găsit o destinație relevantă în baza locală.";

            finalResult = CampusAIIntentResult.CreateUnknown(notFoundMessage);
            return true;
        }

        return TryBuildEntityResult(intentName, providerResult, context, out finalResult, out validationError);
    }

    bool TryBuildClarificationResult(
        CampusAIProviderResult providerResult,
        CampusAIProviderContext context,
        out CampusAIIntentResult finalResult,
        out string validationError)
    {
        finalResult = null;
        validationError = null;

        string[] validOptions = NormalizeClarificationOptions(providerResult.clarificationOptions, context);

        if (validOptions.Length == 0)
        {
            validationError = "Clarification requested, but no valid clarification options were returned.";
            return false;
        }

        string message = !string.IsNullOrWhiteSpace(providerResult.message)
            ? providerResult.message
            : "Te rog să alegi una dintre opțiunile posibile.";

        finalResult = CampusAIIntentResult.CreateClarification(message, validOptions);
        finalResult.confidence = providerResult.confidence;
        finalResult.targetEntityId = string.Empty;

        return true;
    }

    bool TryBuildEntityResult(
        string intentName,
        CampusAIProviderResult providerResult,
        CampusAIProviderContext context,
        out CampusAIIntentResult finalResult,
        out string validationError)
    {
        finalResult = null;
        validationError = null;

        if (string.IsNullOrWhiteSpace(providerResult.entityId))
        {
            validationError = "Entity id is empty.";
            return false;
        }

        CampusEntity entity = knowledgeBase.FindById(providerResult.entityId);
        if (entity == null)
        {
            validationError = $"Unknown entity id '{providerResult.entityId}'.";
            return false;
        }

        if (!IsEntityAllowedByContext(entity, context))
        {
            validationError = $"Entity '{providerResult.entityId}' is not allowed by the current context.";
            return false;
        }

        string message = !string.IsNullOrWhiteSpace(providerResult.message)
            ? providerResult.message
            : BuildDefaultMessage(intentName, entity);

        CampusIntentType mappedIntent = MapIntentNameToIntentType(intentName);
        CampusAIActionType[] allowedActions = BuildAllowedActions(intentName, entity);

        finalResult = new CampusAIIntentResult
        {
            intent = mappedIntent,
            targetEntityId = entity.id,
            message = message,
            confidence = providerResult.confidence,
            requiresClarification = false,
            clarificationOptions = Array.Empty<string>(),
            allowedActions = allowedActions
        };

        return true;
    }

    string[] NormalizeClarificationOptions(string[] rawOptions, CampusAIProviderContext context)
    {
        if (rawOptions == null || rawOptions.Length == 0)
            return Array.Empty<string>();

        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < rawOptions.Length; i++)
        {
            string option = rawOptions[i];
            if (string.IsNullOrWhiteSpace(option))
                continue;

            CampusEntity entity = FindEntityByDisplayName(option, context);
            if (entity == null)
                continue;

            if (seen.Add(entity.displayName))
                result.Add(entity.displayName);
        }

        return result.ToArray();
    }

    CampusEntity FindEntityByDisplayName(string displayName, CampusAIProviderContext context)
    {
        string wanted = CampusEntity.Normalize(displayName);

        if (context != null && context.candidateEntities != null)
        {
            for (int i = 0; i < context.candidateEntities.Length; i++)
            {
                CampusEntity entity = context.candidateEntities[i];
                if (entity == null)
                    continue;

                if (!string.IsNullOrWhiteSpace(entity.displayName) &&
                    CampusEntity.Normalize(entity.displayName) == wanted)
                    return entity;

                if (!string.IsNullOrWhiteSpace(entity.destinationLabel) &&
                    CampusEntity.Normalize(entity.destinationLabel) == wanted)
                    return entity;

                if (entity.aliases != null)
                {
                    for (int j = 0; j < entity.aliases.Length; j++)
                    {
                        string alias = entity.aliases[j];
                        if (!string.IsNullOrWhiteSpace(alias) &&
                            CampusEntity.Normalize(alias) == wanted)
                            return entity;
                    }
                }
            }
        }

        var all = knowledgeBase.GetAllEntities();
        for (int i = 0; i < all.Count; i++)
        {
            CampusEntity entity = all[i];
            if (entity == null)
                continue;

            if (!string.IsNullOrWhiteSpace(entity.displayName) &&
                CampusEntity.Normalize(entity.displayName) == wanted)
                return entity;

            if (!string.IsNullOrWhiteSpace(entity.destinationLabel) &&
                CampusEntity.Normalize(entity.destinationLabel) == wanted)
                return entity;

            if (entity.aliases != null)
            {
                for (int j = 0; j < entity.aliases.Length; j++)
                {
                    string alias = entity.aliases[j];
                    if (!string.IsNullOrWhiteSpace(alias) &&
                        CampusEntity.Normalize(alias) == wanted)
                        return entity;
                }
            }
        }

        return null;
    }

    bool IsEntityAllowedByContext(CampusEntity entity, CampusAIProviderContext context)
    {
        if (entity == null)
            return false;

        if (context == null)
            return true;

        // Dacă nu există candidați locali, nu acceptăm o entitate propusă de provider.
        // Asta previne cazurile în care un mesaj fără sens este mapat artificial la
        // o locație validă, de exemplu o admitere sau o facultate.
        if (context.candidateEntities == null || context.candidateEntities.Length == 0)
            return false;

        for (int i = 0; i < context.candidateEntities.Length; i++)
        {
            CampusEntity candidate = context.candidateEntities[i];
            if (candidate == null)
                continue;

            if (string.Equals(candidate.id, entity.id, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    string NormalizeIntent(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : value.Trim().ToLowerInvariant();
    }

    bool IsAllowedIntent(string intentName)
    {
        return intentName == CampusAIIntentNames.ShowOnMap ||
               intentName == CampusAIIntentNames.StartNavigation ||
               intentName == CampusAIIntentNames.Clarify ||
               intentName == CampusAIIntentNames.InformOnly ||
               intentName == CampusAIIntentNames.NotFound;
    }

    CampusIntentType MapIntentNameToIntentType(string intentName)
    {
        switch (intentName)
        {
            case CampusAIIntentNames.ShowOnMap:
                return CampusIntentType.ShowOnMap;

            case CampusAIIntentNames.StartNavigation:
                return CampusIntentType.StartNavigation;

            case CampusAIIntentNames.InformOnly:
                return CampusIntentType.AskAboutPlace;

            default:
                return CampusIntentType.FindLocation;
        }
    }

    CampusAIActionType[] BuildAllowedActions(string intentName, CampusEntity entity)
    {
        var actions = new List<CampusAIActionType>();

        if (intentName == CampusAIIntentNames.ShowOnMap)
        {
            if (entity.canShowOnMap)
                actions.Add(CampusAIActionType.ShowOnMap);

            if (entity.canStartNavigation)
                actions.Add(CampusAIActionType.StartNavigation);

            return actions.ToArray();
        }

        if (intentName == CampusAIIntentNames.StartNavigation)
        {
            if (entity.canStartNavigation)
                actions.Add(CampusAIActionType.StartNavigation);

            if (entity.canShowOnMap)
                actions.Add(CampusAIActionType.ShowOnMap);

            return actions.ToArray();
        }

        if (intentName == CampusAIIntentNames.InformOnly)
        {
            if (entity.canShowOnMap)
                actions.Add(CampusAIActionType.ShowOnMap);

            if (entity.canStartNavigation)
                actions.Add(CampusAIActionType.StartNavigation);

            return actions.ToArray();
        }

        return Array.Empty<CampusAIActionType>();
    }

    string BuildDefaultMessage(string intentName, CampusEntity entity)
    {
        if (entity == null)
            return "Nu am putut construi un răspuns valid.";

        switch (intentName)
        {
            case CampusAIIntentNames.ShowOnMap:
                return $"Am identificat {entity.displayName}. Pot să îl arăt pe hartă.";

            case CampusAIIntentNames.StartNavigation:
                return $"Am identificat {entity.displayName}. Pot porni navigația folosind fluxul existent al aplicației.";

            case CampusAIIntentNames.InformOnly:
                return $"{entity.displayName} a fost identificat.";

            default:
                return $"Am identificat {entity.displayName}.";
        }
    }
}