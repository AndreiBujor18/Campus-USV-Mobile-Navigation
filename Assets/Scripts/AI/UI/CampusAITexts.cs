using System;

public static class CampusAITexts
{
    public static bool English => AppLanguagePreference.IsEnglish;

    public static string UserLabel =>
        English ? "You" : "Tu";

    public static string AssistantLabel =>
        English ? "Assistant" : "Asistent";

    public static string ContextPrefix =>
        "Context";

    public static string ContextNone =>
        English ? "none" : "-";

    public static string NewContext =>
        English ? "New context" : "Context nou";

    public static string Suggestions =>
        English ? "Suggestions" : "Sugestii";

    public static string HideSuggestions =>
        English ? "Hide suggestions" : "Ascunde sugestiile";

    public static string ShowOnMap =>
        English ? "Show on map" : "Arată pe hartă";

    public static string StartNavigation =>
        English ? "Start navigation" : "Pornește navigația";

    public static string EmptyQuestion =>
        English ? "Write a question or a destination." : "Scrie o întrebare sau o destinație.";

    public static string AssistantReady =>
        English ? "The AI assistant is ready." : "Asistentul AI este pregătit.";

    public static string NoAIResult =>
        English ? "The AI assistant did not return a result." : "AI nu a întors niciun rezultat.";

    public static string CannotRebuildActionContext =>
        English
            ? "I could not rebuild the context for the requested action. Repeat the destination or select it again."
            : "Nu am putut reconstrui contextul pentru acțiunea cerută. Repetă destinația sau selecteaz-o din nou.";

    public static string NoExecutableResult =>
        English ? "There is no executable result yet." : "Nu există încă un rezultat executabil.";

    public static string ExecutionPrefix =>
        English ? "Execution" : "Execuție";

    public static string ExecutionBlockedPrefix =>
        English ? "Execution blocked" : "Execuție blocată";

    public static string WhichLocationDoYouMean =>
        English ? "Which location do you mean? Try: library, swimming pool or auditorium." : "La ce locație te referi?";

    public static string NeedDestinationFirst =>
        English
            ? "I need a destination first. Ask for a campus location, then use this follow-up."
            : "Am nevoie mai întâi de o destinație. Întreabă despre o locație din campus, apoi folosește această comandă.";

    public static string NoActiveClarification =>
        English
            ? "There is no active clarification to select from. Ask an ambiguous campus question first, then choose one of the options."
            : "Nu există o clarificare activă din care să alegi. Pune mai întâi o întrebare ambiguă despre campus, apoi alege una dintre opțiuni.";

    public static string LocalizeExecutionStatus(string status)
    {
        if (!English || string.IsNullOrWhiteSpace(status))
            return status;

        string clean = status.Trim();
        string normalized = Normalize(clean);

        string label = ExtractStatusLabel(clean);
        string localizedLabel = string.IsNullOrWhiteSpace(label)
            ? string.Empty
            : LocalizeCandidateLabel(label);

        if (normalized.Contains("harta") || normalized.Contains("map"))
        {
            return string.IsNullOrWhiteSpace(localizedLabel)
                ? "Showing on map."
                : $"Showing on map: {localizedLabel}.";
        }

        if (normalized.Contains("navig") || normalized.Contains("traseu") || normalized.Contains("route"))
        {
            return string.IsNullOrWhiteSpace(localizedLabel)
                ? "Starting navigation."
                : $"Starting navigation to {localizedLabel}.";
        }

        return LocalizeAssistantMessage(clean);
    }

