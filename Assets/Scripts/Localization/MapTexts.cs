using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class MapTexts
{
    static bool English => AppLanguagePreference.IsEnglish;

    public static string LocationTitleNone => English ? "Name: -" : "Denumire: -";
    public static string SelectLocation => English ? "Select a location." : "Selectează o locație.";
    public static string EnterLocation => English ? "Enter a location." : "Introdu locația.";
    public static string NoResultsFound => English ? "No results found." : "Niciun rezultat găsit.";
    public static string NoResults => English ? "No results found." : "Nu am găsit rezultate.";

    public static string AccessibleRouteFallback => English
        ? "Accessible route unavailable. Showing the standard route."
        : "Rută accesibilă indisponibilă. Se afișează ruta standard.";

    public static string PrimaryEntrance => English ? "Main entrance" : "Intrare principală";

    static readonly Dictionary<string, string> SpecificLabels = new Dictionary<string, string>
    {
        { "Aula Magna, Corp A", "Aula Magna, Building A" },
        { "Amf. Dragomir Hurmuzescu, Corp D", "Dragomir Hurmuzescu Amphitheatre, Building D" },
        { "Amf. Remus Răduleț, Corp D", "Remus Răduleț Amphitheatre, Building D" },
        { "Amf. Nicolae Boțan, Corp D", "Nicolae Boțan Amphitheatre, Building D" },
        { "Amf. Dimitrie Leonida, Corp D", "Dimitrie Leonida Amphitheatre, Building D" },
        { "BookCafe, Corp D", "BookCafe, Building D" },
        { "Aula E, Corp E", "Aula E, Building E" },
        { "Bibliotecă, Corp E", "Library, Building E" },
        { "Auditorium Joseph Schmidt, Corp F", "Auditorium Joseph Schmidt, Building F" },
        { "Radio USV, Corp F", "USV Radio, Building F" },
        { "Foaier, Corp F", "Foyer, Building F" },
        { "Bazin, Corp K", "Swimming Pool, Building K" },
        { "INCUBAF, Corp H", "INCUBAF, Building H" },
        { "Cantină", "Canteen / Restaurant" },
        { "PsihoConsil, Corp C1", "Psycho-counseling, Dormitory C1" },
        { "Club, Corp C1", "Club, Dormitory C1" },
        { "Microcantină, Corp C4", "Micro-canteen, Dormitory C4" },
        { "Cămin C1", "Dormitory C1" },
        { "Cămin C2", "Dormitory C2" },
        { "Cămin C4", "Dormitory C4" },
        { "Cămin C5", "Dormitory C5" },
        { "Sala de Sport", "Sports Hall" },
        { "Teren de Sport", "Sports Field" },
        { "Sală de Fitness, Corp L", "Fitness Hall, Building L" },
        { "Sală de Forță, Corp L", "Weight Room, Building L" },
        { "Parcul Universității", "University Park" }
    };

    public static string LocationTitle(string localizedName)
    {
        return English ? $"Name: {localizedName}" : $"Denumire: {localizedName}";
    }

    public static string LocationLabel(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return raw;

        if (!English)
            return raw;

        string clean = raw.Trim();

        if (SpecificLabels.TryGetValue(clean, out string specific))
            return specific;

        string admin = TryLocalizeAdministrativeLabel(clean);
        if (!string.IsNullOrWhiteSpace(admin))
            return admin;

        Match room = Regex.Match(clean, @"^Sala\s+(.+?),\s*Corp\s+(.+)$");
        if (room.Success)
            return $"Room {room.Groups[1].Value}, Building {room.Groups[2].Value}";

        Match building = Regex.Match(clean, @"^Corp\s+(.+)$");
        if (building.Success)
            return $"Building {building.Groups[1].Value}";

        if (clean.Contains("Corp "))
            return clean.Replace("Corp", "Building");

        if (clean.StartsWith("Cămin "))
            return clean.Replace("Cămin", "Dormitory");

        return clean;
    }

    static string TryLocalizeAdministrativeLabel(string clean)
    {
        Match match = Regex.Match(clean, @"^(Secretariat|Decanat|Admitere)\s+(.+?),\s*Corp\s+(.+)$");
        if (!match.Success)
            return string.Empty;

        string type = match.Groups[1].Value;
        string faculty = match.Groups[2].Value;
        string building = match.Groups[3].Value;

        if (type == "Secretariat")
            return $"{faculty} Faculty Office, Building {building}";

        if (type == "Decanat")
            return $"{faculty} Dean's Office, Building {building}";

        if (type == "Admitere")
            return $"{faculty} Admission Office, Building {building}";

        return string.Empty;
    }

    public static string BuildingLabel(string buildingId, string fallbackDisplayName)
    {
        if (!English)
            return fallbackDisplayName;

        if (string.IsNullOrWhiteSpace(buildingId))
            return LocationLabel(fallbackDisplayName);

        switch (buildingId.Trim())
        {
            case "Restaurant": return "Canteen / Restaurant";
            case "Sala Sport": return "Sports Hall";
            case "Teren Sport": return "Sports Field";
            case "Parc": return "University Park";
            case "C1": return "Dormitory C1";
            case "C2": return "Dormitory C2";
            case "C4": return "Dormitory C4";
            case "N": return "Dormitory C5 / Building N";
            case "Corp L": return "Building L";
            default:
                return $"Building {buildingId}";
        }
    }

    public static string LocationDescription(string rawDescription, string buildingId, string rawTitle)
    {
        if (!English)
            return string.IsNullOrWhiteSpace(rawDescription) ? SelectLocation : rawDescription;

        string label = !string.IsNullOrWhiteSpace(rawTitle)
            ? LocationLabel(rawTitle)
            : BuildingLabel(buildingId, rawTitle);

        if (string.IsNullOrWhiteSpace(label))
            label = "The selected location";

        return $"{label} is selected. Choose an entrance or start AR navigation.";
    }
}
