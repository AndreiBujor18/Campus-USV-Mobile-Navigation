using System;

[Serializable]
public class CampusSuggestionChipModel
{
    public string label;
    public string queryToSubmit;

    public CampusSuggestionChipModel()
    {
        label = string.Empty;
        queryToSubmit = string.Empty;
    }

    public CampusSuggestionChipModel(string label, string queryToSubmit)
    {
        this.label = label ?? string.Empty;
        this.queryToSubmit = queryToSubmit ?? string.Empty;
    }

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(label) &&
               !string.IsNullOrWhiteSpace(queryToSubmit);
    }
}