    public static string LocalizeAssistantMessage(string message)
    {
        if (!English || string.IsNullOrWhiteSpace(message))
            return message;

        string clean = message.Trim();
        string normalized = Normalize(clean);

        if (normalized.Contains("nu am gasit o entitate candidata"))
            return "I couldn't find a matching campus location.";

        if (normalized.StartsWith("la ce locatie te referi"))
            return TranslateClarificationSentence(clean, "Which location do you mean?");

        if (normalized.StartsWith("which location do you mean"))
            return TranslateClarificationSentence(clean, "Which location do you mean?");

        if (normalized.Contains("destinatia este ambigua"))
            return TranslateClarificationSentence(clean, "The destination is ambiguous. Please choose one of the available options.");

        if (normalized.Contains("momentan nu pot verifica live programul bibliotecii"))
            return "I can't check the live library schedule right now.";

        if (normalized.Contains("momentan nu pot verifica programul bibliotecii"))
            return "I can't check the library schedule right now.";

        if (normalized.Contains("momentan nu pot verifica informatia live solicitata"))
            return "I can't verify the requested live information right now.";

        if (normalized.Contains("momentan nu pot verifica live"))
            return "I can't verify the live information right now.";

        if (normalized.StartsWith("am identificat "))
        {
            string name = clean.Substring("Am identificat ".Length).Trim().TrimEnd('.');
            return $"I found {LocalizeCandidateLabel(name)}.";
        }

        string availableOnMapSentence = TryTranslateAvailableOnMapSentence(clean);
        if (!string.IsNullOrWhiteSpace(availableOnMapSentence))
            return availableOnMapSentence;

        string buildingSentence = TryTranslateBuildingSentence(clean);
        if (!string.IsNullOrWhiteSpace(buildingSentence))
            return buildingSentence;

        string bareSentence = TryTranslateBareAssistantMessage(clean);
        if (!string.IsNullOrWhiteSpace(bareSentence))
            return bareSentence;

        return LocalizeCandidateLabel(clean);
    }

    public static string LocalizeCandidateLabel(string label)
    {
        if (!English || string.IsNullOrWhiteSpace(label))
            return label;

        string clean = label.Trim();
        bool hasPeriod = clean.EndsWith(".", StringComparison.Ordinal);
        string withoutPeriod = hasPeriod ? clean.Substring(0, clean.Length - 1).Trim() : clean;

        string translated = TranslateLabelCore(withoutPeriod);
        return hasPeriod ? translated + "." : translated;
    }

    static string ExtractStatusLabel(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return string.Empty;

        int colon = status.LastIndexOf(':');
        if (colon >= 0 && colon + 1 < status.Length)
            return status.Substring(colon + 1).Trim().TrimEnd('.');

        string[] markers =
        {
            "către", "catre", "spre", "la", "harta", "hartă", "map"
        };

        string normalized = Normalize(status);
        for (int i = 0; i < markers.Length; i++)
        {
            string marker = Normalize(markers[i]);
            int idx = normalized.LastIndexOf(marker, StringComparison.Ordinal);
            if (idx < 0)
                continue;

            int originalIdx = Math.Min(status.Length, idx + markers[i].Length);
            if (originalIdx < status.Length)
            {
                string candidate = status.Substring(originalIdx).Trim(' ', ':', '-', '.', '\t');
                if (!string.IsNullOrWhiteSpace(candidate))
                    return candidate;
            }
        }

        return string.Empty;
    }

    static string TranslateClarificationSentence(string sentence, string defaultEnglish)
    {
        if (string.IsNullOrWhiteSpace(sentence))
            return defaultEnglish;

        int colon = sentence.IndexOf(':');
        if (colon < 0)
            return defaultEnglish;

        string tail = sentence.Substring(colon + 1).Trim().TrimEnd('.', '?');
        if (string.IsNullOrWhiteSpace(tail))
            return defaultEnglish;

        tail = tail.Replace(" sau ", ", ");
        tail = tail.Replace(" ori ", ", ");
        tail = tail.Replace(" or ", ", ");

        string[] rawParts = tail.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        if (rawParts == null || rawParts.Length == 0)
            return defaultEnglish;

        string[] translated = new string[rawParts.Length];
        int count = 0;

        for (int i = 0; i < rawParts.Length; i++)
        {
            string part = rawParts[i].Trim();
            if (part.StartsWith("or ", StringComparison.OrdinalIgnoreCase))
                part = part.Substring(3).Trim();

            if (string.IsNullOrWhiteSpace(part))
                continue;

            translated[count++] = LocalizeCandidateLabel(part);
        }

        if (count == 0)
            return defaultEnglish;

        if (count == 1)
            return $"{defaultEnglish}: {translated[0]}";

        if (count == 2)
            return $"{defaultEnglish}: {translated[0]} or {translated[1]}";

        string list = string.Empty;
        for (int i = 0; i < count; i++)
        {
            if (i == 0)
                list = translated[i];
            else if (i == count - 1)
                list += $", or {translated[i]}";
            else
                list += $", {translated[i]}";
        }

        return $"{defaultEnglish}: {list}";
    }

