using System;

public static class CampusClarificationContinuationResolver
{
    public static bool TryResolve(string userQuery, out string selectedOption)
    {
        selectedOption = string.Empty;

        string q = Normalize(userQuery);
        if (string.IsNullOrWhiteSpace(q))
            return false;

        CampusConversationState state = CampusConversationMemoryService.Instance.GetSnapshot();
        if (state == null || !state.awaitingClarification || state.lastClarificationOptions == null || state.lastClarificationOptions.Length == 0)
            return false;

        string[] options = state.lastClarificationOptions;

        if (TryResolveByOrdinal(q, options, out selectedOption))
            return true;

        int bestIndex = -1;
        int bestScore = 0;
        bool tie = false;

        for (int i = 0; i < options.Length; i++)
        {
            string option = options[i] ?? string.Empty;
            string normalizedOption = Normalize(option);
            string localizedOption = Normalize(CampusAITexts.LocalizeCandidateLabel(option));

            int score = Math.Max(
                Score(q, normalizedOption),
                Score(q, localizedOption)
            );

            if (score <= 0)
                continue;

            if (score > bestScore)
            {
                bestScore = score;
                bestIndex = i;
                tie = false;
            }
            else if (score == bestScore)
            {
                tie = true;
            }
        }

        if (bestIndex >= 0 && !tie)
        {
            selectedOption = options[bestIndex];
            return true;
        }

        return false;
    }

    static bool TryResolveByOrdinal(string q, string[] options, out string selectedOption)
    {
        selectedOption = string.Empty;

        if (options == null || options.Length == 0)
            return false;

        int index = -1;

        if (q == "1" || q == "prima" || q == "primul" || q == "prima varianta" || q == "prima opțiune" || q == "prima optiune" ||
            q == "first" || q == "first option" || q == "the first" || q == "the first option")
            index = 0;
        else if (q == "2" || q == "a doua" || q == "a doua varianta" || q == "a doua opțiune" || q == "a doua optiune" ||
                 q == "second" || q == "second option" || q == "the second" || q == "the second option")
            index = 1;
        else if (q == "3" || q == "a treia" || q == "a treia varianta" || q == "a treia opțiune" || q == "a treia optiune" ||
                 q == "third" || q == "third option" || q == "the third" || q == "the third option")
            index = 2;
        else if (q == "4" || q == "a patra" || q == "a patra varianta" || q == "a patra opțiune" || q == "a patra optiune" ||
                 q == "fourth" || q == "fourth option" || q == "the fourth" || q == "the fourth option")
            index = 3;
        else if (q == "ultima" || q == "ultimul" || q == "ultima varianta" || q == "ultima opțiune" || q == "ultima optiune" ||
                 q == "last" || q == "last option" || q == "the last" || q == "the last option")
            index = options.Length - 1;

        if (index < 0 || index >= options.Length)
            return false;

        selectedOption = options[index];
        return true;
    }

    static int Score(string query, string option)
    {
        if (string.IsNullOrWhiteSpace(query) || string.IsNullOrWhiteSpace(option))
            return 0;

        if (query == option)
            return 100;

        if (option.Contains(query) && query.Length >= 3)
            return 80;

        if (query.Contains(option) && option.Length >= 3)
            return 70;

        string[] queryWords = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int matchedWords = 0;

        for (int i = 0; i < queryWords.Length; i++)
        {
            if (queryWords[i].Length < 3)
                continue;

            if (option.Contains(queryWords[i]))
                matchedWords++;
        }

        if (matchedWords > 0)
            return 40 + matchedWords;

        return 0;
    }

    static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = value.Trim().ToLowerInvariant();
        s = s.Replace("ă", "a").Replace("â", "a").Replace("î", "i");
        s = s.Replace("ș", "s").Replace("ş", "s");
        s = s.Replace("ț", "t").Replace("ţ", "t");
        s = s.Replace("'", "");
        return s;
    }
}
