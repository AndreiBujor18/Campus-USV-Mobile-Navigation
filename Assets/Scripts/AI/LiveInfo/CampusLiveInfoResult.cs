using System;

[Serializable]
public class CampusLiveInfoResult
{
    public bool success;

    public CampusLiveInfoType infoType;
    public string targetEntityId;

    public string shortMessage;
    public string sourceLabel;

    public bool fromCache;

    public bool canShowOnMap;
    public bool canStartNavigation;

    public string error;

    public static CampusLiveInfoResult Failure(
        CampusLiveInfoType infoType,
        string targetEntityId,
        string error,
        string sourceLabel = "")
    {
        return new CampusLiveInfoResult
        {
            success = false,
            infoType = infoType,
            targetEntityId = targetEntityId ?? string.Empty,
            shortMessage = string.Empty,
            sourceLabel = sourceLabel ?? string.Empty,
            fromCache = false,
            canShowOnMap = false,
            canStartNavigation = false,
            error = error ?? "Unknown live info error."
        };
    }

    public static CampusLiveInfoResult Success(
        CampusLiveInfoType infoType,
        string targetEntityId,
        string shortMessage,
        string sourceLabel,
        bool canShowOnMap,
        bool canStartNavigation,
        bool fromCache = false)
    {
        return new CampusLiveInfoResult
        {
            success = true,
            infoType = infoType,
            targetEntityId = targetEntityId ?? string.Empty,
            shortMessage = shortMessage ?? string.Empty,
            sourceLabel = sourceLabel ?? string.Empty,
            fromCache = fromCache,
            canShowOnMap = canShowOnMap,
            canStartNavigation = canStartNavigation,
            error = string.Empty
        };
    }
}