    static string TryTranslateBareAssistantMessage(string sentence)
    {
        if (string.IsNullOrWhiteSpace(sentence))
            return string.Empty;

        string n = Normalize(sentence);

        switch (n)
        {
            case "biblioteca":
            case "library":
            case "library, building e":
            case "biblioteca, corp e":
            case "biblioteca usv – corp e":
            case "biblioteca usv - corp e":
                return "The USV Library is in Building E.";

            case "biblioteca flsc – corp a":
            case "biblioteca flsc - corp a":
            case "biblioteca flsc, corp a":
            case "flsc library":
            case "letters library":
                return "The FLSC Library is in Building A.";

            case "complex_natatie":
            case "complexul de natatie":
            case "swimming pool":
            case "bazin":
            case "bazin corp k":
            case "swimming pool, building k":
                return "Swimming Pool is in Building K.";

            case "corp a":
            case "corp_a":
            case "building a":
                return "Building A.";

            case "corp b":
            case "corp_b":
            case "building b":
                return "Building B.";

            case "corp d":
            case "corp_d":
            case "building d":
                return "Building D.";

            case "corp e":
            case "corp_e":
            case "building e":
                return "Building E.";

            case "restaurant":
            case "cantina":
            case "cantina / restaurant":
            case "canteen":
            case "canteen / restaurant":
                return "Canteen / Restaurant.";

            case "parcul universitații":
            case "parcul universitatii":
            case "parcul_universitatii":
            case "university park":
                return "University Park.";

            case "auditorium joseph schmidt":
            case "auditorium_joseph_schmidt":
                return "Auditorium Joseph Schmidt.";

            case "aula magna":
                return "Aula Magna.";

            case "observator":
            case "observatory":
                return "Observatory.";
        }

        return string.Empty;
    }

    static string TryTranslateAvailableOnMapSentence(string sentence)
    {
        if (string.IsNullOrWhiteSpace(sentence))
            return string.Empty;

        string normalized = Normalize(sentence);
        const string marker = " este disponibil pe harta";

        int idx = normalized.IndexOf(marker, StringComparison.Ordinal);
        if (idx < 0)
            return string.Empty;

        string left = sentence.Substring(0, Math.Min(sentence.Length, idx)).Trim();
        left = left.TrimEnd('.', ':', '-', ' ');

        if (string.IsNullOrWhiteSpace(left))
            return "This location is available on the map.";

        return $"{LocalizeCandidateLabel(left)} is available on the map.";
    }

