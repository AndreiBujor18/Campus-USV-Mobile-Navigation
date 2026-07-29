using System;

[Serializable]
public class CampusLiveInfoCacheEntry
{
    public string key;
    public CampusLiveInfoResult result;
    public DateTime fetchedAtUtc;
    public int ttlSeconds;
}