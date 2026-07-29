using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CampusAIContextBuilder
{
    readonly CampusKnowledgeBase knowledgeBase;

    public CampusAIContextBuilder(CampusKnowledgeBase knowledgeBase)
    {
        this.knowledgeBase = knowledgeBase ?? throw new ArgumentNullException(nameof(knowledgeBase));
        this.knowledgeBase.Initialize();
    }

    public CampusAIProviderContext Build(string rawQuery, int maxCandidates)
    {
        string original = rawQuery ?? string.Empty;
        string normalized = CampusEntity.Normalize(original);
        string simplified = SimplifyIntentText(normalized);

        var allEntities = knowledgeBase.GetAllEntities();
        var scored = new List<ScoredEntity>();

        foreach (var entity in allEntities)
        {
            if (entity == null)
                continue;

            int score = ScoreEntity(entity, normalized, simplified);
            if (score <= 0)
                continue;

            scored.Add(new ScoredEntity
            {
                Entity = entity,
                Score = score,
                HasExactAliasOrLabel = HasExactAliasOrLabel(entity, simplified),
                HasStrongPhraseMatch = HasStrongPhraseMatch(entity, simplified)
            });
        }

        scored = scored
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.HasExactAliasOrLabel)
            .ThenByDescending(x => x.HasStrongPhraseMatch)
            .ThenByDescending(x => SpecificityPriority(x.Entity))
            .ThenBy(x => x.Entity.displayName)
            .ToList();

        scored = RemoveGenericParentsWhenSpecificMatchExists(scored, simplified);
        scored = DeduplicateSemanticMatches(scored);

        var finalCandidates = scored
            .Take(Mathf.Max(1, maxCandidates))
            .Select(x => x.Entity)
            .ToArray();

        //Debug.Log($"[AI DEBUG][ContextBuilder] raw = {original}");
        //Debug.Log($"[AI DEBUG][ContextBuilder] normalized = {normalized}");
        //Debug.Log($"[AI DEBUG][ContextBuilder] simplified = {simplified}");
        //Debug.Log($"[AI DEBUG][ContextBuilder] final candidates = {string.Join(" | ", finalCandidates.Select(FormatEntity))}");

        return new CampusAIProviderContext
        {
            originalUserMessage = original,
            rawQuery = original,
            normalizedQuery = normalized,
            candidateEntities = finalCandidates,

            systemRules = CampusKnowledgeRules.GlobalSystemRules,
            globalRules = CampusKnowledgeRules.GlobalSystemRules,

            allowedIntents = new[]
            {
                CampusIntentType.FindLocation,
                CampusIntentType.ShowOnMap,
                CampusIntentType.StartNavigation,
                CampusIntentType.AskAboutPlace
            },

            allowedIntentNames = new[]
            {
                CampusAIIntentNames.ShowOnMap,
                CampusAIIntentNames.StartNavigation,
                CampusAIIntentNames.Clarify,
                CampusAIIntentNames.InformOnly,
                CampusAIIntentNames.NotFound
            },

            allowedActionNames = new[]
            {
                CampusAIActionNames.ShowOnMap,
                CampusAIActionNames.StartNavigation
            },

            maxClarificationOptions = 5
        };
    }

    int ScoreEntity(CampusEntity entity, string normalizedQuery, string simplifiedQuery)
    {
        int score = 0;

        bool exactDisplay = EqualsNormalized(entity.displayName, simplifiedQuery);
        bool exactDestination = EqualsNormalized(entity.destinationLabel, simplifiedQuery);

        if (exactDisplay) score += 280;
        if (exactDestination) score += 270;

        foreach (string alias in Safe(entity.aliases))
        {
            string a = CampusEntity.Normalize(alias);
            if (string.IsNullOrWhiteSpace(a))
                continue;

            if (a.Length <= 2)
            {
                if (a == simplifiedQuery)
                    score += 260;

                continue;
            }

            if (a == simplifiedQuery)
                score += 300;
            else if (ContainsPhrase(simplifiedQuery, a))
                score += 180 + Mathf.Min(a.Length, 20);
        }

        if (ContainsPhrase(simplifiedQuery, CampusEntity.Normalize(entity.displayName)))
            score += 160;

        if (ContainsPhrase(simplifiedQuery, CampusEntity.Normalize(entity.destinationLabel)))
            score += 150;

        score += TokenOverlapScore(entity, simplifiedQuery);
        score += BuildingMentionBonus(entity, simplifiedQuery);
        score += CanonicalPOIBonus(entity, simplifiedQuery);
        score += SpecificityBonus(entity);

        return score;
    }

    int TokenOverlapScore(CampusEntity entity, string simplifiedQuery)
    {
        var queryTokens = Tokenize(simplifiedQuery);
        if (queryTokens.Count == 0)
            return 0;

        var entityTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        AddTokens(entityTokens, entity.displayName);
        AddTokens(entityTokens, entity.destinationLabel);

        foreach (string alias in Safe(entity.aliases))
            AddTokens(entityTokens, alias);

        int score = 0;
        foreach (string token in queryTokens)
        {
            if (token.Length < 2)
                continue;

            if (entityTokens.Contains(token))
                score += 12;
        }

        return score;
    }

    int BuildingMentionBonus(CampusEntity entity, string simplifiedQuery)
    {
        if (string.IsNullOrWhiteSpace(entity.buildingId))
            return 0;

        string b = CampusEntity.Normalize(entity.buildingId);
        if (string.IsNullOrWhiteSpace(b))
            return 0;

        int score = 0;

        if (ContainsPhrase(simplifiedQuery, "corp " + b) || ContainsPhrase(simplifiedQuery, "corpul " + b))
            score += 40;

        if (ContainsPhrase(simplifiedQuery, "din corpul " + b) || ContainsPhrase(simplifiedQuery, "din corp " + b))
            score += 35;

        return score;
    }

    int CanonicalPOIBonus(CampusEntity entity, string simplifiedQuery)
    {
        string id = entity.id ?? string.Empty;

        if (ContainsPhrase(simplifiedQuery, "biblioteca") || ContainsPhrase(simplifiedQuery, "biblioteca") || ContainsPhrase(simplifiedQuery, "library"))
        {
            if (id == "biblioteca")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "aula magna"))
        {
            if (id == "aula_magna")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "auditorium") ||
            ContainsPhrase(simplifiedQuery, "joseph schmidt") ||
            ContainsPhrase(simplifiedQuery, "schmidt"))
        {
            if (id == "auditorium_joseph_schmidt")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "observator"))
        {
            if (id == "observator")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "sala de sport") || ContainsPhrase(simplifiedQuery, "sala sport"))
        {
            if (id == "sala_de_sport")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "sala de fitness") || ContainsPhrase(simplifiedQuery, "sala fitness"))
        {
            if (id == "sala_fitness")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "sala de forta") || ContainsPhrase(simplifiedQuery, "sala forta"))
        {
            if (id == "sala_forta")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "complex de natatie") ||
            ContainsPhrase(simplifiedQuery, "complex de natație") ||
            ContainsPhrase(simplifiedQuery, "bazin") ||
            ContainsPhrase(simplifiedQuery, "piscina") ||
            ContainsPhrase(simplifiedQuery, "piscină"))
        {
            if (id == "complex_natatie")
                return 220;
        }

        if (ContainsPhrase(simplifiedQuery, "amfiteatru"))
        {
            string name = CampusEntity.Normalize(entity.displayName);

            if (name.Contains("dragomir hurmuzescu") ||
                name.Contains("remus radulet") ||
                name.Contains("nicolae botan") ||
                name.Contains("dimitrie leonida"))
            {
                return 210;
            }
        }

        bool genericSalaQuery =
    (simplifiedQuery == "sala" ||
     simplifiedQuery == "sală" ||
     ContainsPhrase(simplifiedQuery, "la sala") ||
     ContainsPhrase(simplifiedQuery, "la sală")) &&
    !ContainsPhrase(simplifiedQuery, "fitness") &&
    !ContainsPhrase(simplifiedQuery, "forta") &&
    !ContainsPhrase(simplifiedQuery, "forță") &&
    !ContainsPhrase(simplifiedQuery, "sport");

        if (genericSalaQuery)
        {
            string name = CampusEntity.Normalize(entity.displayName);

            if (name.Contains("sala de sport") ||
                name.Contains("sala de fitness") ||
                name.Contains("sala de forta"))
            {
                return 210;
            }
        }

        return 0;
    }

    int SpecificityBonus(CampusEntity entity)
    {
        if (entity == null)
            return 0;

        switch (entity.entityType)
        {
            case CampusEntityType.PointOfInterest:
                return 30;

            case CampusEntityType.SpecialLocation:
                return 24;

            case CampusEntityType.Dorm:
                return 16;

            case CampusEntityType.Building:
                return 6;

            default:
                return 0;
        }
    }

    int SpecificityPriority(CampusEntity entity)
    {
        if (entity == null)
            return 0;

        switch (entity.entityType)
        {
            case CampusEntityType.PointOfInterest:
                return 4;

            case CampusEntityType.SpecialLocation:
                return 3;

            case CampusEntityType.Dorm:
                return 2;

            case CampusEntityType.Building:
                return 1;

            default:
                return 0;
        }
    }

    List<ScoredEntity> RemoveGenericParentsWhenSpecificMatchExists(List<ScoredEntity> input, string simplifiedQuery)
    {
        if (input == null || input.Count == 0)
            return input;

        bool explicitlyAsksForBuilding =
            ContainsPhrase(simplifiedQuery, "corp ") ||
            ContainsPhrase(simplifiedQuery, "corpul ");

        if (explicitlyAsksForBuilding)
            return input;

        var specificMatches = input
            .Where(x => x.Entity != null &&
                        x.Entity.entityType != CampusEntityType.Building &&
                        (x.HasExactAliasOrLabel || x.HasStrongPhraseMatch))
            .ToList();

        if (specificMatches.Count == 0)
            return input;

        var blockedBuildings = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var match in specificMatches)
        {
            if (!string.IsNullOrWhiteSpace(match.Entity.buildingId))
                blockedBuildings.Add(CampusEntity.Normalize(match.Entity.buildingId));
        }

        return input
            .Where(x =>
            {
                if (x.Entity == null)
                    return false;

                if (x.Entity.entityType != CampusEntityType.Building)
                    return true;

                string b = CampusEntity.Normalize(x.Entity.buildingId);
                return !blockedBuildings.Contains(b);
            })
            .ToList();
    }

    List<ScoredEntity> DeduplicateSemanticMatches(List<ScoredEntity> input)
    {
        if (input == null || input.Count == 0)
            return input;

        var bestByKey = new Dictionary<string, ScoredEntity>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in input)
        {
            if (item.Entity == null)
                continue;

            string key = BuildSemanticKey(item.Entity);

            if (!bestByKey.TryGetValue(key, out var existing) || item.Score > existing.Score)
                bestByKey[key] = item;
        }

        return bestByKey.Values
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.HasExactAliasOrLabel)
            .ThenByDescending(x => x.HasStrongPhraseMatch)
            .ThenByDescending(x => SpecificityPriority(x.Entity))
            .ThenBy(x => x.Entity.displayName)
            .ToList();
    }

    string BuildSemanticKey(CampusEntity entity)
    {
        string destination = CampusEntity.Normalize(entity.destinationLabel);
        if (!string.IsNullOrWhiteSpace(destination))
            return destination;

        string display = CampusEntity.Normalize(entity.displayName);
        if (!string.IsNullOrWhiteSpace(display))
            return display;

        return entity.id ?? Guid.NewGuid().ToString();
    }

    bool HasExactAliasOrLabel(CampusEntity entity, string simplifiedQuery)
    {
        if (entity == null)
            return false;

        if (EqualsNormalized(entity.displayName, simplifiedQuery))
            return true;

        if (EqualsNormalized(entity.destinationLabel, simplifiedQuery))
            return true;

        foreach (string alias in Safe(entity.aliases))
        {
            string a = CampusEntity.Normalize(alias);
            if (string.IsNullOrWhiteSpace(a))
                continue;

            if (a == simplifiedQuery)
                return true;
        }

        return false;
    }

    bool HasStrongPhraseMatch(CampusEntity entity, string simplifiedQuery)
    {
        if (entity == null)
            return false;

        if (ContainsPhrase(simplifiedQuery, CampusEntity.Normalize(entity.displayName)))
            return true;

        if (ContainsPhrase(simplifiedQuery, CampusEntity.Normalize(entity.destinationLabel)))
            return true;

        foreach (string alias in Safe(entity.aliases))
        {
            string a = CampusEntity.Normalize(alias);
            if (string.IsNullOrWhiteSpace(a) || a.Length < 3)
                continue;

            if (ContainsPhrase(simplifiedQuery, a))
                return true;
        }

        return false;
    }

    string SimplifyIntentText(string normalized)
    {
        string s = normalized ?? string.Empty;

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
        }
        while (changed);

        return s.Trim().TrimEnd('?', '!', '.', ',', ';', ':');
    }

    bool EqualsNormalized(string value, string normalizedQuery)
    {
        string v = CampusEntity.Normalize(value);
        return !string.IsNullOrWhiteSpace(v) && v == normalizedQuery;
    }

    bool ContainsPhrase(string haystack, string needle)
    {
        if (string.IsNullOrWhiteSpace(haystack) || string.IsNullOrWhiteSpace(needle))
            return false;

        return haystack.Contains(needle);
    }

    void AddTokens(HashSet<string> set, string value)
    {
        foreach (string token in Tokenize(value))
            set.Add(token);
    }

    HashSet<string> Tokenize(string value)
    {
        string normalized = CampusEntity.Normalize(value);
        if (string.IsNullOrWhiteSpace(normalized))
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        char[] chars = normalized.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (!char.IsLetterOrDigit(chars[i]))
                chars[i] = ' ';
        }

        string cleaned = new string(chars);
        string[] parts = cleaned.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < parts.Length; i++)
        {
            string token = parts[i].Trim();
            if (token.Length >= 2)
                result.Add(token);
        }

        return result;
    }

    IEnumerable<string> Safe(string[] values)
    {
        return values ?? Array.Empty<string>();
    }

    string FormatEntity(CampusEntity entity)
    {
        if (entity == null)
            return "(null)";

        return $"{entity.id} -> {entity.displayName}";
    }

    class ScoredEntity
    {
        public CampusEntity Entity;
        public int Score;
        public bool HasExactAliasOrLabel;
        public bool HasStrongPhraseMatch;
    }
}