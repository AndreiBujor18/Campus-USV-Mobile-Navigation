using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class CampusAIOrchestrator
{
    readonly CampusKnowledgeBase knowledgeBase;
    readonly CampusAIContextBuilder contextBuilder;
    readonly IAIProvider primaryProvider;
    readonly IAIProvider fallbackProvider;
    readonly CampusAIResultValidator validator;

    readonly CampusLiveInfoService liveInfoService;

    public CampusAIOrchestrator(
        CampusKnowledgeBase knowledgeBase,
        IAIProvider provider)
        : this(knowledgeBase, provider, provider)
    {
    }

    public CampusAIOrchestrator(
        CampusKnowledgeBase knowledgeBase,
        IAIProvider primaryProvider,
        IAIProvider fallbackProvider)
    {
        this.knowledgeBase = knowledgeBase ?? throw new ArgumentNullException(nameof(knowledgeBase));
        this.knowledgeBase.Initialize();

        this.primaryProvider = primaryProvider ?? throw new ArgumentNullException(nameof(primaryProvider));
        this.fallbackProvider = fallbackProvider ?? throw new ArgumentNullException(nameof(fallbackProvider));

        contextBuilder = new CampusAIContextBuilder(this.knowledgeBase);
        validator = new CampusAIResultValidator(this.knowledgeBase);

        liveInfoService = new CampusLiveInfoService(
            new CampusLiveInfoCache(),
            new LibraryScheduleAdapter(),
            new PoolScheduleAdapter(),
            new AuditoriumEventsAdapter()
        );
    }

    public async Task<CampusAIIntentResult> ResolveAsync(string userMessage)
    {
        if (CampusSmallTalkAndDomainGuard.TryResolve(userMessage, out string smallTalkMessage))
        {
            return CampusAIIntentResult.CreateUnknown(smallTalkMessage);
        }

        if (CampusLiveInfoIntentDetector.TryBuildRequest(userMessage, out CampusLiveInfoRequest liveRequest))
        {
            CampusAIIntentResult liveResult = await ResolveLiveInfoAsync(liveRequest);
            if (liveResult != null)
                return liveResult;
        }

        int candidateLimit = NeedsBroaderCandidateSet(userMessage) ? 6 : 3;
        CampusAIProviderContext context = contextBuilder.Build(userMessage, candidateLimit);
        HydrateContextCompatibilityFields(userMessage, context);

        if (TryResolveExactCandidateShortcut(userMessage, context, out CampusAIIntentResult exactShortcutResult))
            return exactShortcutResult;

        CampusAIProviderResult primaryResult = await SafeResolveAsync(primaryProvider, userMessage, context);

        if (validator.TryValidate(primaryResult, context, out CampusAIIntentResult validatedPrimary, out _))
            return validatedPrimary;

        if (!ReferenceEquals(primaryProvider, fallbackProvider))
        {
            CampusAIProviderResult fallbackResult = await SafeResolveAsync(fallbackProvider, userMessage, context);

            if (validator.TryValidate(fallbackResult, context, out CampusAIIntentResult validatedFallback, out _))
            {
                Debug.Log($"[CampusAIOrchestrator] Fallback VALIDATED => provider={fallbackResult.providerName}");
                return validatedFallback;
            }
        }

        return CampusAIIntentResult.CreateUnknown(
            "Nu am putut interpreta cererea în mod sigur. Reformulează sau alege o destinație mai specifică."
        );
    }

    async Task<CampusAIIntentResult> ResolveLiveInfoAsync(CampusLiveInfoRequest request)
    {
        CampusLiveInfoResult liveInfoResult = await liveInfoService.ResolveAsync(request);

        if (liveInfoResult == null)
        {
            return CampusAIIntentResult.CreateUnknown(
                "Nu am putut verifica informația live solicitată."
            );
        }

        if (!liveInfoResult.success)
        {
            return CampusAIIntentResult.CreateUnknown(
                BuildLiveInfoFailureMessage(request, liveInfoResult)
            );
        }

        CampusAIProviderContext liveContext = BuildLiveInfoProviderContext(request, liveInfoResult);

        CampusAIProviderResult providerResult = CampusAIProviderResult.CreateSuccess(
            providerName: "CampusLiveInfoService",
            intentName: CampusAIIntentNames.InformOnly,
            entityId: liveInfoResult.targetEntityId,
            message: liveInfoResult.shortMessage,
            requiresClarification: false,
            clarificationOptions: Array.Empty<string>(),
            confidence: liveInfoResult.fromCache ? 0.97f : 0.93f
        );

        if (validator.TryValidate(providerResult, liveContext, out CampusAIIntentResult validatedResult, out _))
            return validatedResult;

        return CampusAIIntentResult.CreateUnknown(
            string.IsNullOrWhiteSpace(liveInfoResult.shortMessage)
                ? "Nu am putut transforma răspunsul live într-un rezultat valid."
                : liveInfoResult.shortMessage
        );
    }

    CampusAIProviderContext BuildLiveInfoProviderContext(
        CampusLiveInfoRequest request,
        CampusLiveInfoResult liveInfoResult)
    {
        CampusEntity targetEntity = FindEntityById(liveInfoResult.targetEntityId);

        CampusEntity[] candidates = targetEntity != null
            ? new[] { targetEntity }
            : Array.Empty<CampusEntity>();

        return new CampusAIProviderContext
        {
            originalUserMessage = request != null ? request.rawQuery ?? string.Empty : string.Empty,
            rawQuery = request != null ? request.rawQuery ?? string.Empty : string.Empty,
            normalizedQuery = request != null ? request.normalizedQuery ?? string.Empty : string.Empty,

            candidateEntities = candidates,

            systemRules = CampusKnowledgeRules.GlobalSystemRules,
            globalRules = CampusKnowledgeRules.GlobalSystemRules,

            allowedIntentNames = new[]
            {
                CampusAIIntentNames.InformOnly,
                CampusAIIntentNames.NotFound
            },

            allowedActionNames = new[]
            {
                CampusAIActionNames.ShowOnMap,
                CampusAIActionNames.StartNavigation
            },

            maxClarificationOptions = 0
        };
    }

    CampusEntity FindEntityById(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId))
            return null;

        return knowledgeBase
            .GetAllEntities()
            .FirstOrDefault(x => x != null && string.Equals(x.id, entityId, StringComparison.OrdinalIgnoreCase));
    }

    string BuildLiveInfoFailureMessage(CampusLiveInfoRequest request, CampusLiveInfoResult result)
    {
        if (result != null && !string.IsNullOrWhiteSpace(result.error))
        {
            switch (request != null ? request.infoType : CampusLiveInfoType.Unknown)
            {
                case CampusLiveInfoType.LibrarySchedule:
                    return "Momentan nu pot verifica live programul bibliotecii.";

                case CampusLiveInfoType.AuditoriumEvents:
                    return "Momentan nu pot verifica live evenimentele pentru Auditorium Joseph Schmidt.";

                default:
                    return "Momentan nu pot verifica informația live solicitată.";
            }
        }

        return "Momentan nu pot verifica informația live solicitată.";
    }

    async Task<CampusAIProviderResult> SafeResolveAsync(
        IAIProvider provider,
        string userMessage,
        CampusAIProviderContext context)
    {
        try
        {
            if (provider == null)
                return CampusAIProviderResult.CreateFailure("UnknownProvider", "Provider null.");

            CampusAIProviderResult result = await provider.ResolveAsync(userMessage, context);
            return result ?? CampusAIProviderResult.CreateFailure(
                provider.GetType().Name,
                "Provider returned null."
            );
        }
        catch (Exception ex)
        {
            return CampusAIProviderResult.CreateFailure(
                provider != null ? provider.GetType().Name : "UnknownProvider",
                ex.Message
            );
        }
    }

    void HydrateContextCompatibilityFields(string userMessage, CampusAIProviderContext context)
    {
        if (context == null)
            return;

        context.rawQuery = string.IsNullOrWhiteSpace(context.rawQuery)
            ? (userMessage ?? string.Empty)
            : context.rawQuery;

        context.normalizedQuery = string.IsNullOrWhiteSpace(context.normalizedQuery)
            ? CampusEntity.Normalize(userMessage)
            : context.normalizedQuery;

        context.globalRules = (context.globalRules == null || context.globalRules.Length == 0)
            ? (context.systemRules ?? Array.Empty<string>())
            : context.globalRules;

        if (context.allowedIntentNames == null || context.allowedIntentNames.Length == 0)
        {
            context.allowedIntentNames = new[]
            {
                CampusAIIntentNames.ShowOnMap,
                CampusAIIntentNames.StartNavigation,
                CampusAIIntentNames.Clarify,
                CampusAIIntentNames.InformOnly,
                CampusAIIntentNames.NotFound
            };
        }

        if (context.allowedActionNames == null || context.allowedActionNames.Length == 0)
        {
            context.allowedActionNames = new[]
            {
                CampusAIActionNames.ShowOnMap,
                CampusAIActionNames.StartNavigation
            };
        }
    }

    bool NeedsBroaderCandidateSet(string userMessage)
    {
        string q = CampusEntity.Normalize(userMessage ?? string.Empty);

        bool genericAmphitheater =
            q.Contains("amfiteatru") || q.Contains("amf.");

        bool genericHall =
            (q.Contains(" sala") || q.StartsWith("sala") || q.Contains("sală")) &&
            !q.Contains("fitness") &&
            !q.Contains("forta") &&
            !q.Contains("forță") &&
            !q.Contains("sport");

        bool genericAula =
            q == "aula" ||
            q.Contains(" unde este aula") ||
            q.Contains(" arata-mi aula") ||
            q.Contains(" arată-mi aula") ||
            q.Contains(" du-ma la aula") ||
            q.Contains(" du ma la aula");

        return genericAmphitheater || genericHall || genericAula;
    }

    bool TryResolveExactCandidateShortcut(
    string userMessage,
    CampusAIProviderContext context,
    out CampusAIIntentResult result)
    {
        result = null;

        if (context == null || context.candidateEntities == null || context.candidateEntities.Length == 0)
            return false;

        string normalizedQuery = CampusEntity.Normalize(userMessage ?? string.Empty);
        if (string.IsNullOrWhiteSpace(normalizedQuery))
            return false;

        string[] exactQueryVariants = BuildExactMatchQueryVariants(normalizedQuery);
        CampusEntity matched = null;

        for (int i = 0; i < context.candidateEntities.Length; i++)
        {
            CampusEntity entity = context.candidateEntities[i];
            if (entity == null)
                continue;

            bool entityMatches = false;
            for (int j = 0; j < exactQueryVariants.Length; j++)
            {
                if (MatchesEntityExactly(exactQueryVariants[j], entity))
                {
                    entityMatches = true;
                    break;
                }
            }

            if (!entityMatches)
                continue;

            if (matched != null && !string.Equals(matched.id, entity.id, StringComparison.OrdinalIgnoreCase))
                return false; // două match-uri exacte diferite => păstrăm fluxul normal/clarificarea

            matched = entity;
        }

        if (matched == null)
            return false;

        string shortcutIntent = ResolveShortcutIntent(normalizedQuery);

        CampusAIProviderResult shortcutResult = CampusAIProviderResult.CreateSuccess(
            providerName: "LocalExactCandidateShortcut",
            intentName: shortcutIntent,
            entityId: matched.id,
            message: $"Am identificat {matched.displayName}.",
            requiresClarification: false,
            clarificationOptions: Array.Empty<string>(),
            confidence: 0.99f
        );

        return validator.TryValidate(shortcutResult, context, out result, out _);
    }

    string[] BuildExactMatchQueryVariants(string normalizedQuery)
    {
        List<string> variants = new List<string>();
        AddExactVariant(variants, normalizedQuery);

        string destinationPhrase = ExtractDestinationPhrase(normalizedQuery);
        AddExactVariant(variants, destinationPhrase);

        return variants.ToArray();
    }

    string ExtractDestinationPhrase(string normalizedQuery)
    {
        string q = CleanupExactPhrase(normalizedQuery);

        // Formulări de navigare/acțiune. Exemplu: „Du-mă la biblioteca litere” -> „biblioteca litere”.
        q = TrimPrefix(q,
            "du ma la ",
            "du-ma la ",
            "du ma pana la ",
            "du-ma pana la ",
            "du ma catre ",
            "du-ma catre ",
            "vreau sa merg la ",
            "vreau sa ajung la ",
            "mergi la ",
            "navigheaza la ",
            "navigheaza catre ",
            "porneste navigatia catre ",
            "porneste navigarea catre ",
            "porneste navigatia spre ",
            "porneste navigarea spre ",
            "arata mi pe harta ",
            "arata-mi pe harta ",
            "arata pe harta ",
            "arata mi ",
            "arata-mi ",
            "arata ",
            "cauta ",
            "gaseste ",
            "unde este ",
            "unde e ",
            "unde se afla ");

        q = TrimPrefix(q, "la ", "catre ", "spre ");
        return CleanupExactPhrase(q);
    }

    string ResolveShortcutIntent(string normalizedQuery)
    {
        string q = CleanupExactPhrase(normalizedQuery);

        if (ContainsAny(q,
            "du ma la", "du-ma la", "du ma pana la", "du-ma pana la",
            "navigheaza", "porneste navigatia", "porneste navigarea"))
        {
            return CampusAIIntentNames.StartNavigation;
        }

        if (ContainsAny(q, "arata", "harta", "map"))
            return CampusAIIntentNames.ShowOnMap;

        return CampusAIIntentNames.InformOnly;
    }

    void AddExactVariant(List<string> variants, string value)
    {
        string v = CleanupExactPhrase(value);
        if (string.IsNullOrWhiteSpace(v))
            return;

        for (int i = 0; i < variants.Count; i++)
        {
            if (string.Equals(variants[i], v, StringComparison.OrdinalIgnoreCase))
                return;
        }

        variants.Add(v);
    }

    string TrimPrefix(string value, params string[] prefixes)
    {
        if (string.IsNullOrWhiteSpace(value) || prefixes == null)
            return value ?? string.Empty;

        string q = CleanupExactPhrase(value);
        for (int i = 0; i < prefixes.Length; i++)
        {
            string prefix = CleanupExactPhrase(prefixes[i]);
            if (!string.IsNullOrWhiteSpace(prefix) && q.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return q.Substring(prefix.Length).Trim();
        }

        return q;
    }

    bool ContainsAny(string value, params string[] needles)
    {
        if (string.IsNullOrWhiteSpace(value) || needles == null)
            return false;

        for (int i = 0; i < needles.Length; i++)
        {
            string needle = CleanupExactPhrase(needles[i]);
            if (!string.IsNullOrWhiteSpace(needle) && value.Contains(needle))
                return true;
        }

        return false;
    }

    string CleanupExactPhrase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = CampusEntity.Normalize(value);
        s = s.Replace("?", " ").Replace("!", " ").Replace(".", " ").Replace(",", " ").Replace(";", " ").Replace(":", " ");
        s = s.Replace("\"", " ").Replace("„", " ").Replace("”", " ").Replace("'", " ");

        while (s.Contains("  "))
            s = s.Replace("  ", " ");

        return s.Trim();
    }

    bool MatchesEntityExactly(string normalizedQuery, CampusEntity entity)
    {
        if (entity == null || string.IsNullOrWhiteSpace(normalizedQuery))
            return false;

        if (normalizedQuery == CampusEntity.Normalize(entity.displayName))
            return true;

        if (!string.IsNullOrWhiteSpace(entity.destinationLabel) &&
            normalizedQuery == CampusEntity.Normalize(entity.destinationLabel))
        {
            return true;
        }

        if (entity.aliases != null)
        {
            for (int i = 0; i < entity.aliases.Length; i++)
            {
                string alias = entity.aliases[i];
                if (!string.IsNullOrWhiteSpace(alias) &&
                    normalizedQuery == CampusEntity.Normalize(alias))
                {
                    return true;
                }
            }
        }

        return false;
    }
}