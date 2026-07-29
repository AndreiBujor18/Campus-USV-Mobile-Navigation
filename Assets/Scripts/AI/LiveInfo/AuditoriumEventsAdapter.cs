using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine.Networking;

public class AuditoriumEventsAdapter : ICampusLiveSourceAdapter
{
    const string SourceUrl = "https://auditorium.usv.ro/program-activitati/";
    const string SourceLabel = "auditorium.usv.ro/program-activitati";

    public async Task<CampusLiveInfoResult> FetchAsync(CampusLiveInfoRequest request)
    {
        if (request == null)
        {
            return CampusLiveInfoResult.Failure(
                CampusLiveInfoType.AuditoriumEvents,
                "auditorium_joseph_schmidt",
                "Auditorium request is null.",
                SourceLabel
            );
        }

        string html;
        try
        {
            html = await DownloadTextAsync(SourceUrl);
        }
        catch (Exception ex)
        {
            return CampusLiveInfoResult.Failure(
                CampusLiveInfoType.AuditoriumEvents,
                request.targetEntityId,
                $"Nu am putut accesa sursa Auditoriumului: {ex.Message}",
                SourceLabel
            );
        }

        string text = HtmlToStructuredText(html);
        List<AuditoriumEventItem> items = ExtractEventItems(text);

        if (items.Count == 0)
        {
            return CampusLiveInfoResult.Failure(
                CampusLiveInfoType.AuditoriumEvents,
                request.targetEntityId,
                "Am accesat pagina Auditoriumului, dar nu am putut extrage evenimentele.",
                SourceLabel
            );
        }

        string message = BuildMessage(request, items);

        return CampusLiveInfoResult.Success(
            CampusLiveInfoType.AuditoriumEvents,
            string.IsNullOrWhiteSpace(request.targetEntityId) ? "auditorium_joseph_schmidt" : request.targetEntityId,
            message,
            SourceLabel,
            canShowOnMap: true,
            canStartNavigation: true
        );
    }

