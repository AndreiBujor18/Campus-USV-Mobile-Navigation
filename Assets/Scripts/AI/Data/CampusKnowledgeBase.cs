using System;
using System.Collections.Generic;
using System.Linq;

public class CampusKnowledgeBase
{
    readonly List<CampusEntity> allEntities = new();
    readonly Dictionary<string, CampusEntity> byId = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, CampusEntity> byDestinationLabel = new(StringComparer.OrdinalIgnoreCase);

    bool initialized;

    public bool IsInitialized => initialized;

    public void Initialize(bool forceRebuild = false)
    {
        if (initialized && !forceRebuild)
            return;

        initialized = false;
        allEntities.Clear();
        byId.Clear();
        byDestinationLabel.Clear();

        BuildFromSearchDatabase();

        var manual = CampusKnowledgeRules.BuildManualEntities();
        if (manual != null)
        {
            foreach (var entity in manual)
                AddOrUpdate(entity);
        }

        initialized = true;
    }

    public IReadOnlyList<CampusEntity> GetAllEntities()
    {
        EnsureInitialized();
        return allEntities;
    }

    public CampusEntity FindById(string id)
    {
        EnsureInitialized();
        if (string.IsNullOrWhiteSpace(id))
            return null;

        byId.TryGetValue(id.Trim(), out var result);
        return result;
    }

    public CampusEntity GetEntityByDestinationLabel(string destinationLabel)
    {
        EnsureInitialized();
        if (string.IsNullOrWhiteSpace(destinationLabel))
            return null;

        byDestinationLabel.TryGetValue(destinationLabel.Trim(), out var result);
        return result;
    }

    public bool ContainsEntityId(string entityId)
    {
        EnsureInitialized();
        return !string.IsNullOrWhiteSpace(entityId) && byId.ContainsKey(entityId.Trim());
    }

    public CampusEntity[] FindCandidates(string userText, int maxResults = 5)
    {
        EnsureInitialized();

        string normalizedRaw = CampusEntity.Normalize(userText);
        if (string.IsNullOrWhiteSpace(normalizedRaw))
            return Array.Empty<CampusEntity>();

        string simplified = SimplifyNaturalQuery(normalizedRaw);

        CampusEntity directAdministrativeEntity = TryResolveAdministrativeIntent(simplified);
        if (directAdministrativeEntity != null)
            return new[] { directAdministrativeEntity };

        var queryVariants = new List<string>();
        AddIfValid(queryVariants, simplified);
        AddIfValid(queryVariants, normalizedRaw);

        foreach (var q in BuildTokenQueries(simplified))
            AddIfValid(queryVariants, q);

        var scored = new List<(CampusEntity entity, int score)>();

        foreach (var entity in allEntities)
        {
            int bestScore = 0;

            foreach (var query in queryVariants)
            {
                int score = ScoreEntity(entity, query);
                if (score > bestScore)
                    bestScore = score;
            }

            if (bestScore > 0)
                scored.Add((entity, bestScore));
        }

        return scored
            .OrderByDescending(x => x.score)
            .ThenBy(x => x.entity.displayName)
            .Take(Math.Max(1, maxResults))
            .Select(x => x.entity)
            .ToArray();
    }

    CampusEntity TryResolveAdministrativeIntent(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return null;

        string intent = ResolveAdministrativeIntent(query);
        if (string.IsNullOrWhiteSpace(intent))
            return null;

        string facultyKey = ResolveFacultyKey(query);
        if (string.IsNullOrWhiteSpace(facultyKey))
            return null;

        string entityId = $"{intent}_{facultyKey}";
        return FindById(entityId);
    }

    string ResolveAdministrativeIntent(string query)
    {
        if (ContainsAny(query,
            "admitere",
            "admiterea",
            "inscriere",
            "înscriere",
            "inscrieri",
            "înscrieri",
            "dosar",
            "dosare",
            "admission",
            "admissions",
            "admission office",
            "admissions office",
            "enrollment",
            "application office",
            "applications"))
        {
            return "admitere";
        }

        if (ContainsAny(query,
            "decanat",
            "decanatul",
            "decan",
            "decanului",
            "dean",
            "dean office",
            "dean's office",
            "deans office",
            "deanery"))
        {
            return "decanat";
        }

        if (ContainsAny(query,
            "secretariat",
            "secretariatul",
            "secretara",
            "secretariatului",
            "faculty office",
            "student office",
            "faculty secretariat",
            "secretary office"))
        {
            return "secretariat";
        }

        return null;
    }

