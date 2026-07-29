using System;

[Serializable]
public class CampusLiveInfoRequest
{
    public string rawQuery;
    public string normalizedQuery;

    public CampusLiveInfoType infoType;
    public string targetEntityId;

    public CampusLiveInfoTimeHint timeHint;
}