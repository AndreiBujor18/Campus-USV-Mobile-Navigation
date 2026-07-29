using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class PoolScheduleAdapter : ICampusLiveSourceAdapter
{
    const string SourceUrl = "https://usv.ro/timp-liber/complexului-de-natatie-si-kinetoterapie/program-cnk/";
    const string SourceLabel = "usv.ro/program-cnk";

    public async Task<CampusLiveInfoResult> FetchAsync(CampusLiveInfoRequest request)
    {
        if (request == null)
        {
            return CampusLiveInfoResult.Failure(
                CampusLiveInfoType.PoolSchedule,
                "complex_natatie",
                IsEnglish() ? "Pool request is null." : "Cererea pentru Complexul de natație este nulă.",
                SourceLabel
            );
        }

        PoolScheduleSnapshot snapshot;
        bool parsedFromLiveSource = false;

        try
        {
            //Debug.Log($"[PoolScheduleAdapter] FetchAsync | entity='{request.targetEntityId}' | query='{request.normalizedQuery}' | timeHint={request.timeHint}");

            string html = await DownloadTextAsync(SourceUrl);
            //Debug.Log($"[PoolScheduleAdapter] Downloaded HTML length = {(html == null ? -1 : html.Length)}");

            parsedFromLiveSource = TryBuildSnapshot(html, out snapshot);
            //Debug.Log($"[PoolScheduleAdapter] TryBuildSnapshot = {parsedFromLiveSource}; summary={SnapshotSummary(snapshot)}");
        }
        catch (Exception ex)
        {
            //Debug.LogWarning($"[PoolScheduleAdapter] Live fetch/parse failed. Falling back to local schedule. {ex.GetType().Name}: {ex.Message}");
            parsedFromLiveSource = false;
            snapshot = null;
        }

        // Important: do not fail the feature if the official page cannot be downloaded or parsed.
        // The fallback mirrors the current public leisure schedule displayed by the official CNK page.
        if (!parsedFromLiveSource)
        {
            //Debug.LogWarning("[PoolScheduleAdapter] Using local fallback schedule for Swimming Pool/CNK.");
            snapshot = BuildDefaultSnapshot();
        }

        DateTime now = DateTime.Now;
        string message = BuildMessage(request, snapshot, now, parsedFromLiveSource);

        return CampusLiveInfoResult.Success(
            CampusLiveInfoType.PoolSchedule,
            string.IsNullOrWhiteSpace(request.targetEntityId) ? "complex_natatie" : request.targetEntityId,
            message,
            parsedFromLiveSource ? SourceLabel : SourceLabel + " / fallback local",
            canShowOnMap: true,
            canStartNavigation: true
        );
    }

    async Task<string> DownloadTextAsync(string url)
    {
        //Debug.Log($"[PoolScheduleAdapter] DownloadTextAsync started: {url}");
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
            //Debug.Log($"[PoolScheduleAdapter] HTTP result={webRequest.result}, code={webRequest.responseCode}, error='{webRequest.error}'");
            if (webRequest.result != UnityWebRequest.Result.Success)
                throw new Exception(string.IsNullOrWhiteSpace(webRequest.error) ? $"HTTP/request failed with code {webRequest.responseCode}." : webRequest.error);
#else
            //Debug.Log($"[PoolScheduleAdapter] HTTP networkError={webRequest.isNetworkError}, httpError={webRequest.isHttpError}, code={webRequest.responseCode}, error='{webRequest.error}'");
            if (webRequest.isNetworkError || webRequest.isHttpError)
                throw new Exception(string.IsNullOrWhiteSpace(webRequest.error) ? $"HTTP/request failed with code {webRequest.responseCode}." : webRequest.error);
#endif

            string body = webRequest.downloadHandler != null ? webRequest.downloadHandler.text ?? string.Empty : string.Empty;
            //Debug.Log($"[PoolScheduleAdapter] Raw response length={body.Length}; raw preview='{Preview(body)}'");
            return body;
        }
        finally
        {
            webRequest.Dispose();
        }
    }

    public bool TryBuildSnapshot(string rawHtml, out PoolScheduleSnapshot snapshot)
    {
        snapshot = null;

        if (string.IsNullOrWhiteSpace(rawHtml))
        {
            //Debug.LogWarning("[PoolScheduleAdapter] TryBuildSnapshot failed: raw HTML is empty.");
            return false;
        }

        string text = NormalizeHtmlToText(rawHtml);
        //Debug.Log($"[PoolScheduleAdapter] Normalized text length={text.Length}; preview='{Preview(text)}'");

        if (string.IsNullOrWhiteSpace(text))
        {
            //Debug.LogWarning("[PoolScheduleAdapter] TryBuildSnapshot failed: normalized text is empty.");
            return false;
        }

        var result = new PoolScheduleSnapshot
        {
            fetchedAt = DateTime.Now
        };

        TryParseClosureInterval(text, result);
        TryParseLeisureSchedule(text, result);

        //Debug.Log($"[PoolScheduleAdapter] Parsed snapshot before validation: {SnapshotSummary(result)}");

        if (!result.HasAnySchedule() && !result.closedFrom.HasValue)
        {
            //Debug.LogWarning("[PoolScheduleAdapter] TryBuildSnapshot failed: no schedule and no closure interval detected.");
            return false;
        }

        snapshot = result;
        return true;
    }

    PoolScheduleSnapshot BuildDefaultSnapshot()
    {
        var snapshot = new PoolScheduleSnapshot
        {
            fetchedAt = DateTime.Now
        };

        snapshot.monday.Add(new ScheduleWindow(new TimeSpan(20, 0, 0), new TimeSpan(22, 0, 0)));

        AddWindows(snapshot.tuesday, "6-8; 20-22");
        AddWindows(snapshot.wednesday, "6-8; 20-22");
        AddWindows(snapshot.thursday, "6-8; 20-22");
        AddWindows(snapshot.friday, "6-8; 20-22");
        AddWindows(snapshot.saturday, "7-9; 17-19");

        return snapshot;
    }

    void AddWindows(List<ScheduleWindow> target, string value)
    {
        ParseWindowsFromValue(value, target);
    }

    string BuildMessage(CampusLiveInfoRequest request, PoolScheduleSnapshot snapshot, DateTime now, bool parsedFromLiveSource)
    {
        string normalized = NormalizeQuery(request != null ? request.normalizedQuery ?? string.Empty : string.Empty);

        bool asksClosingTime = ContainsAny(normalized,
            "inchide", "se inchide", "ora de inchidere", "close", "closing", "closing time", "what time does it close", "when does it close");

        bool asksSchedule = ContainsAny(normalized,
            "program", "orar", "schedule", "opening hours", "working hours", "hours", "timetable");

        if (asksClosingTime)
            return BuildClosingTimeMessage(snapshot, now, parsedFromLiveSource);

        if (asksSchedule && request != null && request.timeHint == CampusLiveInfoTimeHint.Unknown)
            return BuildScheduleMessage(snapshot, now, parsedFromLiveSource);

        switch (request != null ? request.timeHint : CampusLiveInfoTimeHint.Unknown)
        {
            case CampusLiveInfoTimeHint.Now:
                return BuildOpenNowMessage(snapshot, now, parsedFromLiveSource);

            case CampusLiveInfoTimeHint.Today:
            case CampusLiveInfoTimeHint.ThisWeek:
                return BuildScheduleMessage(snapshot, now, parsedFromLiveSource);

            case CampusLiveInfoTimeHint.Unknown:
            default:
                return asksSchedule
                    ? BuildScheduleMessage(snapshot, now, parsedFromLiveSource)
                    : BuildOpenNowMessage(snapshot, now, parsedFromLiveSource);
        }
    }

    public string BuildOpenNowMessage(PoolScheduleSnapshot snapshot, DateTime now, bool parsedFromLiveSource)
    {
        if (snapshot == null)
            return IsEnglish() ? "I can't check the Swimming Pool schedule right now." : "Momentan nu pot verifica programul Complexului de natație.";

        if (IsClosedBySpecialClosure(snapshot, now.Date))
            return BuildClosureMessage(snapshot, parsedFromLiveSource);

        List<ScheduleWindow> windows = snapshot.GetWindowsFor(now.DayOfWeek);
        if (windows == null || windows.Count == 0)
        {
            DayOfWeek nextDay;
            ScheduleWindow next = FindNextWindow(snapshot, now, out nextDay);
            if (next != null)
            {
                return IsEnglish()
                    ? $"The Swimming Pool does not have a public leisure schedule listed for today. The next leisure interval is {FormatDayName(nextDay)}, {next.Start:hh\\:mm}–{next.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource)
                    : $"Complexul de natație nu are program public afișat pentru astăzi. Următorul interval de agrement este {FormatDayName(nextDay)}, {next.Start:hh\\:mm}–{next.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource);
            }

            return IsEnglish()
                ? "The Swimming Pool does not have a public leisure schedule listed for today." + SourceSuffix(parsedFromLiveSource)
                : "Complexul de natație nu are program public afișat pentru astăzi." + SourceSuffix(parsedFromLiveSource);
        }

        TimeSpan current = now.TimeOfDay;
        ScheduleWindow currentWindow = windows.FirstOrDefault(w => current >= w.Start && current < w.End);

        if (currentWindow != null)
        {
            return IsEnglish()
                ? $"The Swimming Pool is open now. Today's leisure schedule is {FormatWindows(windows)}, closing at {currentWindow.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource)
                : $"Complexul de natație este deschis acum. Programul de astăzi este {FormatWindows(windows)}, cu închidere la ora {currentWindow.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource);
        }

        ScheduleWindow nextWindow = windows.FirstOrDefault(w => current < w.Start);
        if (nextWindow != null)
        {
            return IsEnglish()
                ? $"The Swimming Pool is closed now. The next leisure interval starts today at {nextWindow.Start:hh\\:mm}." + SourceSuffix(parsedFromLiveSource)
                : $"Complexul de natație este închis acum. Următorul interval de agrement începe astăzi la ora {nextWindow.Start:hh\\:mm}." + SourceSuffix(parsedFromLiveSource);
        }

        return IsEnglish()
            ? $"The Swimming Pool is closed now. Today's leisure schedule was {FormatWindows(windows)}." + SourceSuffix(parsedFromLiveSource)
            : $"Complexul de natație este închis acum. Programul de agrement de astăzi a fost {FormatWindows(windows)}." + SourceSuffix(parsedFromLiveSource);
    }

    public string BuildClosingTimeMessage(PoolScheduleSnapshot snapshot, DateTime now, bool parsedFromLiveSource)
    {
        if (snapshot == null)
            return IsEnglish() ? "I can't check the Swimming Pool closing time right now." : "Momentan nu pot verifica ora de închidere pentru Complexul de natație.";

        if (IsClosedBySpecialClosure(snapshot, now.Date))
            return BuildClosureMessage(snapshot, parsedFromLiveSource);

        List<ScheduleWindow> windows = snapshot.GetWindowsFor(now.DayOfWeek);
        if (windows == null || windows.Count == 0)
        {
            DayOfWeek nextDay;
            ScheduleWindow next = FindNextWindow(snapshot, now, out nextDay);
            if (next != null)
            {
                return IsEnglish()
                    ? $"The Swimming Pool does not have a public leisure schedule listed for today, so there is no closing time for today. The next leisure interval is {FormatDayName(nextDay)}, {next.Start:hh\\:mm}–{next.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource)
                    : $"Complexul de natație nu are program public afișat pentru astăzi, deci nu există o oră de închidere pentru ziua curentă. Următorul interval de agrement este {FormatDayName(nextDay)}, {next.Start:hh\\:mm}–{next.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource);
            }

            return IsEnglish()
                ? "The Swimming Pool does not have a public leisure schedule listed for today." + SourceSuffix(parsedFromLiveSource)
                : "Complexul de natație nu are program public afișat pentru astăzi." + SourceSuffix(parsedFromLiveSource);
        }

        ScheduleWindow last = windows.OrderBy(w => w.End).LastOrDefault();
        if (last == null)
        {
            return IsEnglish()
                ? "The Swimming Pool does not have a public leisure schedule listed for today." + SourceSuffix(parsedFromLiveSource)
                : "Complexul de natație nu are program public afișat pentru astăzi." + SourceSuffix(parsedFromLiveSource);
        }

        return IsEnglish()
            ? $"The Swimming Pool closes today at {last.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource)
            : $"Complexul de natație se închide astăzi la ora {last.End:hh\\:mm}." + SourceSuffix(parsedFromLiveSource);
    }

    public string BuildScheduleMessage(PoolScheduleSnapshot snapshot, DateTime now, bool parsedFromLiveSource)
    {
        if (snapshot == null)
            return IsEnglish() ? "I can't check the Swimming Pool schedule right now." : "Momentan nu pot verifica programul Complexului de natație.";

        if (IsClosedBySpecialClosure(snapshot, now.Date))
            return BuildClosureMessage(snapshot, parsedFromLiveSource);

        if (!snapshot.HasAnySchedule())
            return IsEnglish() ? "I could not find the Swimming Pool schedule." : "Nu am găsit programul Complexului de natație.";

        if (IsEnglish())
        {
            return
                "The public leisure schedule for the Swimming Pool is:\n" +
                $"Monday: {FormatWindows(snapshot.monday)}\n" +
                $"Tuesday: {FormatWindows(snapshot.tuesday)}\n" +
                $"Wednesday: {FormatWindows(snapshot.wednesday)}\n" +
                $"Thursday: {FormatWindows(snapshot.thursday)}\n" +
                $"Friday: {FormatWindows(snapshot.friday)}\n" +
                $"Saturday: {FormatWindows(snapshot.saturday)}\n" +
                $"Sunday: {FormatWindows(snapshot.sunday)}" +
                SourceSuffix(parsedFromLiveSource);
        }

        return
            "Programul de agrement al Complexului de natație este:\n" +
            $"Luni: {FormatWindows(snapshot.monday)}\n" +
            $"Marți: {FormatWindows(snapshot.tuesday)}\n" +
            $"Miercuri: {FormatWindows(snapshot.wednesday)}\n" +
            $"Joi: {FormatWindows(snapshot.thursday)}\n" +
            $"Vineri: {FormatWindows(snapshot.friday)}\n" +
            $"Sâmbătă: {FormatWindows(snapshot.saturday)}\n" +
            $"Duminică: {FormatWindows(snapshot.sunday)}" +
            SourceSuffix(parsedFromLiveSource);
    }

    bool IsClosedBySpecialClosure(PoolScheduleSnapshot snapshot, DateTime today)
    {
        if (snapshot == null || !snapshot.closedFrom.HasValue || !snapshot.closedTo.HasValue)
            return false;

        return today >= snapshot.closedFrom.Value.Date &&
               today <= snapshot.closedTo.Value.Date;
    }

    string BuildClosureMessage(PoolScheduleSnapshot snapshot, bool parsedFromLiveSource)
    {
        if (snapshot == null || !snapshot.closedFrom.HasValue || !snapshot.closedTo.HasValue)
            return IsEnglish() ? "The Swimming Pool is temporarily closed." : "Complexul de natație este închis temporar.";

        return IsEnglish()
            ? $"The Swimming Pool is temporarily closed from {snapshot.closedFrom.Value:dd.MM.yyyy} to {snapshot.closedTo.Value:dd.MM.yyyy}." + SourceSuffix(parsedFromLiveSource)
            : $"Complexul de natație este închis temporar în perioada {snapshot.closedFrom.Value:dd.MM.yyyy}–{snapshot.closedTo.Value:dd.MM.yyyy}." + SourceSuffix(parsedFromLiveSource);
    }

    void TryParseClosureInterval(string text, PoolScheduleSnapshot snapshot)
    {
        if (snapshot == null || string.IsNullOrWhiteSpace(text))
            return;

        Match match = Regex.Match(
            text,
            @"bazinul\s+va\s+fi\s+inchis\s+in\s+perioada\s*(\d{2}\.\d{2}\.\d{4})\s*[-–—]\s*(\d{2}\.\d{2}\.\d{4})",
            RegexOptions.IgnoreCase
        );

        if (!match.Success)
            return;

        DateTime from;
        DateTime to;

        if (TryParseRomanianDate(match.Groups[1].Value, out from))
            snapshot.closedFrom = from;

        if (TryParseRomanianDate(match.Groups[2].Value, out to))
            snapshot.closedTo = to;
    }

    void TryParseLeisureSchedule(string text, PoolScheduleSnapshot snapshot)
    {
        if (snapshot == null || string.IsNullOrWhiteSpace(text))
            return;

        Match blockMatch = Regex.Match(
            text,
            @"program\s+agrement(.*?)(program\s+initiere|tarife|instructori|$)",
            RegexOptions.IgnoreCase | RegexOptions.Singleline
        );

        //Debug.Log($"[PoolScheduleAdapter] Program agrement blockMatch={blockMatch.Success}");

        string block = blockMatch.Success ? blockMatch.Groups[1].Value : text;
        //Debug.Log($"[PoolScheduleAdapter] Leisure block preview='{Preview(block)}'");

        if (string.IsNullOrWhiteSpace(block))
            return;

        TryParseDayLine(block, "luni", snapshot.monday);
        TryParseDayLine(block, "marti", snapshot.tuesday);
        TryParseDayLine(block, "miercuri", snapshot.wednesday);
        TryParseDayLine(block, "joi", snapshot.thursday);
        TryParseDayLine(block, "vineri", snapshot.friday);
        TryParseDayLine(block, "sambata", snapshot.saturday);
        TryParseDayLine(block, "duminica", snapshot.sunday);
    }

    void TryParseDayLine(string block, string dayName, List<ScheduleWindow> target)
    {
        if (target == null || string.IsNullOrWhiteSpace(block) || string.IsNullOrWhiteSpace(dayName))
            return;

        Match lineMatch = Regex.Match(
            block,
            @"(?:^|\n)\s*" + Regex.Escape(dayName) + @"\s*[-–—:]\s*([^\n\r]+)",
            RegexOptions.IgnoreCase
        );

        if (!lineMatch.Success)
        {
            //Debug.Log($"[PoolScheduleAdapter] No line detected for day '{dayName}'.");
            return;
        }

        string value = lineMatch.Groups[1].Value.Trim();
        //Debug.Log($"[PoolScheduleAdapter] Day '{dayName}' value='{value}'");
        ParseWindowsFromValue(value, target);
        //Debug.Log($"[PoolScheduleAdapter] Day '{dayName}' parsed windows count={target.Count}");
    }

    void ParseWindowsFromValue(string value, List<ScheduleWindow> target)
    {
        if (target == null || string.IsNullOrWhiteSpace(value))
            return;

        target.Clear();

        foreach (Match m in Regex.Matches(value, @"(\d{1,2})(?:\s*:\s*(\d{2}))?\s*[-–—]\s*(\d{1,2})(?:\s*:\s*(\d{2}))?"))
        {
            int startHour;
            int endHour;
            int startMinute = 0;
            int endMinute = 0;

            if (!int.TryParse(m.Groups[1].Value, out startHour))
                continue;
            if (m.Groups[2].Success)
                int.TryParse(m.Groups[2].Value, out startMinute);
            if (!int.TryParse(m.Groups[3].Value, out endHour))
                continue;
            if (m.Groups[4].Success)
                int.TryParse(m.Groups[4].Value, out endMinute);

            if (startHour < 0 || startHour > 23 || endHour < 0 || endHour > 23)
                continue;
            if (startMinute < 0 || startMinute > 59 || endMinute < 0 || endMinute > 59)
                continue;

            target.Add(new ScheduleWindow(
                new TimeSpan(startHour, startMinute, 0),
                new TimeSpan(endHour, endMinute, 0)
            ));
        }

        target.Sort((a, b) => a.Start.CompareTo(b.Start));
    }

    bool TryParseRomanianDate(string value, out DateTime date)
    {
        return DateTime.TryParseExact(
            value != null ? value.Trim() : string.Empty,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date
        );
    }

    string NormalizeHtmlToText(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        string text = WebUtility.HtmlDecode(html);
        text = text.Replace("&nbsp;", " ").Replace("\u00A0", " ");

        text = Regex.Replace(text, @"<script[\s\S]*?</script>", " ", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<style[\s\S]*?</style>", " ", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"</(p|div|li|h\d|tr|td|th)>", "\n", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<[^>]+>", " ");

        text = RemoveDiacritics(text);
        text = text.Replace('\u2013', '-').Replace('\u2014', '-').Replace('\u2212', '-');
        text = text.Replace('\u00A0', ' ');
        text = text.Replace("\r", "\n");
        text = Regex.Replace(text, @"[ \t]+", " ");
        text = Regex.Replace(text, @"\n{2,}", "\n");
        return text.Trim().ToLowerInvariant();
    }

    string FormatWindows(List<ScheduleWindow> windows)
    {
        if (windows == null || windows.Count == 0)
            return "—";

        return string.Join(", ", windows.Select(w => $"{w.Start:hh\\:mm}–{w.End:hh\\:mm}").ToArray());
    }

    ScheduleWindow FindNextWindow(PoolScheduleSnapshot snapshot, DateTime now, out DayOfWeek nextDay)
    {
        nextDay = now.DayOfWeek;

        if (snapshot == null)
            return null;

        for (int offset = 0; offset <= 7; offset++)
        {
            DateTime day = now.Date.AddDays(offset);
            List<ScheduleWindow> windows = snapshot.GetWindowsFor(day.DayOfWeek);

            if (windows == null || windows.Count == 0)
                continue;

            if (offset == 0)
            {
                TimeSpan current = now.TimeOfDay;
                ScheduleWindow todayNext = windows.FirstOrDefault(w => current < w.Start);
                if (todayNext != null)
                {
                    nextDay = day.DayOfWeek;
                    return todayNext;
                }
            }
            else
            {
                nextDay = day.DayOfWeek;
                return windows.OrderBy(w => w.Start).FirstOrDefault();
            }
        }

        return null;
    }

    string FormatDayName(DayOfWeek day)
    {
        if (IsEnglish())
        {
            switch (day)
            {
                case DayOfWeek.Monday: return "Monday";
                case DayOfWeek.Tuesday: return "Tuesday";
                case DayOfWeek.Wednesday: return "Wednesday";
                case DayOfWeek.Thursday: return "Thursday";
                case DayOfWeek.Friday: return "Friday";
                case DayOfWeek.Saturday: return "Saturday";
                case DayOfWeek.Sunday: return "Sunday";
                default: return "a following day";
            }
        }

        switch (day)
        {
            case DayOfWeek.Monday: return "luni";
            case DayOfWeek.Tuesday: return "marți";
            case DayOfWeek.Wednesday: return "miercuri";
            case DayOfWeek.Thursday: return "joi";
            case DayOfWeek.Friday: return "vineri";
            case DayOfWeek.Saturday: return "sâmbătă";
            case DayOfWeek.Sunday: return "duminică";
            default: return "într-o zi următoare";
        }
    }

    string SourceSuffix(bool live)
    {
        if (live)
            return string.Empty;

        return IsEnglish()
            ? " (using the stored official schedule because the live page could not be read right now)"
            : " (folosind programul oficial memorat local, deoarece pagina live nu a putut fi citită momentan)";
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

    string SnapshotSummary(PoolScheduleSnapshot snapshot)
    {
        if (snapshot == null)
            return "null";

        return $"mon={Count(snapshot.monday)}, tue={Count(snapshot.tuesday)}, wed={Count(snapshot.wednesday)}, thu={Count(snapshot.thursday)}, fri={Count(snapshot.friday)}, sat={Count(snapshot.saturday)}, sun={Count(snapshot.sunday)}, closedFrom={FormatNullableDate(snapshot.closedFrom)}, closedTo={FormatNullableDate(snapshot.closedTo)}";
    }

    int Count(List<ScheduleWindow> windows)
    {
        return windows == null ? 0 : windows.Count;
    }

    string FormatNullableDate(DateTime? date)
    {
        return date.HasValue ? date.Value.ToString("yyyy-MM-dd") : "none";
    }

    bool IsEnglish()
    {
        return AppLanguagePreference.IsEnglish;
    }
}