    string ResolveFacultyKey(string query)
    {
        if (ContainsAny(query,
            "fiesc",
            "calculatoare",
            "cti",
            "automatica",
            "automatică",
            "electronica",
            "electronică",
            "inginerie electrica",
            "inginerie electrică",
            "computer science",
            "computers",
            "automation",
            "electronics",
            "electrical engineering"))
            return "fiesc";

        if (ContainsAny(query,
            "fdsa",
            "drept",
            "stiinte administrative",
            "științe administrative",
            "administratie publica",
            "administrație publică",
            "law",
            "administrative sciences",
            "public administration"))
            return "fdsa";

        if (ContainsAny(query,
            "feaa",
            "economie",
            "contabilitate",
            "marketing",
            "afaceri",
            "administratie si afaceri",
            "administrație și afaceri",
            "economics",
            "business",
            "accounting"))
            return "feaa";

        if (ContainsAny(query,
            "fia",
            "inginerie alimentara",
            "inginerie alimentară",
            "alimentara",
            "alimentară",
            "food engineering",
            "food science"))
            return "fia";

        if (ContainsAny(query,
            "fimar",
            "fim",
            "inginerie mecanica",
            "inginerie mecanică",
            "autovehicule",
            "robotica",
            "robotică",
            "mecanica",
            "mecanică",
            "mechanical engineering",
            "vehicles",
            "automotive",
            "robotics"))
            return "fimar";

        if (ContainsAny(query,
            "flsc",
            "litere",
            "stiinte ale comunicarii",
            "științe ale comunicării",
            "comunicare",
            "jurnalism",
            "romana",
            "română",
            "letters",
            "communication sciences",
            "communication",
            "journalism",
            "romanian"))
            return "flsc";

        if (ContainsAny(query,
            "fmsb",
            "medicina",
            "medicină",
            "stiinte biologice",
            "științe biologice",
            "biologie",
            "nutritie",
            "nutriție",
            "medicine",
            "biological sciences",
            "biology",
            "nutrition"))
            return "fmsb";

        if (ContainsAny(query,
            "silvicultura",
            "silvicultură",
            "paduri",
            "păduri",
            "forestier",
            "forestry",
            "forest",
            "forests"))
            return "silvicultura";

        if (ContainsAny(query,
            "fpse",
            "fse",
            "psihologie",
            "stiinte ale educatiei",
            "științe ale educației",
            "educatie",
            "educație",
            "pedagogie",
            "psychology",
            "education sciences",
            "education",
            "pedagogy"))
            return "fpse";

        return null;
    }

    bool ContainsAny(string query, params string[] terms)
    {
        if (string.IsNullOrWhiteSpace(query) || terms == null)
            return false;

        foreach (var term in terms)
        {
            if (string.IsNullOrWhiteSpace(term))
                continue;

            if (query.Contains(CampusEntity.Normalize(term)))
                return true;
        }

        return false;
    }