    async Task<string> DownloadTextAsync(string url)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);

        try
        {
            var operation = request.SendWebRequest();
            var tcs = new TaskCompletionSource<bool>();
            operation.completed += _ => tcs.TrySetResult(true);
            await tcs.Task;

#if UNITY_2020_1_OR_NEWER
            if (request.result != UnityWebRequest.Result.Success)
                throw new Exception(string.IsNullOrWhiteSpace(request.error) ? "Unknown network error." : request.error);
#else
            if (request.isNetworkError || request.isHttpError)
                throw new Exception(string.IsNullOrWhiteSpace(request.error) ? "Unknown network error." : request.error);
#endif

            return request.downloadHandler != null ? request.downloadHandler.text ?? string.Empty : string.Empty;
        }
        finally
        {
            request.Dispose();
        }
    }

    string HtmlToStructuredText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        string decoded = WebUtility.HtmlDecode(html);

        decoded = Regex.Replace(decoded, @"<script[\s\S]*?</script>", " ", RegexOptions.IgnoreCase);
        decoded = Regex.Replace(decoded, @"<style[\s\S]*?</style>", " ", RegexOptions.IgnoreCase);

        decoded = Regex.Replace(decoded, @"</(li|p|div|section|article|h1|h2|h3|h4|h5|h6|br)\s*>", "\n", RegexOptions.IgnoreCase);
        decoded = Regex.Replace(decoded, @"<(li|p|div|section|article|h1|h2|h3|h4|h5|h6|br)[^>]*>", "\n", RegexOptions.IgnoreCase);

        string noTags = Regex.Replace(decoded, @"<[^>]+>", " ");
        noTags = noTags.Replace('\u2013', '-').Replace('\u2014', '-');
        noTags = Regex.Replace(noTags, @"[ \t]+", " ");
        noTags = Regex.Replace(noTags, @"\n\s*\n+", "\n");
        return noTags.Trim();
    }

    List<AuditoriumEventItem> ExtractEventItems(string text)
    {
        var result = new List<AuditoriumEventItem>();

        if (string.IsNullOrWhiteSpace(text))
            return result;

        string[] lines = text
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToArray();

        string currentMonthHeading = string.Empty;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = CleanLine(lines[i]);
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string normalized = CampusEntity.Normalize(line);

            if (IsMonthHeading(normalized))
            {
                currentMonthHeading = line;
                continue;
            }

            if (!LooksLikeEventLine(line, normalized))
                continue;

            DateTime? eventDate = TryParseEventDate(line);

            result.Add(new AuditoriumEventItem
            {
                Title = BuildShortTitle(line),
                Date = eventDate,
                MonthHeading = currentMonthHeading
            });
        }

        return result;
    }

    bool IsMonthHeading(string normalized)
    {
        return Regex.IsMatch(
            normalized,
            @"^(ianuarie|februarie|martie|aprilie|mai|iunie|iulie|august|septembrie|octombrie|noiembrie|decembrie)\s+\d{4}$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
        );
    }

    bool LooksLikeEventLine(string original, string normalized)
    {
        if (string.IsNullOrWhiteSpace(original) || original.Length < 20)
            return false;

        if (ContainsDate(normalized))
            return true;

        if (normalized.StartsWith("home") ||
            normalized.StartsWith("program activitati") ||
            normalized.StartsWith("contact") ||
            normalized.StartsWith("galerie foto") ||
            normalized.StartsWith("interviuri") ||
            normalized.StartsWith("politica") ||
            normalized.StartsWith("sari la continut") ||
            normalized.StartsWith("instrumente de accesibilitate"))
        {
            return false;
        }

        return normalized.Contains("spectacol") ||
               normalized.Contains("concert") ||
               normalized.Contains("conferinta") ||
               normalized.Contains("concurs") ||
               normalized.Contains("festival") ||
               normalized.Contains("teatru") ||
               normalized.Contains("film") ||
               normalized.Contains("stand-up") ||
               normalized.Contains("stand up") ||
               normalized.Contains("ziua bibliotecarului");
    }

    bool ContainsDate(string normalized)
    {
        return Regex.IsMatch(normalized, @"\b\d{1,2}\.\d{1,2}\.\d{4}\b");
    }

    DateTime? TryParseEventDate(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        Match rangeMatch = Regex.Match(
            line,
            @"\b(\d{1,2})\s*(si|și)\s*(\d{1,2})\.(\d{1,2})\.(\d{4})\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
        );

        if (rangeMatch.Success)
        {
            int day = SafeParse(rangeMatch.Groups[1].Value);
            int month = SafeParse(rangeMatch.Groups[4].Value);
            int year = SafeParse(rangeMatch.Groups[5].Value);

            if (IsValidDate(year, month, day))
                return new DateTime(year, month, day);
        }

        Match singleMatch = Regex.Match(
            line,
            @"\b(\d{1,2})\.(\d{1,2})\.(\d{4})\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
        );

        if (singleMatch.Success)
        {
            int day = SafeParse(singleMatch.Groups[1].Value);
            int month = SafeParse(singleMatch.Groups[2].Value);
            int year = SafeParse(singleMatch.Groups[3].Value);

            if (IsValidDate(year, month, day))
                return new DateTime(year, month, day);
        }

        return null;
    }

    string BuildMessage(CampusLiveInfoRequest request, List<AuditoriumEventItem> items)
    {
        DateTime today = DateTime.Now.Date;

        List<AuditoriumEventItem> dated = items
            .Where(x => x != null && x.Date.HasValue)
            .OrderBy(x => x.Date.Value)
            .ToList();

        switch (request != null ? request.timeHint : CampusLiveInfoTimeHint.Unknown)
        {
            case CampusLiveInfoTimeHint.Today:
            case CampusLiveInfoTimeHint.Now:
                {
                    List<AuditoriumEventItem> todayItems = dated
                        .Where(x => x.Date.Value.Date == today)
                        .Take(2)
                        .ToList();

                    if (todayItems.Count == 0)
                        return "Nu am găsit evenimente afișate pentru astăzi la Auditorium Joseph Schmidt.";

                    return "Astăzi la Auditorium Joseph Schmidt:\n" + JoinEvents(todayItems);
                }

            case CampusLiveInfoTimeHint.ThisWeek:
                {
                    DateTime end = today.AddDays(7);

                    List<AuditoriumEventItem> weekItems = dated
                        .Where(x => x.Date.Value.Date >= today && x.Date.Value.Date < end)
                        .Take(2)
                        .ToList();

                    if (weekItems.Count == 0)
                        return "Nu am găsit evenimente afișate pentru următoarele 7 zile la Auditorium Joseph Schmidt.";

                    return "Evenimente în perioada următoare:\n" + JoinEvents(weekItems);
                }

            case CampusLiveInfoTimeHint.Unknown:
            default:
                {
                    List<AuditoriumEventItem> futureItems = dated
                        .Where(x => x.Date.Value.Date >= today)
                        .Take(2)
                        .ToList();

                    if (futureItems.Count > 0)
                        return "Evenimente viitoare la Auditorium Joseph Schmidt:\n" + JoinEvents(futureItems);

                    return "Nu am găsit evenimente viitoare publicate pentru Auditorium Joseph Schmidt în programul disponibil.";
                }
        }
    }

    string JoinEvents(List<AuditoriumEventItem> items)
    {
        if (items == null || items.Count == 0)
            return string.Empty;

        var parts = new List<string>();

        for (int i = 0; i < items.Count; i++)
            parts.Add("- " + FormatEvent(items[i]));

        return string.Join("\n", parts);
    }

    string FormatEvent(AuditoriumEventItem item)
    {
        if (item == null)
            return string.Empty;

        string title = string.IsNullOrWhiteSpace(item.Title) ? "Eveniment" : item.Title;

        if (item.Date.HasValue)
            return $"{item.Date.Value:dd.MM.yyyy} – {title}";

        return title;
    }

    string CompactTitle(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return string.Empty;

        string compact = Regex.Replace(line, @"\s+", " ").Trim();

        compact = compact.Replace("Home / Program activități", string.Empty).Trim();
        compact = compact.Trim('-', '•', '*', ' ');

        if (compact.Length > 120)
            compact = compact.Substring(0, 117).TrimEnd() + "...";

        return compact;
    }

    string BuildShortTitle(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return string.Empty;

        string compact = CompactTitle(line);

        compact = Regex.Replace(compact, @"\b\d{1,2}\.\d{1,2}\.\d{4}\b[:\- ]*", " ");
        compact = Regex.Replace(compact, @"\s+", " ").Trim();

        Match quotedRo = Regex.Match(compact, "„([^”]+)”");
        if (quotedRo.Success)
            return quotedRo.Groups[1].Value.Trim();

        Match quotedAscii = Regex.Match(compact, "\"([^\"]+)\"");
        if (quotedAscii.Success)
            return quotedAscii.Groups[1].Value.Trim();

        string[] cutMarkers =
        {
        " organizat",
        " organizată",
        " organizat de",
        " organizată de",
        " de către",
        " pus in scena",
        " pus în scenă",
        " ora ",
        " - "
    };

        for (int i = 0; i < cutMarkers.Length; i++)
        {
            int idx = CampusEntity.Normalize(compact).IndexOf(CampusEntity.Normalize(cutMarkers[i]), StringComparison.Ordinal);
            if (idx > 0)
            {
                compact = compact.Substring(0, idx).Trim();
                break;
            }
        }

        compact = Regex.Replace(compact, @"^(concurs( judetean)? de muzica intitulat)\s+", "", RegexOptions.IgnoreCase);
        compact = Regex.Replace(compact, @"^(spectacol de teatru intitulat)\s+", "", RegexOptions.IgnoreCase);
        compact = Regex.Replace(compact, @"^(conferinta intitulata)\s+", "", RegexOptions.IgnoreCase);
        compact = Regex.Replace(compact, @"^(concertul?|festivalul?|spectacolul?)\s+", "", RegexOptions.IgnoreCase);

        compact = compact.Trim(' ', '-', ':', '–');

        if (compact.Length > 48)
            compact = compact.Substring(0, 45).TrimEnd() + "...";

        return string.IsNullOrWhiteSpace(compact) ? "Eveniment" : compact;
    }

    string CleanLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return string.Empty;

        string clean = Regex.Replace(line, @"\s+", " ").Trim();
        clean = clean.Trim('-', '•', '*', ' ');
        return clean;
    }

    int SafeParse(string value)
    {
        int.TryParse(value, out int result);
        return result;
    }

    bool IsValidDate(int year, int month, int day)
    {
        if (year < 2000 || year > 2100)
            return false;

        if (month < 1 || month > 12)
            return false;

        if (day < 1 || day > DateTime.DaysInMonth(year, month))
            return false;

        return true;
    }

    class AuditoriumEventItem
    {
        public string Title;
        public DateTime? Date;
        public string MonthHeading;
    }
}