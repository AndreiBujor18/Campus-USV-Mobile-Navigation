using System.Collections.Generic;

public static class CampusSuggestionBuilder
{
    const int MaxSuggestions = 3;

    public static List<CampusSuggestionChipModel> Build(CampusConversationState state)
    {
        var result = new List<CampusSuggestionChipModel>();

        if (state == null)
            return result;

        if (state.awaitingClarification)
            return result;

        string entityId = Normalize(state.lastEntityId);
        bool en = AppLanguagePreference.IsEnglish;

        if (IsLibraryEntity(entityId))
        {
            Add(result,
                en ? "Is it open now?" : "Este deschisă acum?",
                en ? "Is it open now?" : "Este deschisă acum?");

            Add(result,
                en ? "What time does it close?" : "La ce oră se închide?",
                en ? "What time does it close?" : "Și la ce oră se închide?");

            Add(result,
                en ? "Schedule" : "Programul",
                en ? "What is the library schedule?" : "Și programul?");

            return Trim(result);
        }

        if (IsPoolEntity(entityId))
        {
            Add(result,
                en ? "Schedule" : "Programul",
                en ? "What is the swimming pool schedule?" : "Care este programul bazinului?");

            Add(result,
                en ? "Today" : "Azi",
                en ? "What is the swimming pool schedule today?" : "Care este programul bazinului azi?");

            Add(result,
                en ? "Open now?" : "Acum",
                en ? "Is the swimming pool open now?" : "Este deschis bazinul acum?");

            return Trim(result);
        }

        if (IsAuditoriumEntity(entityId))
        {
            Add(result,
                en ? "Events" : "Evenimente",
                en ? "What events are there?" : "Ce evenimente sunt?");

            Add(result,
                en ? "This week" : "Săptămâna asta",
                en ? "What events are this week?" : "Ce evenimente sunt săptămâna asta?");

            Add(result,
                en ? "Today" : "Și azi?",
                en ? "What events are today?" : "Și azi?");

            return Trim(result);
        }

        return result;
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

    static void Add(List<CampusSuggestionChipModel> list, string label, string query)
    {
        if (list == null || string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(query))
            return;

        list.Add(new CampusSuggestionChipModel(label, query));
    }

    static List<CampusSuggestionChipModel> Trim(List<CampusSuggestionChipModel> list)
    {
        if (list.Count <= MaxSuggestions)
            return list;

        return list.GetRange(0, MaxSuggestions);
    }

    static string Normalize(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : value.Trim().ToLowerInvariant();
    }
}
