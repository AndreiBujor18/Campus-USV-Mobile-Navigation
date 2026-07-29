using System;

[Serializable]
public class ApiAIResponse
{
    public string intent;
    public string entity_id;
    public string message;

    public bool requires_clarification;
    public string[] clarification_options;

    public float confidence;
}