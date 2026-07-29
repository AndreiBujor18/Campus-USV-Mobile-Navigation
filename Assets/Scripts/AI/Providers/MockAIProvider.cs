using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class MockAIProvider : IAIProvider
{
    public Task<CampusAIProviderResult> ResolveAsync(string userMessage, CampusAIProviderContext context)
    {
        //UnityEngine.Debug.Log($"[MockAIProvider] ResolveAsync => query='{userMessage}'");

        if (string.IsNullOrWhiteSpace(userMessage))
        {
            return Task.FromResult(CampusAIProviderResult.CreateFailure(
                "MockAIProvider",
                "Mesajul utilizatorului este gol."
            ));
        }

        if (context == null)
        {
            return Task.FromResult(CampusAIProviderResult.CreateFailure(
                "MockAIProvider",
                "Contextul AI lipsește."
            ));
        }

        string query = CampusEntity.Normalize(userMessage);
        string simplified = SimplifyQuery(query)
            .Trim()
            .TrimEnd('?', '!', '.', ',', ';', ':');

        // Clarificări hard-coded utile
        if (simplified == "sala" || simplified == "sală")
        {
            return Task.FromResult(CampusAIProviderResult.CreateSuccess(
                providerName: "MockAIProvider",
                intentName: CampusAIIntentNames.Clarify,
                entityId: "",
                message: "Te referi la care sală?",
                requiresClarification: true,
                clarificationOptions: new[]
                {
                    "Sala de Sport",
                    "Sală de Fitness",
                    "Sală de Forță"
                },
                confidence: 0.85f
            ));
        }

        if (simplified == "amfiteatru" || simplified == "amfiteatrul" || simplified == "amf")
        {
            return Task.FromResult(CampusAIProviderResult.CreateSuccess(
                providerName: "MockAIProvider",
                intentName: CampusAIIntentNames.Clarify,
                entityId: "",
                message: "Te referi la ce amfiteatru?",
                requiresClarification: true,
                clarificationOptions: new[]
                {
                    "Amf. Dragomir Hurmuzescu",
                    "Amf. Remus Răduleț",
                    "Amf. Nicolae Boțan",
                    "Amf. Dimitrie Leonida"
                },
                confidence: 0.84f
            ));
        }

        CampusEntity[] candidates = context.candidateEntities ?? Array.Empty<CampusEntity>();

        if (candidates.Length == 0)
        {
            return Task.FromResult(CampusAIProviderResult.CreateSuccess(
                providerName: "MockAIProvider",
                intentName: CampusAIIntentNames.NotFound,
                entityId: "",
                message: "Nu am găsit nicio locație relevantă în baza locală.",
                requiresClarification: false,
                clarificationOptions: Array.Empty<string>(),
                confidence: 0.40f
            ));
        }

        if (ShouldClarify(simplified, candidates))
        {
            return Task.FromResult(CampusAIProviderResult.CreateSuccess(
                providerName: "MockAIProvider",
                intentName: CampusAIIntentNames.Clarify,
                entityId: "",
                message: "Te rog să alegi una dintre destinațiile posibile.",
                requiresClarification: true,
                clarificationOptions: candidates
                    .Take(3)
                    .Where(x => x != null && !string.IsNullOrWhiteSpace(x.displayName))
                    .Select(x => x.displayName)
                    .ToArray(),
                confidence: 0.75f
            ));
        }

        CampusEntity best = candidates[0];

        bool wantsNavigation = ContainsAny(query,
            "du-ma", "du ma", "ghideaza", "ghidează",
            "navigheaza", "navighează",
            "porneste navigatia", "pornește navigația",
            "cum ajung", "vreau sa merg", "vreau sa ajung", "merg la"
        );

        bool wantsMap = ContainsAny(query,
            "arata", "arată", "pe harta", "pe harta", "vezi pe harta", "vezi pe harta"
        );

        bool wantsAbout = ContainsAny(query,
            "ce este", "ce e", "ce reprezinta", "ce reprezintă"
        );

        bool asksWhere = ContainsAny(query,
            "unde este", "unde e"
        );

        if (wantsNavigation)
            return Task.FromResult(BuildNavigationResult(best));

        if (wantsMap)
            return Task.FromResult(BuildShowOnMapResult(best));

        if (wantsAbout)
            return Task.FromResult(BuildInformResult(best, informativeOnly: true));

        if (asksWhere)
            return Task.FromResult(BuildInformResult(best, informativeOnly: false));

        return Task.FromResult(BuildInformResult(best, informativeOnly: false));
    }

    bool ShouldClarify(string simplified, CampusEntity[] candidates)
    {
        if (candidates == null || candidates.Length <= 1)
            return false;

        if (simplified.Contains("aula magna")) return false;
        if (simplified.Contains("biblioteca")) return false;
        if (simplified.Contains("observator")) return false;
        if (simplified.Contains("joseph schmidt")) return false;
        if (simplified.Contains("auditorium joseph schmidt")) return false;
        if (simplified.Contains("corpul ")) return false;
        if (simplified.Contains("corp ")) return false;
        if (simplified.Contains("camin c1")) return false;
        if (simplified.Contains("cămin c1")) return false;
        if (simplified.Contains("camin c2")) return false;
        if (simplified.Contains("cămin c2")) return false;
        if (simplified.Contains("camin c4")) return false;
        if (simplified.Contains("cămin c4")) return false;
        if (simplified.Contains("camin c5")) return false;
        if (simplified.Contains("cămin c5")) return false;

        if (simplified == "aula" ||
            simplified == "sală" ||
            simplified == "sala" ||
            simplified == "complex")
            return true;

        return false;
    }

    string SimplifyQuery(string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return string.Empty;

        string s = q;

        string[] prefixes =
        {
            "du-ma la ",
            "du ma la ",
            "ghideaza-ma la ",
            "ghideaza ma la ",
            "ghideaza ",
            "ghidează ",
            "navigheaza la ",
            "navighează la ",
            "navigheaza spre ",
            "navighează spre ",
            "porneste navigatia spre ",
            "pornește navigația spre ",
            "porneste navigatia la ",
            "pornește navigația la ",
            "arata-mi ",
            "arată-mi ",
            "arata ",
            "arată ",
            "unde este ",
            "unde e ",
            "cum ajung la ",
            "vreau sa merg la ",
            "vreau sa ajung la ",
            "merg la "
        };

        bool changed;
        do
        {
            changed = false;
            foreach (var prefix in prefixes)
            {
                string p = CampusEntity.Normalize(prefix);
                if (s.StartsWith(p))
                {
                    s = s.Substring(p.Length).Trim();
                    changed = true;
                }
            }
        } while (changed);

        return s.Trim();
    }

    CampusAIProviderResult BuildNavigationResult(CampusEntity entity)
    {
        return CampusAIProviderResult.CreateSuccess(
            providerName: "MockAIProvider",
            intentName: CampusAIIntentNames.StartNavigation,
            entityId: entity.id,
            message: $"Am identificat {entity.displayName}. Pot porni navigația folosind fluxul existent al aplicației.",
            requiresClarification: false,
            clarificationOptions: Array.Empty<string>(),
            confidence: 0.92f
        );
    }

    CampusAIProviderResult BuildShowOnMapResult(CampusEntity entity)
    {
        return CampusAIProviderResult.CreateSuccess(
            providerName: "MockAIProvider",
            intentName: CampusAIIntentNames.ShowOnMap,
            entityId: entity.id,
            message: $"Am identificat {entity.displayName}. Pot să îl arăt pe hartă.",
            requiresClarification: false,
            clarificationOptions: Array.Empty<string>(),
            confidence: 0.90f
        );
    }

    CampusAIProviderResult BuildInformResult(CampusEntity entity, bool informativeOnly)
    {
        string description = string.IsNullOrWhiteSpace(entity.shortDescription)
            ? $"{entity.displayName} este o locație din campusul USV."
            : entity.shortDescription;

        string message = informativeOnly
            ? $"{description}"
            : $"{entity.displayName} a fost identificat.";

        return CampusAIProviderResult.CreateSuccess(
            providerName: "MockAIProvider",
            intentName: CampusAIIntentNames.InformOnly,
            entityId: entity.id,
            message: message,
            requiresClarification: false,
            clarificationOptions: Array.Empty<string>(),
            confidence: 0.86f
        );
    }

    bool ContainsAny(string raw, params string[] needles)
    {
        if (string.IsNullOrWhiteSpace(raw) || needles == null || needles.Length == 0)
            return false;

        foreach (var needle in needles)
        {
            string n = CampusEntity.Normalize(needle);
            if (!string.IsNullOrWhiteSpace(n) && raw.Contains(n))
                return true;
        }

        return false;
    }
}