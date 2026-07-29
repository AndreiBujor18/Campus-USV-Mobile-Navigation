public static class CampusFollowUpResolver
{
    public static bool TryResolve(string userQuery, out CampusFollowUpDecision decision)
    {
        decision = CampusFollowUpDecision.None();

        string normalized = Normalize(userQuery);
        if (string.IsNullOrWhiteSpace(normalized))
            return false;

        CampusConversationState state = CampusConversationMemoryService.Instance.GetSnapshot();
        if (state == null || !state.HasResolvedEntity())
            return false;

        if (LooksLikeShowOnMapFollowUp(normalized))
        {
            if (!state.lastCanShowOnMap)
            {
                decision = CampusFollowUpDecision.None(
                    AppLanguagePreference.IsEnglish
                        ? "The last entity does not support ShowOnMap."
                        : "Ultima entitate nu permite ShowOnMap."
                );
                return false;
            }

            decision = CampusFollowUpDecision.Create(
                CampusFollowUpActionType.ShowOnMap,
                state.lastEntityId,
                state.lastEntityDisplayName,
                "Follow-up local -> ShowOnMap"
            );
            return true;
        }

        if (LooksLikeStartNavigationFollowUp(normalized))
        {
            if (!state.lastCanStartNavigation)
            {
                decision = CampusFollowUpDecision.None(
                    AppLanguagePreference.IsEnglish
                        ? "The last entity does not support StartNavigation."
                        : "Ultima entitate nu permite StartNavigation."
                );
                return false;
            }

            decision = CampusFollowUpDecision.Create(
                CampusFollowUpActionType.StartNavigation,
                state.lastEntityId,
                state.lastEntityDisplayName,
                "Follow-up local -> StartNavigation"
            );
            return true;
        }

        return false;
    }

    static bool LooksLikeShowOnMapFollowUp(string q)
    {
        return ContainsAny(q,
            // Romanian
            "arata-mi pe harta",
            "arată-mi pe hartă",
            "arata mi pe harta",
            "arată mi pe hartă",
            "arata-mi unde este",
            "arată-mi unde este",
            "arata mi unde este",
            "arată mi unde este",
            "arata-mi-o",
            "arată-mi-o",
            "arata mi o",
            "arată mi o",
            "si pe harta",
            "și pe hartă",
            "pe harta",
            "pe hartă",
            "si arata-mi pe harta",
            "și arată-mi pe hartă",

            // English
            "show on map",
            "show it on map",
            "show it on the map",
            "show me on map",
            "show me on the map",
            "show me where it is",
            "show me where is it",
            "show where it is",
            "where is it on the map",
            "on map",
            "on the map",
            "map",
            "open map",
            "open the map",
            "display on map",
            "display it on map",
            "display it on the map"
        );
    }

    static bool LooksLikeStartNavigationFollowUp(string q)
    {
        return ContainsAny(q,
            // Romanian
            "porneste navigatia",
            "pornește navigația",
            "porneste navigarea",
            "pornește navigarea",
            "du-ma acolo",
            "du-mă acolo",
            "du ma acolo",
            "navigheaza acolo",
            "navighează acolo",
            "si acum du-ma acolo",
            "și acum du-mă acolo",
            "si acum porneste navigatia",
            "și acum pornește navigația",
            "si navigatia",
            "și navigația",
            "navigatia",
            "navigația",

            // English
            "start navigation",
            "start navigating",
            "start route",
            "start the route",
            "navigate",
            "navigate there",
            "navigate to it",
            "take me there",
            "guide me there",
            "directions",
            "route",
            "route me there",
            "begin navigation",
            "begin route"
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