    void BuildFromSearchDatabase()
    {
        SearchLocationData[] searchItems = SearchLocationsDatabase.Build();
        if (searchItems == null || searchItems.Length == 0)
            return;

        foreach (var item in searchItems)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.displayLabel))
                continue;

            var entity = ConvertFromSearchLocation(item);
            CampusKnowledgeRules.ApplyKnownCorrections(entity);
            AddOrUpdate(entity);
        }
    }

    CampusEntity ConvertFromSearchLocation(SearchLocationData data)
    {
        string displayName = data.displayLabel;

        if (displayName.Contains(", Corp "))
            displayName = displayName.Substring(0, displayName.IndexOf(", Corp ", StringComparison.Ordinal));

        return new CampusEntity
        {
            id = BuildEntityId(data),
            displayName = displayName.Trim(),
            buildingId = data.buildingId?.Trim(),
            destinationLabel = data.displayLabel?.Trim(),
            preferredEntranceId = data.preferredEntranceId?.Trim(),
            entityType = CampusKnowledgeRules.GuessEntityType(data.displayLabel, data.buildingId),
            shortDescription = BuildShortDescription(data),
            aliases = (data.aliases ?? Array.Empty<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray(),
            keywords = BuildKeywords(data),
            specialRules = Array.Empty<string>(),
            canShowOnMap = true,
            canStartNavigation = true
        };
    }

    string BuildEntityId(SearchLocationData data)
    {
        string label = data.displayLabel ?? "unknown";
        return Slugify(label);
    }

    string BuildShortDescription(SearchLocationData data)
    {
        if (string.IsNullOrWhiteSpace(data.displayLabel))
            return AppLanguagePreference.IsEnglish ? "Location in the USV campus." : "Locație din campusul USV.";

        if (CampusEntity.Normalize(data.displayLabel).StartsWith("sala "))
            return AppLanguagePreference.IsEnglish ? "Room in the USV campus." : "Sală din campusul USV.";

        return AppLanguagePreference.IsEnglish ? "Location in the USV campus." : "Locație din campusul USV.";
    }

    string[] BuildKeywords(SearchLocationData data)
    {
        var values = new List<string>();

        if (!string.IsNullOrWhiteSpace(data.buildingId))
            values.Add(data.buildingId);

        if (!string.IsNullOrWhiteSpace(data.displayLabel))
        {
            string label = CampusEntity.Normalize(data.displayLabel);

            if (label.StartsWith("sala "))
            {
                values.Add("sala");
                values.Add("room");
            }

            if (label.Contains("aula magna"))
                values.Add("aula magna");

            if (label.Contains("biblioteca"))
            {
                values.Add("biblioteca");
                values.Add("library");
            }

            if (label.Contains("observator"))
            {
                values.Add("observator");
                values.Add("observatory");
            }
        }

        return values
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    void AddOrUpdate(CampusEntity entity)
    {
        if (entity == null || !entity.IsValid())
            return;

        string id = entity.id?.Trim();
        string destinationLabel = entity.destinationLabel?.Trim();

        if (!string.IsNullOrWhiteSpace(id) && byId.TryGetValue(id, out var existingById))
        {
            ReplaceEntity(existingById, entity);
            return;
        }

        if (!string.IsNullOrWhiteSpace(destinationLabel) && byDestinationLabel.TryGetValue(destinationLabel, out var existingByLabel))
        {
            ReplaceEntity(existingByLabel, entity);
            return;
        }

        allEntities.Add(entity);

        if (!string.IsNullOrWhiteSpace(id))
            byId[id] = entity;

        if (!string.IsNullOrWhiteSpace(destinationLabel))
            byDestinationLabel[destinationLabel] = entity;
    }

    void ReplaceEntity(CampusEntity target, CampusEntity source)
    {
        if (target == null || source == null)
            return;

        target.id = string.IsNullOrWhiteSpace(source.id) ? target.id : source.id;
        target.displayName = string.IsNullOrWhiteSpace(source.displayName) ? target.displayName : source.displayName;
        target.buildingId = string.IsNullOrWhiteSpace(source.buildingId) ? target.buildingId : source.buildingId;
        target.destinationLabel = string.IsNullOrWhiteSpace(source.destinationLabel) ? target.destinationLabel : source.destinationLabel;
        target.preferredEntranceId = string.IsNullOrWhiteSpace(source.preferredEntranceId) ? target.preferredEntranceId : source.preferredEntranceId;

        if (source.entityType != CampusEntityType.Unknown)
            target.entityType = source.entityType;

        target.shortDescription = string.IsNullOrWhiteSpace(source.shortDescription)
            ? target.shortDescription
            : source.shortDescription;

        target.aliases = MergeStrings(target.aliases, source.aliases);
        target.keywords = MergeStrings(target.keywords, source.keywords);
        target.specialRules = MergeStrings(target.specialRules, source.specialRules);

        target.canShowOnMap = source.canShowOnMap;
        target.canStartNavigation = source.canStartNavigation;

        if (!string.IsNullOrWhiteSpace(target.id))
            byId[target.id] = target;

        if (!string.IsNullOrWhiteSpace(target.destinationLabel))
            byDestinationLabel[target.destinationLabel] = target;
    }

    int ScoreEntity(CampusEntity entity, string query)
    {
        if (entity == null || string.IsNullOrWhiteSpace(query))
            return 0;

        int best = 0;
        string[] queryTokens = query
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var term in entity.GetAllSearchTerms())
        {
            if (string.IsNullOrWhiteSpace(term))
                continue;

            bool shortToken = term.Length == 1;

            if (shortToken)
            {
                // Literele de tip A / E / F se iau în calcul doar ca token exact,
                // nu prin Contains() pe propoziții întregi.
                bool exactTokenMatch = queryTokens.Any(t => t == term);
                if (exactTokenMatch)
                    best = Math.Max(best, 95);

                continue;
            }

            if (term == query)
                best = Math.Max(best, 130);
            else if (term.StartsWith(query))
                best = Math.Max(best, 95);
            else if (query.StartsWith(term))
                best = Math.Max(best, 90);
            else if (term.Contains(query))
                best = Math.Max(best, 60);
            else if (query.Contains(term))
                best = Math.Max(best, 75);
        }

        string display = CampusEntity.Normalize(entity.displayName);
        if (!string.IsNullOrWhiteSpace(display))
        {
            if (display == query)
                best += 20;
            else if (query.Contains(display))
                best += 12;
        }

        return best;
    }

    string SimplifyNaturalQuery(string normalizedRaw)
    {
        if (string.IsNullOrWhiteSpace(normalizedRaw))
            return string.Empty;

        string q = normalizedRaw;
        q = q.Replace("?", " ").Replace("!", " ").Replace(".", " ").Trim();

        string[] prefixes =
        {
            "du-ma la ",
            "du ma la ",
            "ghideaza-ma la ",
            "ghideaza ma la ",
            "ghideaza-ma ",
            "ghideaza ma ",
            "ghideaza ",
            "ghideaza catre ",
            "ghideaza spre ",
            "navigheaza la ",
            "navigheaza spre ",
            "porneste navigatia spre ",
            "porneste navigatia la ",
            "pornește navigația spre ",
            "pornește navigația la ",
            "arata-mi ",
            "arata mi ",
            "arata ",
            "arată-mi ",
            "arată mi ",
            "arată ",
            "unde este ",
            "unde e ",
            "cum ajung la ",
            "vreau sa merg la ",
            "vreau sa ajung la ",
            "merg la ",
            "where is the ",
            "where is ",
            "where can i find ",
            "how do i get to ",
            "take me to ",
            "guide me to ",
            "navigate to ",
            "start navigation to ",
            "show me ",
            "show ",
            "the "
        };

        bool changed;
        do
        {
            changed = false;
            foreach (var prefix in prefixes)
            {
                if (q.StartsWith(prefix))
                {
                    q = q.Substring(prefix.Length).Trim();
                    changed = true;
                }
            }
        } while (changed);

        return q.Trim();
    }

    IEnumerable<string> BuildTokenQueries(string simplified)
    {
        var result = new List<string>();

        if (string.IsNullOrWhiteSpace(simplified))
            return result;

        AddIfValid(result, simplified);

        string[] tokens = simplified
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(x => x.Length >= 1)
            .ToArray();

        if (tokens.Length >= 2)
        {
            for (int i = 0; i < tokens.Length - 1; i++)
                AddIfValid(result, $"{tokens[i]} {tokens[i + 1]}");
        }

        foreach (var t in tokens)
            AddIfValid(result, t);

        return result;
    }

    void AddIfValid(List<string> list, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        string v = value.Trim();
        if (!list.Contains(v))
            list.Add(v);
    }

    static string[] MergeStrings(string[] a, string[] b)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (a != null)
        {
            foreach (var item in a)
            {
                if (!string.IsNullOrWhiteSpace(item))
                    set.Add(item.Trim());
            }
        }

        if (b != null)
        {
            foreach (var item in b)
            {
                if (!string.IsNullOrWhiteSpace(item))
                    set.Add(item.Trim());
            }
        }

        var result = new string[set.Count];
        set.CopyTo(result);
        return result;
    }

    static string Slugify(string value)
    {
        string s = CampusEntity.Normalize(value);
        if (string.IsNullOrWhiteSpace(s))
            return "unknown";

        char[] arr = s
            .Select(c => char.IsLetterOrDigit(c) ? c : '_')
            .ToArray();

        string raw = new string(arr);

        while (raw.Contains("__"))
            raw = raw.Replace("__", "_");

        return raw.Trim('_');
    }

    void EnsureInitialized()
    {
        if (!initialized)
            Initialize();
    }
}