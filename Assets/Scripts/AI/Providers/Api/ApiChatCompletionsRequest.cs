using System;

[Serializable]
public class ApiChatCompletionsRequest
{
    public string model;
    public ApiChatMessage[] messages;
    public float temperature;
    public int max_completion_tokens;
}