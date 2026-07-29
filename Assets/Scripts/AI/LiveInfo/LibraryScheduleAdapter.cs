using System;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class LibraryScheduleAdapter : ICampusLiveSourceAdapter
{
    const string SourceUrl = "https://biblioteca.usv.ro/program/";
    const string SourceLabel = "biblioteca.usv.ro/program";

    public async Task<CampusLiveInfoResult> FetchAsync(CampusLiveInfoRequest request)
    {
        if (request == null)
        {
            return CampusLiveInfoResult.Failure(
                CampusLiveInfoType.LibrarySchedule,
                "biblioteca",
                IsEnglish() ? "Library request is null." : "Cererea pentru bibliotecă este nulă.",
                SourceLabel
            );
        }

        ScheduleWindow weekdays;
        ScheduleWindow saturday;
        bool parsedFromLiveSource = false;

        try
        {
            //Debug.Log($"[LibraryScheduleAdapter] FetchAsync | entity='{request.targetEntityId}' | query='{request.normalizedQuery}' | timeHint={request.timeHint}");

            string html = await DownloadTextAsync(SourceUrl);
            //Debug.Log($"[LibraryScheduleAdapter] Downloaded HTML length = {(html == null ? -1 : html.Length)}");

            string text = NormalizeText(StripHtml(html));
            //Debug.Log($"[LibraryScheduleAdapter] Normalized text length = {text.Length}; preview='{Preview(text)}'");

            parsedFromLiveSource = TryParsePublicSchedule(text, out weekdays, out saturday);
            //Debug.Log($"[LibraryScheduleAdapter] TryParsePublicSchedule = {parsedFromLiveSource}; weekdays={FormatWindowForLog(weekdays)}; saturday={FormatWindowForLog(saturday)}");
        }
        catch (Exception ex)
        {
            //Debug.LogWarning($"[LibraryScheduleAdapter] Live fetch/parse failed. Falling back to local schedule. {ex.GetType().Name}: {ex.Message}");
            parsedFromLiveSource = false;
            weekdays = default(ScheduleWindow);
            saturday = default(ScheduleWindow);
        }

        // Important: do not fail the feature if the official page cannot be downloaded or parsed.
        // The fallback mirrors the current public schedule displayed by the official library page.
        if (!parsedFromLiveSource)
        {
            //Debug.LogWarning("[LibraryScheduleAdapter] Using local fallback schedule for library.");
            UseDefaultSchedule(out weekdays, out saturday);
        }

        DateTime now = DateTime.Now;
        string message = BuildMessage(request, now, weekdays, saturday, parsedFromLiveSource);

        return CampusLiveInfoResult.Success(
            CampusLiveInfoType.LibrarySchedule,
            string.IsNullOrWhiteSpace(request.targetEntityId) ? "biblioteca" : request.targetEntityId,
            message,
            parsedFromLiveSource ? SourceLabel : SourceLabel + " / fallback local",
            canShowOnMap: true,
            canStartNavigation: true
        );
    }

    async Task<string> DownloadTextAsync(string url)
    {
        //Debug.Log($"[LibraryScheduleAdapter] DownloadTextAsync started: {url}");
        UnityWebRequest webRequest = UnityWebRequest.Get(url);
        webRequest.timeout = 15;

        webRequest.SetRequestHeader("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0 Safari/537.36");
        webRequest.SetRequestHeader("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
        webRequest.SetRequestHeader("Accept-Language", "ro-RO,ro;q=0.9,en-US;q=0.8,en;q=0.7");
        webRequest.SetRequestHeader("Cache-Control", "no-cache");

        try
        {
            var operation = webRequest.SendWebRequest();
            var tcs = new TaskCompletionSource<bool>();
            operation.completed += _ => tcs.TrySetResult(true);
            await tcs.Task;

#if UNITY_2020_1_OR_NEWER
            //Debug.Log($"[LibraryScheduleAdapter] HTTP result={webRequest.result}, code={webRequest.responseCode}, error='{webRequest.error}'");
            if (webRequest.result != UnityWebRequest.Result.Success)
                throw new Exception(string.IsNullOrWhiteSpace(webRequest.error) ? $"HTTP/request failed with code {webRequest.responseCode}." : webRequest.error);
#else
            //Debug.Log($"[LibraryScheduleAdapter] HTTP networkError={webRequest.isNetworkError}, httpError={webRequest.isHttpError}, code={webRequest.responseCode}, error='{webRequest.error}'");
            if (webRequest.isNetworkError || webRequest.isHttpError)
                throw new Exception(string.IsNullOrWhiteSpace(webRequest.error) ? $"HTTP/request failed with code {webRequest.responseCode}." : webRequest.error);
#endif

            string body = webRequest.downloadHandler != null ? webRequest.downloadHandler.text ?? string.Empty : string.Empty;
            //Debug.Log($"[LibraryScheduleAdapter] Raw response length={body.Length}; raw preview='{Preview(body)}'");
            return body;
        }
        finally
        {
            webRequest.Dispose();
        }
    }

    void UseDefaultSchedule(out ScheduleWindow weekdays, out ScheduleWindow saturday)
    {
        weekdays = new ScheduleWindow(new TimeSpan(8, 0, 0), new TimeSpan(20, 0, 0));
        saturday = new ScheduleWindow(new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0));
    }

    bool TryParsePublicSchedule(string text, out ScheduleWindow weekdays, out ScheduleWindow saturday)
    {
        weekdays = default(ScheduleWindow);
        saturday = default(ScheduleWindow);

        if (string.IsNullOrWhiteSpace(text))
            return false;

        Match weekdaysMatch = Regex.Match(
            text,
            @"luni\s*[-–—]?\s*vineri\s*:\s*(\d{1,2}\s*:\s*\d{2})\s*[-–—]\s*(\d{1,2}\s*:\s*\d{2})",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
        );

        Match saturdayMatch = Regex.Match(
            text,
            @"sambata\s*:\s*(\d{1,2}\s*:\s*\d{2})\s*[-–—]\s*(\d{1,2}\s*:\s*\d{2})",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
        );

        //Debug.Log($"[LibraryScheduleAdapter] Regex weekdaysMatch={weekdaysMatch.Success}; saturdayMatch={saturdayMatch.Success}");

        if (!weekdaysMatch.Success || !saturdayMatch.Success)
            return false;

        TimeSpan weekdaysStart;
        TimeSpan weekdaysEnd;
        TimeSpan saturdayStart;
        TimeSpan saturdayEnd;

        if (!TryParseTime(weekdaysMatch.Groups[1].Value, out weekdaysStart))
            return false;
        if (!TryParseTime(weekdaysMatch.Groups[2].Value, out weekdaysEnd))
            return false;
        if (!TryParseTime(saturdayMatch.Groups[1].Value, out saturdayStart))
            return false;
        if (!TryParseTime(saturdayMatch.Groups[2].Value, out saturdayEnd))
            return false;

        weekdays = new ScheduleWindow(weekdaysStart, weekdaysEnd);
        saturday = new ScheduleWindow(saturdayStart, saturdayEnd);
        return true;
    }

    string BuildMessage(CampusLiveInfoRequest request, DateTime now, ScheduleWindow weekdays, ScheduleWindow saturday, bool parsedFromLiveSource)
    {
        string normalized = NormalizeQuery(request != null ? request.normalizedQuery ?? string.Empty : string.Empty);

        bool asksClosingTime = ContainsAny(normalized,
            "inchide", "se inchide", "ora de inchidere", "close", "closing", "closing time", "what time does it close", "when does it close");

        bool asksSchedule = ContainsAny(normalized,
            "program", "orar", "schedule", "opening hours", "working hours", "hours", "timetable");

        if (asksClosingTime)
            return BuildClosingTimeMessage(now, weekdays, saturday, parsedFromLiveSource);

        if (asksSchedule && request != null && request.timeHint == CampusLiveInfoTimeHint.Unknown)
            return BuildFullScheduleMessage(weekdays, saturday, parsedFromLiveSource);

        switch (request != null ? request.timeHint : CampusLiveInfoTimeHint.Unknown)
        {
            case CampusLiveInfoTimeHint.Now:
                return BuildNowMessage(now, weekdays, saturday, parsedFromLiveSource);

            case CampusLiveInfoTimeHint.Today:
                return BuildTodayMessage(now, weekdays, saturday, parsedFromLiveSource);

            case CampusLiveInfoTimeHint.ThisWeek:
                return BuildFullScheduleMessage(weekdays, saturday, parsedFromLiveSource);

            case CampusLiveInfoTimeHint.Unknown:
            default:
                return asksSchedule
                    ? BuildFullScheduleMessage(weekdays, saturday, parsedFromLiveSource)
                    : BuildDefaultMessage(now, weekdays, saturday, parsedFromLiveSource);
        }
    }

    string BuildFullScheduleMessage(ScheduleWindow weekdays, ScheduleWindow saturday, bool live)
    {
        if (IsEnglish())
            return $"The public library schedule is Monday-Friday {FormatWindow(weekdays)} and Saturday {FormatWindow(saturday)}." + SourceSuffix(live);

        return $"Programul public al bibliotecii este luni-vineri {FormatWindow(weekdays)} și sâmbătă {FormatWindow(saturday)}." + SourceSuffix(live);
    }

    string BuildNowMessage(DateTime now, ScheduleWindow weekdays, ScheduleWindow saturday, bool live)
    {
        ScheduleWindow todayWindow;
        if (TryGetTodayWindow(now.DayOfWeek, weekdays, saturday, out todayWindow))
        {
            TimeSpan current = now.TimeOfDay;
            bool isOpen = current >= todayWindow.Start && current < todayWindow.End;

            if (isOpen)
            {
                return IsEnglish()
                    ? $"The library is open now. Today's schedule is {FormatWindow(todayWindow)}, closing at {todayWindow.End:hh\\:mm}." + SourceSuffix(live)
                    : $"Biblioteca este deschisă acum. Programul de astăzi este {FormatWindow(todayWindow)}, cu închidere la ora {todayWindow.End:hh\\:mm}." + SourceSuffix(live);
            }

            if (current < todayWindow.Start)
            {
                return IsEnglish()
                    ? $"The library is closed now. Today's schedule starts at {todayWindow.Start:hh\\:mm}." + SourceSuffix(live)
                    : $"Biblioteca este închisă acum. Programul de astăzi începe la ora {todayWindow.Start:hh\\:mm}." + SourceSuffix(live);
            }

            return IsEnglish()
                ? $"The library is closed now. Today's schedule ended at {todayWindow.End:hh\\:mm}." + SourceSuffix(live)
                : $"Biblioteca este închisă acum. Programul de astăzi s-a încheiat la ora {todayWindow.End:hh\\:mm}." + SourceSuffix(live);
        }

        return IsEnglish()
            ? "The library is closed now. There is no public schedule listed for today." + SourceSuffix(live)
            : "Biblioteca este închisă acum. Nu există program public afișat pentru astăzi." + SourceSuffix(live);
    }

    string BuildClosingTimeMessage(DateTime now, ScheduleWindow weekdays, ScheduleWindow saturday, bool live)
    {
        ScheduleWindow todayWindow;
        if (TryGetTodayWindow(now.DayOfWeek, weekdays, saturday, out todayWindow))
        {
            return IsEnglish()
                ? $"The library closes today at {todayWindow.End:hh\\:mm}." + SourceSuffix(live)
                : $"Biblioteca se închide astăzi la ora {todayWindow.End:hh\\:mm}." + SourceSuffix(live);
        }

        return IsEnglish()
            ? "Today the library does not have a public schedule listed." + SourceSuffix(live)
            : "Astăzi biblioteca nu are program public afișat." + SourceSuffix(live);
    }

    string BuildTodayMessage(DateTime now, ScheduleWindow weekdays, ScheduleWindow saturday, bool live)
    {
        ScheduleWindow todayWindow;
        if (TryGetTodayWindow(now.DayOfWeek, weekdays, saturday, out todayWindow))
        {
            return IsEnglish()
                ? $"Today's library schedule is {FormatWindow(todayWindow)}." + SourceSuffix(live)
                : $"Programul de astăzi al bibliotecii este {FormatWindow(todayWindow)}." + SourceSuffix(live);
        }

        return IsEnglish()
            ? "Today the library does not have a public schedule listed." + SourceSuffix(live)
            : "Astăzi biblioteca nu are program public afișat." + SourceSuffix(live);
    }

    string BuildDefaultMessage(DateTime now, ScheduleWindow weekdays, ScheduleWindow saturday, bool live)
    {
        ScheduleWindow todayWindow;
        if (TryGetTodayWindow(now.DayOfWeek, weekdays, saturday, out todayWindow))
        {
            return IsEnglish()
                ? $"Today the library schedule is {FormatWindow(todayWindow)}." + SourceSuffix(live)
                : $"Biblioteca are astăzi programul {FormatWindow(todayWindow)}." + SourceSuffix(live);
        }

        return BuildFullScheduleMessage(weekdays, saturday, live);
    }

    bool TryGetTodayWindow(DayOfWeek dayOfWeek, ScheduleWindow weekdays, ScheduleWindow saturday, out ScheduleWindow window)
    {
        window = default(ScheduleWindow);

        switch (dayOfWeek)
        {
            case DayOfWeek.Monday:
            case DayOfWeek.Tuesday:
            case DayOfWeek.Wednesday:
            case DayOfWeek.Thursday:
            case DayOfWeek.Friday:
                window = weekdays;
                return true;

            case DayOfWeek.Saturday:
                window = saturday;
                return true;

            default:
                return false;
        }
    }

    bool TryParseTime(string value, out TimeSpan result)
    {
        result = default(TimeSpan);
        string cleaned = Regex.Replace(value ?? string.Empty, @"\s+", string.Empty);
        return TimeSpan.TryParse(cleaned, out result);
    }

    string FormatWindow(ScheduleWindow window)
    {
        return $"{window.Start:hh\\:mm}–{window.End:hh\\:mm}";
    }

    string SourceSuffix(bool live)
    {
        if (live)
            return string.Empty;

        return IsEnglish()
            ? " (using the stored official schedule because the live page could not be read right now)"
            : " (folosind programul oficial memorat local, deoarece pagina live nu a putut fi citită momentan)";
    }

    string StripHtml(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        string decoded = WebUtility.HtmlDecode(html);
        decoded = decoded.Replace("&nbsp;", " ").Replace("\u00A0", " ");
        decoded = Regex.Replace(decoded, @"<script[\s\S]*?</script>", " ", RegexOptions.IgnoreCase);
        decoded = Regex.Replace(decoded, @"<style[\s\S]*?</style>", " ", RegexOptions.IgnoreCase);
        decoded = Regex.Replace(decoded, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
        decoded = Regex.Replace(decoded, @"</(p|div|li|h\d|tr|td|th)>", "\n", RegexOptions.IgnoreCase);
        decoded = Regex.Replace(decoded, @"<[^>]+>", " ");
        return decoded;
    }

    string NormalizeText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        string normalized = RemoveDiacritics(text);
        normalized = normalized.Replace('\u2013', '-').Replace('\u2014', '-').Replace('\u2212', '-');
        normalized = normalized.Replace('\u00A0', ' ');
        normalized = Regex.Replace(normalized, @"[ \t]+", " ");
        normalized = Regex.Replace(normalized, @"\n{2,}", "\n");
        return normalized.Trim().ToLowerInvariant();
    }

    string NormalizeQuery(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = RemoveDiacritics(value).ToLowerInvariant();
        s = s.Replace('\u2013', '-').Replace('\u2014', '-').Replace('\u2212', '-');
        return Regex.Replace(s, @"\s+", " ").Trim();
    }

    bool ContainsAny(string haystack, params string[] needles)
    {
        if (string.IsNullOrWhiteSpace(haystack))
            return false;

        foreach (string needle in needles)
        {
            string n = NormalizeQuery(needle);
            if (!string.IsNullOrWhiteSpace(n) && haystack.Contains(n))
                return true;
        }

        return false;
    }

    string RemoveDiacritics(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return text
            .Replace("ă", "a").Replace("â", "a").Replace("î", "i")
            .Replace("ș", "s").Replace("ş", "s")
            .Replace("ț", "t").Replace("ţ", "t")
            .Replace("Ă", "A").Replace("Â", "A").Replace("Î", "I")
            .Replace("Ș", "S").Replace("Ş", "S")
            .Replace("Ț", "T").Replace("Ţ", "T");
    }


    string Preview(string value, int maxChars = 350)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        string oneLine = Regex.Replace(value.Replace("\r", " ").Replace("\n", " "), @"\s+", " ").Trim();
        if (oneLine.Length <= maxChars)
            return oneLine;

        return oneLine.Substring(0, maxChars) + "...";
    }

    string FormatWindowForLog(ScheduleWindow window)
    {
        return $"{window.Start:hh\\:mm}-{window.End:hh\\:mm}";
    }

    bool IsEnglish()
    {
        return AppLanguagePreference.IsEnglish;
    }
}
