using System.Text.RegularExpressions;

public static class CampusLiveInfoIntentDetector
{
    public static bool TryBuildRequest(string userQuery, out CampusLiveInfoRequest request)
    {
        request = null;

        string raw = userQuery ?? string.Empty;
        string q = CampusEntity.Normalize(raw);

        if (string.IsNullOrWhiteSpace(q))
            return false;

        if (LooksLikePureLocationQuery(q) && !LooksLikeExplicitLiveInfoQuery(q))
            return false;

        if (TryBuildLibraryRequest(raw, q, out request))
            return true;

        if (TryBuildPoolRequest(raw, q, out request))
            return true;

        if (TryBuildAuditoriumRequest(raw, q, out request))
            return true;

        return false;
    }

    static bool TryBuildLibraryRequest(string raw, string normalized, out CampusLiveInfoRequest request)
    {
        request = null;

        bool mentionsLibrary =
            ContainsAny(normalized, "biblioteca", "bibliotecii", "library");

        bool asksLiveInfo =
            ContainsAny(normalized,
                "deschis", "inchis", "închis",
                "inchide", "închide",
                "se inchide", "se închide",
                "program", "programul",
                "orar", "orarul",
                "la ce ora", "la ce oră",
                "acum", "azi", "astazi", "astăzi",
                "maine", "mâine", "saptamana", "săptămâna"
            );

        if (!mentionsLibrary || !asksLiveInfo)
            return false;

        request = new CampusLiveInfoRequest
        {
            rawQuery = raw,
            normalizedQuery = normalized,
            infoType = CampusLiveInfoType.LibrarySchedule,
            targetEntityId = "biblioteca",
            timeHint = DetectTimeHint(normalized)
        };

        return true;
    }

    static bool TryBuildPoolRequest(string raw, string normalized, out CampusLiveInfoRequest request)
    {
        request = null;

        bool mentionsPool =
            ContainsAny(normalized,
                "bazin",
                "piscina",
                "piscină",
                "complex de natatie",
                "complex de natație",
                "complexul de natatie",
                "complexul de natație",
                "natatie",
                "natație"
            );

        bool asksLiveInfo =
            ContainsAny(normalized,
                "deschis", "deschisa", "deschisă",
                "inchis", "închis", "inchisa", "închisă",
                "inchide", "închide",
                "se inchide", "se închide",
                "program", "programul",
                "orar", "orarul",
                "la ce ora", "la ce oră",
                "saptamana", "săptămâna"
            )
            ||
            ContainsTokenAny(normalized,
                "acum",
                "azi",
                "astazi",
                "astăzi",
                "maine",
                "mâine"
            );

        if (!mentionsPool || !asksLiveInfo)
            return false;

        request = new CampusLiveInfoRequest
        {
            rawQuery = raw,
            normalizedQuery = normalized,
            infoType = CampusLiveInfoType.PoolSchedule,
            targetEntityId = "complex_natatie",
            timeHint = DetectTimeHint(normalized)
        };

        return true;
    }

    static bool TryBuildAuditoriumRequest(string raw, string normalized, out CampusLiveInfoRequest request)
    {
        request = null;

        bool mentionsAuditorium =
            ContainsAny(normalized,
                "auditorium",
                "joseph schmidt",
                "schmidt"
            );

        bool asksEvents =
            ContainsAny(normalized,
                "eveniment", "evenimente",
                "program",
                "azi", "astazi", "astăzi",
                "maine", "mâine",
                "saptamana", "săptămâna",
                "ce se intampla", "ce se întâmplă"
            );

        if (!mentionsAuditorium || !asksEvents)
            return false;

        request = new CampusLiveInfoRequest
        {
            rawQuery = raw,
            normalizedQuery = normalized,
            infoType = CampusLiveInfoType.AuditoriumEvents,
            targetEntityId = "auditorium_joseph_schmidt",
            timeHint = DetectTimeHint(normalized)
        };

        return true;
    }

    static bool LooksLikePureLocationQuery(string normalized)
    {
        return ContainsAny(normalized,
            "unde este",
            "unde e",
            "arata-mi",
            "arată-mi",
            "arata mi",
            "arată mi",
            "arata ",
            "arată ",
            "du-ma la",
            "du-mă la",
            "du ma la",
            "navigheaza la",
            "navighează la",
            "cum ajung la"
        );
    }

    static bool LooksLikeExplicitLiveInfoQuery(string normalized)
    {
        return ContainsAny(normalized,
            "deschis", "deschisa", "deschisă",
            "inchis", "închis", "inchisa", "închisă",
            "program", "programul",
            "orar", "orarul",
            "inchide", "închide",
            "se inchide", "se închide",
            "la ce ora", "la ce oră",
            "saptamana", "săptămâna",
            "evenimente"
        )
        ||
        ContainsTokenAny(normalized,
            "acum",
            "azi",
            "astazi",
            "astăzi",
            "maine",
            "mâine"
        );
    }

    static CampusLiveInfoTimeHint DetectTimeHint(string normalized)
    {
        if (ContainsAny(normalized, "acum"))
            return CampusLiveInfoTimeHint.Now;

        if (ContainsAny(normalized, "azi", "astazi", "astăzi", "maine", "mâine"))
            return CampusLiveInfoTimeHint.Today;

        if (ContainsAny(normalized, "saptamana", "săptămâna", "week"))
            return CampusLiveInfoTimeHint.ThisWeek;

        return CampusLiveInfoTimeHint.Unknown;
    }

    static bool ContainsAny(string haystack, params string[] needles)
    {
        if (string.IsNullOrWhiteSpace(haystack) || needles == null || needles.Length == 0)
            return false;

        for (int i = 0; i < needles.Length; i++)
        {
            string needle = CampusEntity.Normalize(needles[i]);
            if (!string.IsNullOrWhiteSpace(needle) && haystack.Contains(needle))
                return true;
        }

        return false;
    }

    static bool ContainsTokenAny(string haystack, params string[] tokens)
    {
        if (string.IsNullOrWhiteSpace(haystack) || tokens == null || tokens.Length == 0)
            return false;

        string normalizedHaystack = CampusEntity.Normalize(haystack);
        string[] parts = Regex.Split(normalizedHaystack, @"[^a-z0-9]+");

        for (int i = 0; i < parts.Length; i++)
        {
            string part = parts[i];
            if (string.IsNullOrWhiteSpace(part))
                continue;

            for (int j = 0; j < tokens.Length; j++)
            {
                string token = CampusEntity.Normalize(tokens[j]);
                if (!string.IsNullOrWhiteSpace(token) && part == token)
                    return true;
            }
        }

        return false;
    }
}