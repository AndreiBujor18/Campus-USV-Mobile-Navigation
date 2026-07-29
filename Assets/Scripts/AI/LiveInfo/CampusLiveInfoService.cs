using System;
using System.Threading.Tasks;

public class CampusLiveInfoService
{
    readonly CampusLiveInfoCache cache;
    readonly ICampusLiveSourceAdapter libraryAdapter;
    readonly ICampusLiveSourceAdapter poolAdapter;
    readonly ICampusLiveSourceAdapter auditoriumAdapter;

    public CampusLiveInfoService(
        CampusLiveInfoCache cache,
        ICampusLiveSourceAdapter libraryAdapter,
        ICampusLiveSourceAdapter poolAdapter,
        ICampusLiveSourceAdapter auditoriumAdapter)
    {
        this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
        this.libraryAdapter = libraryAdapter;
        this.poolAdapter = poolAdapter;
        this.auditoriumAdapter = auditoriumAdapter;
    }

    public async Task<CampusLiveInfoResult> ResolveAsync(CampusLiveInfoRequest request)
    {
        if (request == null)
        {
            return CampusLiveInfoResult.Failure(
                CampusLiveInfoType.Unknown,
                string.Empty,
                "Live info request is null."
            );
        }

        string cacheKey = BuildCacheKey(request);

        if (cache.TryGet(cacheKey, out CampusLiveInfoResult cached))
            return cached;

        ICampusLiveSourceAdapter adapter = SelectAdapter(request.infoType);
        if (adapter == null)
        {
            return CampusLiveInfoResult.Failure(
                request.infoType,
                request.targetEntityId,
                "No live source adapter available for this request type."
            );
        }

        CampusLiveInfoResult fetched;
        try
        {
            fetched = await adapter.FetchAsync(request);
        }
        catch (Exception ex)
        {
            return CampusLiveInfoResult.Failure(
                request.infoType,
                request.targetEntityId,
                ex.Message
            );
        }

        if (fetched == null)
        {
            return CampusLiveInfoResult.Failure(
                request.infoType,
                request.targetEntityId,
                "Adapter returned null."
            );
        }

        fetched.infoType = request.infoType;
        if (string.IsNullOrWhiteSpace(fetched.targetEntityId))
            fetched.targetEntityId = request.targetEntityId ?? string.Empty;

        if (fetched.success && !string.IsNullOrWhiteSpace(fetched.shortMessage))
        {
            cache.Put(cacheKey, fetched, GetTtlSeconds(request.infoType));
        }

        return fetched;
    }

    ICampusLiveSourceAdapter SelectAdapter(CampusLiveInfoType infoType)
    {
        switch (infoType)
        {
            case CampusLiveInfoType.LibrarySchedule:
                return libraryAdapter;

            case CampusLiveInfoType.PoolSchedule:
                return poolAdapter;

            case CampusLiveInfoType.AuditoriumEvents:
                return auditoriumAdapter;

            default:
                return null;
        }
    }

    int GetTtlSeconds(CampusLiveInfoType infoType)
    {
        switch (infoType)
        {
            case CampusLiveInfoType.LibrarySchedule:
                return 1800;

            case CampusLiveInfoType.PoolSchedule:
                return 1800;

            case CampusLiveInfoType.AuditoriumEvents:
                return 3600;

            default:
                return 900;
        }
    }

    string BuildCacheKey(CampusLiveInfoRequest request)
    {
        string type = request != null ? request.infoType.ToString() : "Unknown";
        string entity = request != null ? request.targetEntityId ?? string.Empty : string.Empty;
        string time = request != null ? request.timeHint.ToString() : "Unknown";
        string variant = GetQueryVariant(request);

        return $"{type}|{entity}|{time}|{variant}".ToLowerInvariant();
    }

    string GetQueryVariant(CampusLiveInfoRequest request)
    {
        string q = request != null ? request.normalizedQuery ?? string.Empty : string.Empty;

        switch (request != null ? request.infoType : CampusLiveInfoType.Unknown)
        {
            case CampusLiveInfoType.LibrarySchedule:
                if (ContainsAny(q, "inchide", "închide", "se inchide", "se închide", "close", "closing", "closing time", "what time does it close", "when does it close"))
                    return "closing_time";

                if (ContainsAny(q, "deschis", "inchis", "închis", "acum", "open now", "currently open", "is it open", "closed now"))
                    return "current_status";

                if (ContainsAny(q, "program", "programul", "orar", "orarul", "schedule", "opening hours", "working hours", "hours", "timetable"))
                    return "full_schedule";

                return "generic";

            case CampusLiveInfoType.PoolSchedule:
                if (ContainsAny(q, "inchide", "închide", "se inchide", "se închide", "close", "closing", "closing time", "what time does it close", "when does it close"))
                    return "closing_time";

                if (ContainsAny(q, "deschis", "inchis", "închis", "acum", "open now", "currently open", "is it open", "closed now"))
                    return "current_status";

                if (ContainsAny(q, "program", "programul", "orar", "orarul", "schedule", "opening hours", "working hours", "hours", "timetable"))
                    return "full_schedule";

                return "generic";

            case CampusLiveInfoType.AuditoriumEvents:
                return "events";

            default:
                return "generic";
        }
    }

    bool ContainsAny(string haystack, params string[] needles)
    {
        if (string.IsNullOrWhiteSpace(haystack) || needles == null || needles.Length == 0)
            return false;

        for (int i = 0; i < needles.Length; i++)
        {
            string needle = Normalize(needles[i]);
            string normalizedHaystack = Normalize(haystack);
            if (!string.IsNullOrWhiteSpace(needle) && normalizedHaystack.Contains(needle))
                return true;
        }

        return false;
    }

    string Normalize(string value)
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