    static string TryTranslateBuildingSentence(string sentence)
    {
        const string needle = " este în Corp ";
        int idx = sentence.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return string.Empty;

        string left = sentence.Substring(0, idx).Trim();
        string right = sentence.Substring(idx + needle.Length).Trim().TrimEnd('.');

        if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right))
            return string.Empty;

        return $"{LocalizeCandidateLabel(left)} is in Building {right}.";
    }

    static string TranslateLabelCore(string label)
    {
        string clean = label.Trim();
        string n = Normalize(clean);

        if (n.Contains(", corp "))
        {
            int idx = n.IndexOf(", corp ", StringComparison.Ordinal);
            string leftOriginal = clean.Substring(0, clean.LastIndexOf(", Corp ", StringComparison.OrdinalIgnoreCase)).Trim();
            string building = clean.Substring(clean.LastIndexOf(", Corp ", StringComparison.OrdinalIgnoreCase) + ", Corp ".Length).Trim();
            return $"{TranslateLabelCore(leftOriginal)}, Building {building}";
        }

        if (n.StartsWith("corp "))
            return "Building " + clean.Substring(5).Trim();

        if (n.StartsWith("corpul "))
            return "Building " + clean.Substring(7).Trim();

        if (n.StartsWith("caminul "))
            return "Dormitory " + clean.Substring(8).Trim();

        if (n.StartsWith("camin "))
            return "Dormitory " + clean.Substring(6).Trim();

        if (n.StartsWith("camin_") && clean.Length > "camin_".Length)
            return "Dormitory " + clean.Substring("camin_".Length).Trim().ToUpperInvariant();

        if (n.StartsWith("caminul_") && clean.Length > "caminul_".Length)
            return "Dormitory " + clean.Substring("caminul_".Length).Trim().ToUpperInvariant();

        if (n.StartsWith("admitere "))
            return clean.Substring("Admitere ".Length).Trim() + " Admission Office";

        if (n.StartsWith("decanat "))
            return clean.Substring("Decanat ".Length).Trim() + " Dean's Office";

        if (n.StartsWith("secretariat "))
            return clean.Substring("Secretariat ".Length).Trim() + " Faculty Office";

        if (n.StartsWith("admitere_"))
            return clean.Substring("admitere_".Length).Trim().ToUpperInvariant() + " Admission Office";

        if (n.StartsWith("decanat_"))
            return clean.Substring("decanat_".Length).Trim().ToUpperInvariant() + " Dean's Office";

        if (n.StartsWith("secretariat_"))
            return clean.Substring("secretariat_".Length).Trim().ToUpperInvariant() + " Faculty Office";

        if (n.StartsWith("corp_") && clean.Length > "corp_".Length)
            return "Building " + clean.Substring("corp_".Length).Trim().ToUpperInvariant();

        switch (n)
        {
            case "complex_natatie": return "Swimming Pool";
            case "parcul_universitatii": return "University Park";
            case "biblioteca": return "Library";
            case "biblioteca usv – corp e": return "USV Library – Building E";
            case "biblioteca usv - corp e": return "USV Library – Building E";
            case "biblioteca flsc – corp a": return "FLSC Library – Building A";
            case "biblioteca flsc - corp a": return "FLSC Library – Building A";
            case "biblioteca flsc, corp a": return "FLSC Library, Building A";
            case "restaurant": return "Restaurant";
            case "auditorium_joseph_schmidt": return "Auditorium Joseph Schmidt";
            case "cantina / restaurant": return "Canteen / Restaurant";
            case "cantina": return "Canteen";
            case "complexul de natatie": return "Swimming Pool";
            case "complex de natatie": return "Swimming Pool";
            case "bazin": return "Swimming Pool";
            case "bazin corp k": return "Swimming Pool, Building K";
            case "sala de sport": return "Sports Hall";
            case "sala de fitness": return "Fitness Room";
            case "parcul universitatii": return "University Park";
            case "observator": return "Observatory";
            case "foaier": return "Foyer";
            case "foaier, corp f": return "Foyer, Building F";
            case "aula magna": return "Aula Magna";
            case "auditorium joseph schmidt": return "Auditorium Joseph Schmidt";
            case "radio usv": return "Radio USV";
        }

        return clean.Replace("Corp ", "Building ").Replace("Corpul ", "Building ");
    }

    static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = value.Trim().ToLowerInvariant();
        s = s.Replace("ă", "a").Replace("â", "a").Replace("î", "i");
        s = s.Replace("ș", "s").Replace("ş", "s");
        s = s.Replace("ț", "t").Replace("ţ", "t");
        s = s.Replace("?", "").Replace("!", "").Replace(".", "");
        return s.Trim();
    }
}
