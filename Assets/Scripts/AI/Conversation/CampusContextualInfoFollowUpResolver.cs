public static class CampusContextualInfoFollowUpResolver
{
    public static bool TryResolve(string userQuery, out CampusContextualInfoFollowUpDecision decision)
    {
        decision = CampusContextualInfoFollowUpDecision.None();

        string q = Normalize(userQuery);
        if (string.IsNullOrWhiteSpace(q))
            return false;

        CampusConversationState state = CampusConversationMemoryService.Instance.GetSnapshot();
        if (state == null || !state.HasResolvedEntity())
            return false;

        string entityId = Normalize(state.lastEntityId);
        string entityDisplayName = state.lastEntityDisplayName ?? state.lastEntityId ?? string.Empty;

        if (IsLibraryEntity(entityId))
        {
            if (LooksLikeLibraryOpenNow(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.LibraryOpenNow,
                    state.lastEntityId,
                    entityDisplayName,
                    "Este deschisă biblioteca acum?",
                    "Follow-up info -> LibraryOpenNow"
                );
                return true;
            }

            if (LooksLikeLibraryClosingTime(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.LibraryClosingTime,
                    state.lastEntityId,
                    entityDisplayName,
                    "La ce oră se închide biblioteca?",
                    "Follow-up info -> LibraryClosingTime"
                );
                return true;
            }

            if (LooksLikeLibrarySchedule(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.LibrarySchedule,
                    state.lastEntityId,
                    entityDisplayName,
                    "Care este programul bibliotecii?",
                    "Follow-up info -> LibrarySchedule"
                );
                return true;
            }
        }

        if (IsPoolEntity(entityId))
        {
            if (LooksLikePoolOpenNow(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.PoolOpenNow,
                    state.lastEntityId,
                    entityDisplayName,
                    "Este deschis bazinul acum?",
                    "Follow-up info -> PoolOpenNow"
                );
                return true;
            }

            if (LooksLikePoolClosingTime(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.PoolClosingTime,
                    state.lastEntityId,
                    entityDisplayName,
                    "La ce oră se închide bazinul?",
                    "Follow-up info -> PoolClosingTime"
                );
                return true;
            }

            if (LooksLikePoolSchedule(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.PoolSchedule,
                    state.lastEntityId,
                    entityDisplayName,
                    "Care este programul bazinului?",
                    "Follow-up info -> PoolSchedule"
                );
                return true;
            }
        }

        if (IsAuditoriumEntity(entityId))
        {
            if (LooksLikeAuditoriumEventsToday(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.AuditoriumEventsToday,
                    state.lastEntityId,
                    entityDisplayName,
                    "Se ține ceva azi la Auditorium Joseph Schmidt?",
                    "Follow-up info -> AuditoriumEventsToday"
                );
                return true;
            }

            if (LooksLikeAuditoriumEventsThisWeek(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.AuditoriumEventsThisWeek,
                    state.lastEntityId,
                    entityDisplayName,
                    "Ce evenimente sunt săptămâna aceasta la Auditorium Joseph Schmidt?",
                    "Follow-up info -> AuditoriumEventsThisWeek"
                );
                return true;
            }

            if (LooksLikeAuditoriumEventsUpcoming(q))
            {
                decision = CampusContextualInfoFollowUpDecision.Create(
                    CampusContextualInfoFollowUpType.AuditoriumEventsUpcoming,
                    state.lastEntityId,
                    entityDisplayName,
                    "Ce evenimente sunt la Auditorium Joseph Schmidt?",
                    "Follow-up info -> AuditoriumEventsUpcoming"
                );
                return true;
            }
        }

        return false;
    }

    static bool IsLibraryEntity(string normalizedEntityId)
    {
        return normalizedEntityId == "biblioteca";
    }

    static bool IsPoolEntity(string normalizedEntityId)
    {
        return normalizedEntityId == "complex_natatie";
    }

    static bool IsAuditoriumEntity(string normalizedEntityId)
    {
        return normalizedEntityId == "auditorium_joseph_schmidt";
    }

    static bool LooksLikeLibraryOpenNow(string q)
    {
        return ContainsAny(q,
            "este deschisa acum",
            "e deschisa acum",
            "deschisa acum",
            "este deschis acum",
            "e deschis acum",
            "deschis acum",
            "si acum",
            "și acum",
            "acum",
            "is it open now",
            "open now",
            "is open now",
            "is it currently open",
            "currently open",
            "open",
            "closed now"
        );
    }

    static bool LooksLikeLibraryClosingTime(string q)
    {
        return ContainsAny(q,
            "la ce ora se inchide",
            "la ce oră se închide",
            "cand se inchide",
            "când se închide",
            "ora inchiderii",
            "ora închiderii",
            "se inchide la",
            "se închide la",
            "si la ce ora se inchide",
            "și la ce oră se închide",
            "what time does it close",
            "when does it close",
            "closing time",
            "what is the closing time",
            "when is it closing",
            "when do they close"
        );
    }

    static bool LooksLikeLibrarySchedule(string q)
    {
        return ContainsAny(q,
            "care e programul",
            "care este programul",
            "programul",
            "program",
            "orarul",
            "orar",
            "si programul",
            "și programul",
            "si orarul",
            "și orarul",
            "schedule",
            "what is the schedule",
            "what's the schedule",
            "opening hours",
            "working hours",
            "hours",
            "timetable"
        );
    }

    static bool LooksLikePoolOpenNow(string q)
    {
        return ContainsAny(q,
            "este deschis acum",
            "e deschis acum",
            "deschis acum",
            "este deschisa acum",
            "e deschisa acum",
            "deschisa acum",
            "si acum",
            "și acum",
            "acum",
            "is it open now",
            "open now",
            "is open now",
            "is it currently open",
            "currently open",
            "open",
            "closed now"
        );
    }

    static bool LooksLikePoolClosingTime(string q)
    {
        return ContainsAny(q,
            "la ce ora se inchide",
            "la ce oră se închide",
            "cand se inchide",
            "când se închide",
            "ora inchiderii",
            "ora închiderii",
            "se inchide la",
            "se închide la",
            "si la ce ora se inchide",
            "și la ce oră se închide",
            "what time does it close",
            "when does it close",
            "closing time",
            "what is the closing time",
            "when is it closing",
            "when do they close"
        );
    }

    static bool LooksLikePoolSchedule(string q)
    {
        return ContainsAny(q,
            "care e programul",
            "care este programul",
            "programul",
            "program",
            "orarul",
            "orar",
            "si programul",
            "și programul",
            "si orarul",
            "și orarul",
            "schedule",
            "what is the schedule",
            "what's the schedule",
            "opening hours",
            "working hours",
            "hours",
            "timetable"
        );
    }

    static bool LooksLikeAuditoriumEventsToday(string q)
    {
        return ContainsAny(q,
            "si azi",
            "și azi",
            "azi",
            "astazi",
            "astăzi",
            "ce evenimente sunt azi",
            "se tine ceva azi",
            "se ține ceva azi",
            "ce se intampla azi",
            "ce se întâmplă azi",
            "dar azi",
            "și astăzi",
            "today",
            "what events are today",
            "any events today",
            "is there anything today",
            "what is happening today"
        );
    }

    static bool LooksLikeAuditoriumEventsThisWeek(string q)
    {
        return ContainsAny(q,
            "si saptamana asta",
            "și săptămâna asta",
            "saptamana asta",
            "săptămâna asta",
            "saptamana aceasta",
            "săptămâna aceasta",
            "ce evenimente sunt saptamana asta",
            "ce evenimente sunt săptămâna asta",
            "ce evenimente sunt saptamana aceasta",
            "ce evenimente sunt săptămâna aceasta",
            "dar saptamana asta",
            "dar săptămâna asta",
            "this week",
            "what events are this week",
            "events this week",
            "any events this week"
        );
    }

    static bool LooksLikeAuditoriumEventsUpcoming(string q)
    {
        return ContainsAny(q,
            "ce evenimente sunt",
            "ce evenimente mai sunt",
            "ce se intampla",
            "ce se întâmplă",
            "ce urmeaza",
            "ce urmează",
            "evenimente",
            "events",
            "upcoming events",
            "what events are there",
            "what is happening",
            "what's happening"
        );
    }

    static bool ContainsAny(string haystack, params string[] needles)
    {
        if (string.IsNullOrWhiteSpace(haystack) || needles == null || needles.Length == 0)
            return false;

        for (int i = 0; i < needles.Length; i++)
        {
            string needle = Normalize(needles[i]);
            if (!string.IsNullOrWhiteSpace(needle) && haystack.Contains(needle))
                return true;
        }

        return false;
    }

    static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = value.Trim().ToLowerInvariant();
        s = s.Replace("ă", "a").Replace("â", "a").Replace("î", "i");
        s = s.Replace("ș", "s").Replace("ş", "s");
        s = s.Replace("ț", "t").Replace("ţ", "t");
        return s;
    }
}