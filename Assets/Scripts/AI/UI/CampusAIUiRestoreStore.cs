public static class CampusAIUiRestoreStore
{
    public static CampusAIIntentResult LastRenderableResult { get; private set; }

    public static void Save(CampusAIIntentResult result)
    {
        LastRenderableResult = result;
    }

    public static CampusAIIntentResult Get()
    {
        return LastRenderableResult;
    }

    public static void Clear()
    {
        LastRenderableResult = null;
    }
}