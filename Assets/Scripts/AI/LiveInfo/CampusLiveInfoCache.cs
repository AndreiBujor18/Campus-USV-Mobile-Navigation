using System;
using System.Collections.Generic;

public class CampusLiveInfoCache
{
    readonly Dictionary<string, CampusLiveInfoCacheEntry> entries =
        new Dictionary<string, CampusLiveInfoCacheEntry>(StringComparer.OrdinalIgnoreCase);

    public bool TryGet(string key, out CampusLiveInfoResult result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(key))
            return false;

        if (!entries.TryGetValue(key, out CampusLiveInfoCacheEntry entry) || entry == null)
            return false;

        DateTime expiresAt = entry.fetchedAtUtc.AddSeconds(Math.Max(1, entry.ttlSeconds));
        if (DateTime.UtcNow > expiresAt)
        {
            entries.Remove(key);
            return false;
        }

        result = Clone(entry.result);
        if (result != null)
            result.fromCache = true;

        return result != null;
    }

    public void Put(string key, CampusLiveInfoResult result, int ttlSeconds)
    {
        if (string.IsNullOrWhiteSpace(key) || result == null)
            return;

        entries[key] = new CampusLiveInfoCacheEntry
        {
            key = key,
            result = Clone(result),
            fetchedAtUtc = DateTime.UtcNow,
            ttlSeconds = Math.Max(1, ttlSeconds)
        };
    }

    public void Clear()
    {
        entries.Clear();
    }

    CampusLiveInfoResult Clone(CampusLiveInfoResult source)
    {
        if (source == null)
            return null;

        return new CampusLiveInfoResult
        {
            success = source.success,
            infoType = source.infoType,
            targetEntityId = source.targetEntityId,
            shortMessage = source.shortMessage,
            sourceLabel = source.sourceLabel,
            fromCache = source.fromCache,
            canShowOnMap = source.canShowOnMap,
            canStartNavigation = source.canStartNavigation,
            error = source.error
        };
    }
}