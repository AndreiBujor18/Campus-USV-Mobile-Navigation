using System;

[Serializable]
public class ApiChatCompletionsResponse
{
    public ApiChatChoice[] choices;
    public ApiChatError error;
}

[Serializable]
public class ApiChatChoice
{
    public int index;
    public ApiChatMessage message;
    public string finish_reason;
}

[Serializable]
public class ApiChatError
{
    public string message;
    public string type;
    public string code;
}