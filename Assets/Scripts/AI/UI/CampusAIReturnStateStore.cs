public static class CampusAIReturnStateStore
{
    public static bool ReopenAIOnHome = false;

    public static string LastInput = "";
    public static string LastResponse = "";

    public static void SaveConversation(string input, string response)
    {
        LastInput = input ?? "";
        LastResponse = response ?? "";
    }

    public static void RequestReturnToAI()
    {
        ReopenAIOnHome = true;
    }

    public static bool ConsumeReturnToAIFlag()
    {
        bool value = ReopenAIOnHome;
        ReopenAIOnHome = false;
        return value;
    }
}